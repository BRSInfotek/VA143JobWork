using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using VAdvantage.DataBase;
using VAdvantage.Model;
using VAdvantage.ProcessEngine;
using VAdvantage.Utility;
using VA143.Model;
using VA143Svc.Query;
using System;

namespace VA143.Process
{
    /// <summary>
    /// Process Class:
    /// This process generates Job Work Orders from a completed Job Work Requisition.
    /// It creates separate Job Work Orders based on unique Business Partner + Location combination.
    /// Also creates corresponding Job Work Order Lines from requisition lines.
    /// </summary>
    public class VA143_GenerateJobWorkOrderProcess : SvrProcess
    {
        /// <summary>
        /// Stores current selected requisition record ID from process context.
        /// </summary>
        private int requisitionID = 0;

        /// <summary>
        /// Stores generated Job Work Order document numbers for final success message.
        /// </summary>
        private List<string> jobWorkOrderNo = new List<string>();

        /// <summary>
        /// Maintains mapping of Business Partner + Location to already created Job Work Order ID.
        /// This avoids creating duplicate Job Work Orders for same BP/location.
        /// </summary>
        private Dictionary<string, int> jobOrderMap = new Dictionary<string, int>();

        /// <summary>
        /// Prepare method is called before DoIt().
        /// Used to fetch current record ID from process context.
        /// </summary>
        protected override void Prepare()
        {
            requisitionID = GetRecord_ID();
        }

        /// <summary>
        /// Main process execution method.
        /// 
        /// Steps:
        /// 1. Validate selected requisition.
        /// 2. Check requisition must be completed.
        /// 3. Prevent duplicate Job Work Order creation.
        /// 4. Fetch requisition header details.
        /// 5. Fetch requisition lines.
        /// 6. Create Job Work Orders grouped by Business Partner + Location.
        /// 7. Create corresponding Job Work Order lines.
        /// 8. Return success message with created document numbers.
        /// </summary>
        protected override string DoIt()
        {
            if (requisitionID <= 0)
            {
                return "Invalid Requisition ID";
            }

            MVA143JobWorkRequisition outsourcingRequisition = new MVA143JobWorkRequisition(GetCtx(), requisitionID, Get_TrxName());
            if (!"CO".Equals(outsourcingRequisition.GetDocStatus()))
            {
                return "Document must be in Complete status to generate Job Work Order.";
            }

            string existingDocs = GetExistingJobOrderDocumentNos(requisitionID);
            if (!string.IsNullOrEmpty(existingDocs))
            {
                log.Warning("Existing Job Orders: " + existingDocs);
                return "Error: Job Work Orders already created: " + existingDocs;
            }

            // Fetch requisition header
            DataSet dsReq = DB.ExecuteDataset(DBQuery.GetRequisitionHeader(requisitionID), null, Get_TrxName());

            int adUserId = 0;
            int warehouseId = 0;
            string priorityRule = "";
            string jobOrderType = "";
            DateTime? dateDoc = null;
            DateTime? dateRequired = null;
            int M_PriceList_ID = 0;

            // Read requisition header values if available
            if (dsReq != null && dsReq.Tables[0].Rows.Count > 0)
            {
                DataRow dr = dsReq.Tables[0].Rows[0];
                adUserId = Util.GetValueOfInt(dr["AD_User_ID"]);
                warehouseId = Util.GetValueOfInt(dr["M_Warehouse_ID"]);
                priorityRule = Util.GetValueOfString(dr["VA143_PriorityRule"]);
                jobOrderType = Util.GetValueOfString(dr["VA143_JobOrderType"]);
                dateDoc = Util.GetValueOfDateTime(dr["VA143_documentDate"]);
                dateRequired = Util.GetValueOfDateTime(dr["VA143_RequiredDate"]);
                M_PriceList_ID = Util.GetValueOfInt(dr["M_PriceList_ID"]);
            }

            // Fetch default active tax for current client
            int C_Tax_ID = Util.GetValueOfInt(DB.ExecuteScalar(
            @"SELECT C_Tax_ID 
              FROM C_Tax 
              WHERE IsDefault='Y' 
                AND IsActive='Y' 
                AND AD_Client_ID=" + GetAD_Client_ID(),
            null, Get_TrxName()));

            // Create tax object if valid tax found
            MTax tax = C_Tax_ID > 0 ? new MTax(GetCtx(), C_Tax_ID, Get_TrxName()) : null;



            //// Default Tax
            //MTax tax = new Query(GetCtx(), MTax.Table_Name, "IsDefault=?", null)
            //    .SetClient_ID()
            //    .SetOnlyActiveRecords(true)
            //    .SetParameters("Y")
            //    .FirstOnly();



            // Fetch requisition lines
            DataSet dsLines = DB.ExecuteDataset(DBQuery.GetRequisitionLines(requisitionID), null, Get_TrxName());

            // Loop through each requisition line
            foreach (DataRow rs in dsLines.Tables[0].Rows)
            {
                int bpartnerID = Util.GetValueOfInt(rs["C_BPartner_ID"]);
                int locationID = Util.GetValueOfInt(rs["C_BPartner_Location_ID"]);

                // Unique key to group Job Work Orders by BP + Location
                string key = bpartnerID + "_" + locationID;
                int jobOrderID;

                // If Job Work Order already created for this BP/location, reuse it
                if (jobOrderMap.ContainsKey(key))
                {
                    jobOrderID = jobOrderMap[key];
                }
                else
                {
                    // Create new Job Work Order for this BP/location
                    jobOrderID = CreateJobWorkOrder(rs, adUserId, warehouseId, priorityRule, dateDoc, jobOrderType, dateRequired, M_PriceList_ID);
                    jobOrderMap.Add(key, jobOrderID);
                }

                // Create Job Work Order Line for current requisition line
                CreateJobWorkOrderLine(jobOrderID, rs, jobOrderType, tax.GetC_Tax_ID());
            }

            return "Job Work Orders " + string.Join(",", jobWorkOrderNo) + " Created Successfully!";
        }

