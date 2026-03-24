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
    //  VA143.Process.VA143_GenerateJobWorkOrderProcess
    public class VA143_GenerateJobWorkOrderProcess : SvrProcess
    {
        private int requisitionID = 0;

        private List<string> jobWorkOrderNo = new List<string>();
        private Dictionary<string, int> jobOrderMap = new Dictionary<string, int>();

        protected override void Prepare()
        {
            requisitionID = GetRecord_ID();
        }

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

            int C_Tax_ID = Util.GetValueOfInt(DB.ExecuteScalar(
            @"SELECT C_Tax_ID 
              FROM C_Tax 
              WHERE IsDefault='Y' 
                AND IsActive='Y' 
                AND AD_Client_ID=" + GetAD_Client_ID(),
            null, Get_TrxName()));
            MTax tax = C_Tax_ID > 0 ? new MTax(GetCtx(), C_Tax_ID, Get_TrxName()) : null;



            //// Default Tax
            //MTax tax = new Query(GetCtx(), MTax.Table_Name, "IsDefault=?", null)
            //    .SetClient_ID()
            //    .SetOnlyActiveRecords(true)
            //    .SetParameters("Y")
            //    .FirstOnly();

            

            // Fetch requisition lines
            DataSet dsLines = DB.ExecuteDataset(DBQuery.GetRequisitionLines(requisitionID), null, Get_TrxName());

            foreach (DataRow rs in dsLines.Tables[0].Rows)
            {
                int bpartnerID = Util.GetValueOfInt(rs["C_BPartner_ID"]);
                int locationID = Util.GetValueOfInt(rs["C_BPartner_Location_ID"]);
                string key = bpartnerID + "_" + locationID;
                int jobOrderID;

                if (jobOrderMap.ContainsKey(key))
                {
                    jobOrderID = jobOrderMap[key];
                }
                else
                {
                    jobOrderID = CreateJobWorkOrder(rs, adUserId, warehouseId, priorityRule, dateDoc, jobOrderType, dateRequired, M_PriceList_ID);
                    jobOrderMap.Add(key, jobOrderID);
                }

                CreateJobWorkOrderLine(jobOrderID, rs, jobOrderType, tax.GetC_Tax_ID());
            }

            return "Job Work Orders " + string.Join(",", jobWorkOrderNo) + " Created Successfully!";
        }

        private int CreateJobWorkOrder(DataRow rs, int adUserId, int warehouseId, string priorityRule,
            DateTime? dateDoc, string jobOrderType, DateTime? dateRequired, int M_PriceList_ID)
        {

            int bPartnerID = Util.GetValueOfInt(rs["C_BPartner_ID"]);
            if (adUserId <= 0)
            { 
                string sql = "SELECT AD_User_ID FROM AD_User WHERE C_BPartner_ID=" + bPartnerID + " LIMIT 1";
                adUserId = Util.GetValueOfInt(DB.ExecuteScalar(sql, null, null));
            }
            MVA143JobWorkOrder jobOrder = new MVA143JobWorkOrder(GetCtx(), 0, Get_TrxName());

            jobOrder.SetAD_Client_ID(Util.GetValueOfInt(rs["AD_Client_ID"]));
            jobOrder.SetAD_Org_ID(Util.GetValueOfInt(rs["AD_Org_ID"]));
            jobOrder.SetC_DocType_ID(GetJobWorkOrderDocType());
            jobOrder.SetC_BPartner_ID(Util.GetValueOfInt(rs["C_BPartner_ID"]));
            jobOrder.SetC_BPartner_Location_ID(Util.GetValueOfInt(rs["C_BPartner_Location_ID"]));
            jobOrder.Set_ValueNoCheck("VA143_JobWorkRequisitionLine_ID", Util.GetValueOfInt(rs["VA143_JobWorkRequisitionLine_ID"]));
           // jobOrder.Set_ValueNoCheck("VA143_JobWorkRequisition_ID", requisitionID);
            jobOrder.Set_ValueNoCheck("VA143_JobOrderType", jobOrderType);
            if(adUserId > 0)
            {
                jobOrder.SetAD_User_ID(adUserId);
            }           
            jobOrder.SetM_PriceList_ID(M_PriceList_ID);
            jobOrder.SetM_Warehouse_ID(warehouseId);
            jobOrder.Set_ValueNoCheck("VA143_PriorityRule", priorityRule);

            if (dateDoc == null)
                dateDoc = DateTime.Now;
            if (dateRequired == null)
                dateRequired = DateTime.Now;

            jobOrder.SetDateOrdered(dateDoc.Value);
            jobOrder.SetVA143_RequiredDate(dateRequired.Value);

            //jobOrder.SetDateRequired(dateRequired.Value);

            jobOrder.SetDocStatus("DR");
            jobOrder.SetDocAction("CO");

            int C_ConversionType_ID = Util.GetValueOfInt(DB.ExecuteScalar(DBQuery.GetDefaultConversionType()));
            jobOrder.Set_ValueNoCheck("C_ConversionType_ID", C_ConversionType_ID);

            int currencyId = Util.GetValueOfInt(DB.ExecuteScalar(DBQuery.GetCurrencyFromPriceList(M_PriceList_ID)));
            if (currencyId != 0)
                jobOrder.Set_ValueNoCheck("C_Currency_ID", currencyId);
            else
                jobOrder.Set_ValueNoCheck("C_Currency_ID", GetCtx().GetContextAsInt("#C_Currency_ID"));// Env.GetContextAsInt(GetCtx(), "#C_Currency_ID"));
                                                                                                       //  jobOrder.Save();
            jobOrder.Save();
           // DB.Commit(true, Get_TrxName());
            string doc = jobOrder.GetDocumentNo();
            jobWorkOrderNo.Add(jobOrder.GetDocumentNo());

            return jobOrder.Get_ID();
        }

        private void CreateJobWorkOrderLine(int jobOrderID, DataRow rs, string jobOrderType, int C_Tax_ID)
        {
            MVA143JobWorkOrderLine jobOrderLine = new MVA143JobWorkOrderLine(GetCtx(), 0, Get_TrxName());

            int M_Product_ID = Util.GetValueOfInt(rs["M_Product_ID"]);
            int C_UOM_ID = Util.GetValueOfInt(rs["C_UOM_ID"]);
            int chargeID = Util.GetValueOfInt(rs["C_Charge_ID"]);

            decimal Price = Util.GetValueOfDecimal(rs["UnitPrice"]);
            decimal LineNetAmt = Util.GetValueOfDecimal(rs["LineNetAmt"]);

            jobOrderLine.SetAD_Client_ID(Util.GetValueOfInt(rs["AD_Client_ID"]));
            jobOrderLine.SetAD_Org_ID(Util.GetValueOfInt(rs["AD_Org_ID"]));
            jobOrderLine.SetVA143_JobWorkOrder_ID(jobOrderID);
            jobOrderLine.SetLine(Util.GetValueOfInt(rs["Line"]));

            jobOrderLine.SetM_Product_ID(M_Product_ID);
            jobOrderLine.SetM_AttributeSetInstance_ID(Util.GetValueOfInt(rs["M_AttributeSetInstance_ID"]));
            jobOrderLine.SetC_UOM_ID(C_UOM_ID);
            jobOrderLine.SetDescription(Util.GetValueOfString(rs["Description"]));
            jobOrderLine.SetM_BOM_ID(Util.GetValueOfInt(rs["M_BOM_ID"]));

            decimal qty = Util.GetValueOfDecimal(rs["Qty"]);
            decimal priceEnt = Util.GetValueOfDecimal(rs["PriceEntered"]);
            decimal VA143_QtyConverted = Util.GetValueOfDecimal(rs["VA143_QtyConverted"]);

            if (qty == 0) qty = Env.ZERO;
            if (priceEnt == 0) priceEnt = Env.ZERO;

            decimal convertedQty = Util.GetValueOfDecimal(DB.ExecuteScalar(DBQuery.ConvertQty(M_Product_ID, C_UOM_ID, qty)));
            if (convertedQty == 0) convertedQty = qty;

            jobOrderLine.SetQtyEntered(qty);
            jobOrderLine.SetQty(qty);
            jobOrderLine.SetVA143_QtyConverted(VA143_QtyConverted);

            jobOrderLine.SetPriceEntered(priceEnt);
            jobOrderLine.SetPrice(Price);

            if (LineNetAmt == 0)
                LineNetAmt = Math.Round(priceEnt * VA143_QtyConverted, 2, MidpointRounding.AwayFromZero);

            jobOrderLine.SetLineNetAmt(LineNetAmt);

       //     int taxID = Util.GetValueOfInt(DB.ExecuteScalar(DBQuery.GetTaxBasedOnCharge(chargeID)));
       //     if (taxID <= 0)
              int taxID = C_Tax_ID;

            jobOrderLine.SetC_Tax_ID(taxID);

            decimal taxAmt = LineNetAmt * Util.GetValueOfDecimal(DB.ExecuteScalar(DBQuery.GetTaxRate(taxID))) / 100;
            jobOrderLine.SetTaxAmt(taxAmt);
            jobOrderLine.SetVA143_TotalLineNetAmt(LineNetAmt + taxAmt);

            jobOrderLine.Set_ValueNoCheck("VA143_JobWorkRequisitionLine_ID", Util.GetValueOfInt(rs["VA143_JobWorkRequisitionLine_ID"]));

            if (chargeID > 0)
                jobOrderLine.SetC_Charge_ID(chargeID);

            jobOrderLine.Save();

            //jobOrderLine.Save();
        }

        private int GetJobWorkOrderDocType()
        {
            return Util.GetValueOfInt(DB.ExecuteScalar(DBQuery.GetJobWorkOrderDocType(), null, Get_TrxName()));
        }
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