        /// <summary>
        /// Creates Job Work Order header record.
        /// 
        /// This method:
        /// - Sets business partner, location, warehouse, user, price list, dates, etc.
        /// - Assigns document type and currency
        /// - Saves Job Work Order
        /// - Returns newly created Job Work Order ID
        /// </summary>
        private int CreateJobWorkOrder(DataRow rs, int adUserId, int warehouseId, string priorityRule,
            DateTime? dateDoc, string jobOrderType, DateTime? dateRequired, int M_PriceList_ID)
        {

            int bPartnerID = Util.GetValueOfInt(rs["C_BPartner_ID"]);

            // If requisition header user is not available, fetch BP's default user
            if (adUserId <= 0)
            {
                string sql = "SELECT AD_User_ID FROM AD_User WHERE C_BPartner_ID=" + bPartnerID + " LIMIT 1";
                adUserId = Util.GetValueOfInt(DB.ExecuteScalar(sql, null, null));
            }

            // Create new Job Work Order record
            MVA143JobWorkOrder jobOrder = new MVA143JobWorkOrder(GetCtx(), 0, Get_TrxName());

            // Set header values from requisition line/header
            jobOrder.SetAD_Client_ID(Util.GetValueOfInt(rs["AD_Client_ID"]));
            jobOrder.SetAD_Org_ID(Util.GetValueOfInt(rs["AD_Org_ID"]));
            jobOrder.SetC_DocType_ID(GetJobWorkOrderDocType());
            jobOrder.SetC_BPartner_ID(Util.GetValueOfInt(rs["C_BPartner_ID"]));
            jobOrder.SetC_BPartner_Location_ID(Util.GetValueOfInt(rs["C_BPartner_Location_ID"]));
            jobOrder.Set_ValueNoCheck("VA143_JobWorkRequisitionLine_ID", Util.GetValueOfInt(rs["VA143_JobWorkRequisitionLine_ID"]));
            // jobOrder.Set_ValueNoCheck("VA143_JobWorkRequisition_ID", requisitionID);
            jobOrder.Set_ValueNoCheck("VA143_JobOrderType", jobOrderType);

            if (adUserId > 0)
            {
                jobOrder.SetAD_User_ID(adUserId);
            }

            jobOrder.SetM_PriceList_ID(M_PriceList_ID);
            jobOrder.SetM_Warehouse_ID(warehouseId);
            jobOrder.Set_ValueNoCheck("VA143_PriorityRule", priorityRule);

            // Default document/required dates if null
            if (dateDoc == null)
                dateDoc = DateTime.Now;
            if (dateRequired == null)
                dateRequired = DateTime.Now;

            jobOrder.SetDateOrdered(dateDoc.Value);
            jobOrder.SetVA143_RequiredDate(dateRequired.Value);

            //jobOrder.SetDateRequired(dateRequired.Value);

            // Set initial document status and action
            jobOrder.SetDocStatus("DR");
            jobOrder.SetDocAction("CO");

            // Set default conversion type
            int C_ConversionType_ID = Util.GetValueOfInt(DB.ExecuteScalar(DBQuery.GetDefaultConversionType()));
            jobOrder.Set_ValueNoCheck("C_ConversionType_ID", C_ConversionType_ID);

            // Set currency from price list, otherwise fallback to context currency
            int currencyId = Util.GetValueOfInt(DB.ExecuteScalar(DBQuery.GetCurrencyFromPriceList(M_PriceList_ID)));
            if (currencyId != 0)
                jobOrder.Set_ValueNoCheck("C_Currency_ID", currencyId);
            else
                jobOrder.Set_ValueNoCheck("C_Currency_ID", GetCtx().GetContextAsInt("#C_Currency_ID"));

            // Save Job Work Order
            jobOrder.Save();

            // Store document number for final process message
            string doc = jobOrder.GetDocumentNo();
            jobWorkOrderNo.Add(jobOrder.GetDocumentNo());

            return jobOrder.Get_ID();
        }

        /// <summary>
        /// Creates Job Work Order Line from requisition line.
        /// 
        /// This method:
        /// - Sets product / charge / UOM / BOM / quantity / price / tax
        /// - Calculates line amount and tax amount
        /// - Saves Job Work Order Line
        /// </summary>
        private void CreateJobWorkOrderLine(int jobOrderID, DataRow rs, string jobOrderType, int C_Tax_ID)
        {
            // Create new Job Work Order Line
            MVA143JobWorkOrderLine jobOrderLine = new MVA143JobWorkOrderLine(GetCtx(), 0, Get_TrxName());

            int M_Product_ID = Util.GetValueOfInt(rs["M_Product_ID"]);
            int C_UOM_ID = Util.GetValueOfInt(rs["C_UOM_ID"]);
            int chargeID = Util.GetValueOfInt(rs["C_Charge_ID"]);

            decimal Price = Util.GetValueOfDecimal(rs["UnitPrice"]);
            decimal LineNetAmt = Util.GetValueOfDecimal(rs["LineNetAmt"]);

            // Set basic line details
            jobOrderLine.SetAD_Client_ID(Util.GetValueOfInt(rs["AD_Client_ID"]));
            jobOrderLine.SetAD_Org_ID(Util.GetValueOfInt(rs["AD_Org_ID"]));
            jobOrderLine.SetVA143_JobWorkOrder_ID(jobOrderID);
            jobOrderLine.SetLine(Util.GetValueOfInt(rs["Line"]));

            // Set product / BOM / UOM / description details
            jobOrderLine.SetM_Product_ID(M_Product_ID);
            jobOrderLine.SetM_AttributeSetInstance_ID(Util.GetValueOfInt(rs["M_AttributeSetInstance_ID"]));
            jobOrderLine.SetC_UOM_ID(C_UOM_ID);
            jobOrderLine.SetDescription(Util.GetValueOfString(rs["Description"]));
            jobOrderLine.SetM_BOM_ID(Util.GetValueOfInt(rs["M_BOM_ID"]));

            decimal qty = Util.GetValueOfDecimal(rs["Qty"]);
            decimal priceEnt = Util.GetValueOfDecimal(rs["PriceEntered"]);
            decimal VA143_QtyConverted = Util.GetValueOfDecimal(rs["VA143_QtyConverted"]);

            // Prevent null/zero issues
            if (qty == 0) qty = Env.ZERO;
            if (priceEnt == 0) priceEnt = Env.ZERO;

            // Convert quantity if conversion exists
            decimal convertedQty = Util.GetValueOfDecimal(DB.ExecuteScalar(DBQuery.ConvertQty(M_Product_ID, C_UOM_ID, qty)));
            if (convertedQty == 0) convertedQty = qty;

            // Set quantities
            jobOrderLine.SetQtyEntered(qty);
            jobOrderLine.SetQty(qty);
            jobOrderLine.SetVA143_QtyConverted(VA143_QtyConverted);

            // Set pricing
            jobOrderLine.SetPriceEntered(priceEnt);
            jobOrderLine.SetPrice(Price);

            // Calculate line amount if not already available
            if (LineNetAmt == 0)
                LineNetAmt = Math.Round(priceEnt * VA143_QtyConverted, 2, MidpointRounding.AwayFromZero);

            jobOrderLine.SetLineNetAmt(LineNetAmt);

            //     int taxID = Util.GetValueOfInt(DB.ExecuteScalar(DBQuery.GetTaxBasedOnCharge(chargeID)));
            //     if (taxID <= 0)
            int taxID = C_Tax_ID;

            // Set tax
            jobOrderLine.SetC_Tax_ID(taxID);

            // Calculate tax amount and total line amount
            decimal taxAmt = LineNetAmt * Util.GetValueOfDecimal(DB.ExecuteScalar(DBQuery.GetTaxRate(taxID))) / 100;
            jobOrderLine.SetTaxAmt(taxAmt);
            jobOrderLine.SetVA143_TotalLineNetAmt(LineNetAmt + taxAmt);

            // Link back to requisition line
            jobOrderLine.Set_ValueNoCheck("VA143_JobWorkRequisitionLine_ID", Util.GetValueOfInt(rs["VA143_JobWorkRequisitionLine_ID"]));

            // Set charge if available
            if (chargeID > 0)
                jobOrderLine.SetC_Charge_ID(chargeID);

            // Save line
            jobOrderLine.Save();
        }

        /// <summary>
        /// Returns Job Work Order Document Type ID.
        /// Used while creating Job Work Order header.
        /// </summary>
        private int GetJobWorkOrderDocType()
        {
            return Util.GetValueOfInt(DB.ExecuteScalar(DBQuery.GetJobWorkOrderDocType(), null, Get_TrxName()));
        }

        /// <summary>
        /// Checks whether Job Work Orders already exist for the selected requisition.
        /// 
        /// This prevents duplicate Job Work Order generation.
        /// Returns comma-separated existing document numbers if found.
        /// </summary>
        private string GetExistingJobOrderDocumentNos(int requisitionID)
        {
            log.Info("Checking existing Job Orders for Requisition ID = " + requisitionID);

            string sql = @"
            SELECT DISTINCT jwo.DocumentNo
            FROM VA143_JobWorkOrderLine jol
            INNER JOIN VA143_JobWorkRequisitionLine jrl 
                ON jol.VA143_JobWorkRequisitionLine_ID = jrl.VA143_JobWorkRequisitionLine_ID
            INNER JOIN VA143_JobWorkOrder jwo 
                ON jwo.VA143_JobWorkOrder_ID = jol.VA143_JobWorkOrder_ID
            WHERE jrl.VA143_JobWorkRequisition_ID = " + requisitionID;

            DataTable dt = DB.ExecuteDataset(sql, null, Get_TrxName()).Tables[0];

            List<string> docs = new List<string>();

            // Collect all existing document numbers
            foreach (DataRow dr in dt.Rows)
            {
                string docNo = dr["DocumentNo"].ToString();
                if (!string.IsNullOrEmpty(docNo))
                    docs.Add(docNo);
            }

            string result = string.Join(",", docs);

            log.Info("Existing Job Orders Found = " + result);

            return result;
        }
    }
}