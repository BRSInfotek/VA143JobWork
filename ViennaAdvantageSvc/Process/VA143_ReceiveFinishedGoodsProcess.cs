using System;
using System.Data;
using System.Data.Common;
using System.Text;
using VAdvantage.DataBase;
using VAdvantage.Logging;
using VAdvantage.Model;
using VAdvantage.ProcessEngine;
using VAdvantage.Utility;
using VA143.Model;

namespace VA143.Process
{

    // VA143.Process.VA143_ReceiveFinishedGoodsProcess

    public class VA143_ReceiveFinishedGoodsProcess : SvrProcess
    {
        private int jobOrderID = 0;

        protected override void Prepare()
        {
            jobOrderID = GetRecord_ID();
        }

        protected override string DoIt()
        {
            if (jobOrderID <= 0)
            {
                throw new Exception("Invalid Job Work Order ID");
            }
            int doctypeID = GetJobWorkReceiptDocType();
            // Fetch Job Work Order details
            MVA143JobWorkOrder jobOrder = new MVA143JobWorkOrder(GetCtx(), jobOrderID, Get_TrxName());
            if (jobOrder == null || jobOrder.Get_ID() <= 0)
            {
                throw new Exception("Job Work Order not found");
            }

            // Check if Job Work Order complete status
            if (!"CO".Equals(jobOrder.GetDocStatus()))
            {
                return "Document must be in Complete status to generate Job Work(+).";
            }

            // Check if Job Work (+) Receipt already exists
            if (IsJobWorkReceiptExists(jobOrderID, doctypeID))
            {
                return "Job Work IN already created for this Job Work Order";
            }

            // Check issued components if required
            if (MVA143JobWorkRequisition.VA143_JOBORDERTYPE_ComponentIssuedByOrganization
                .Equals(jobOrder.GetVA143_JobOrderType(), StringComparison.OrdinalIgnoreCase))
            {

               // if (!jobOrder.Get_ValueAsBoolean("IsIssuedComponent")
                 //   throw new Exception("Issue Component not created");
            }

            string sql = "SELECT C_ConversionType_ID FROM C_ConversionType WHERE IsDefault='Y' ORDER BY C_ConversionType_ID LIMIT 1";

            int C_ConversionType_ID = Util.GetValueOfInt(DB.ExecuteScalar(sql, null, null));

            string sqlCurr = "SELECT C_Currency_ID FROM VA143_JobWorkOrder WHERE VA143_JobWorkOrder_ID=" + jobOrderID;
            int C_Currency_ID = Util.GetValueOfInt(DB.ExecuteScalar(sqlCurr, null, null));

            // Create Job Work Receipt (M_InOut)
            MVA143JobWorkInOut jobWorkReceipt = new MVA143JobWorkInOut(GetCtx(), 0, Get_TrxName());
            jobWorkReceipt.SetAD_Org_ID(jobOrder.GetAD_Org_ID());
            jobWorkReceipt.SetC_DocType_ID(doctypeID);
            jobWorkReceipt.SetC_BPartner_ID(jobOrder.GetC_BPartner_ID());
            jobWorkReceipt.SetC_BPartner_Location_ID(jobOrder.GetC_BPartner_Location_ID());
            jobWorkReceipt.SetAD_User_ID(jobOrder.GetAD_User_ID());
            jobWorkReceipt.SetM_Warehouse_ID(jobOrder.GetM_Warehouse_ID());
            //jobWorkReceipt.SetDateAcct(jobOrder.GetDocumentDate());
            jobWorkReceipt.SetDateAcct(jobOrder.GetDateOrdered());
            if (C_Currency_ID > 0)
            {
                jobWorkReceipt.SetC_Currency_ID(C_Currency_ID);
            }

            if (C_ConversionType_ID > 0)
            {
                jobWorkReceipt.SetC_ConversionType_ID(C_ConversionType_ID);
            }

            //jobWorkReceipt.SetPriorityRule(jobOrder.GetPriority());
            jobWorkReceipt.SetMovementDate(jobOrder.GetDateOrdered());
            //jobWorkReceipt.Set_ValueNoCheck("IsJobWork", true);
            jobWorkReceipt.Set_ValueNoCheck("VA143_JobWorkOrder_ID", jobOrderID);
            jobWorkReceipt.SetDocStatus("DR");
            jobWorkReceipt.SetDocAction("CO");
           // jobWorkReceipt.SetMovementType("J+");
            jobWorkReceipt.Save();

            // Create Job Work Lines
            CreateJobWorkLines(jobWorkReceipt);

            return "Job Work (+) Created: " + jobWorkReceipt.GetDocumentNo();
        }

        private bool IsJobWorkReceiptExists(int jobOrderID, int doctypeID)
        {
            string sql = "SELECT COUNT(*) FROM VA143_JobWorkInOut WHERE VA143_JobWorkOrder_ID=" + jobOrderID +
                         " AND C_DocType_ID=" + doctypeID +
                         " AND DocStatus NOT IN ('VO','RE')";
            int count = Util.GetValueOfInt(DB.ExecuteScalar(sql, null, Get_TrxName()));
            return count > 0;
        }

        private int GetJobWorkReceiptDocType()
        {
            string sql = "SELECT C_DocType_ID FROM C_DocType WHERE DocBaseType='JW+' AND AD_Client_ID=" + GetAD_Client_ID();
            return Util.GetValueOfInt(DB.ExecuteScalar(sql, null, Get_TrxName()));
        }

        private void CreateJobWorkLines(MVA143JobWorkInOut jobWorkReceipt)
        {
            string sql = @"SELECT LineNetAmt, PriceEntered, VA143_JobWorkOrderLine_ID, 
                                  M_Product_ID, C_UOM_ID, Line, Description, 
                                  Qty, C_Charge_ID, VA143_QtyConverted
                           FROM VA143_JobWorkOrderLine 
                           WHERE VA143_JobWorkOrder_ID=" + jobOrderID;

            DataSet ds = DB.ExecuteDataset(sql, null, Get_TrxName());
            if (ds == null || ds.Tables[0].Rows.Count == 0)
                return;

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                int jobOrderLineID = Util.GetValueOfInt(dr["VA143_JobWorkOrderLine_ID"]);
                int productID = Util.GetValueOfInt(dr["M_Product_ID"]);
                int uomID = Util.GetValueOfInt(dr["C_UOM_ID"]);
                int lineNo = Util.GetValueOfInt(dr["Line"]);
                string description = Util.GetValueOfString(dr["Description"]);
                decimal qty = Util.GetValueOfDecimal(dr["Qty"]);
                decimal qtyConverted = Util.GetValueOfDecimal(dr["VA143_QtyConverted"]);
                int chargeID = Util.GetValueOfInt(dr["C_Charge_ID"]);
                decimal priceEntered = Util.GetValueOfDecimal(dr["PriceEntered"]);
                decimal lineNetAmt = Util.GetValueOfDecimal(dr["LineNetAmt"]);

                if (qty == 0)
                    continue;

                MVA143JobWorkInOutLine jobWorkLine =
                    new MVA143JobWorkInOutLine(GetCtx(),0,Get_TrxName());
                jobWorkLine.SetVA143_JobWorkInOut_ID(jobWorkReceipt.GetVA143_JobWorkInOut_ID());
                jobWorkLine.SetM_Product_ID(productID);
                jobWorkLine.SetC_UOM_ID(uomID);
                jobWorkLine.SetLine(lineNo);
                jobWorkLine.SetDescription(description);
                jobWorkLine.SetQtyEntered(qty);
                jobWorkLine.SetMovementQty(qtyConverted);
                jobWorkLine.SetM_Locator_ID(GetDefaultLocator(jobWorkReceipt.GetM_Warehouse_ID()));
                jobWorkLine.Set_ValueNoCheck("VA143_JobWorkOrderLine_ID", jobOrderLineID);

                // Set Charge & Amount
                jobWorkLine.Set_ValueNoCheck("C_Charge_ID", chargeID);
                jobWorkLine.Set_ValueNoCheck("Price", priceEntered); // Mukesh logic kept

                jobWorkLine.Save();
            }
        }

        private int GetDefaultLocator(int warehouseID)
        {
            string sql = "SELECT M_Locator_ID FROM M_Locator WHERE M_Warehouse_ID=" +
                         warehouseID + " AND IsDefault='Y'";
            int locatorID = Util.GetValueOfInt(DB.ExecuteScalar(sql, null, Get_TrxName()));

            if (locatorID <= 0)
            {
                throw new Exception("Default Locator not found for Warehouse ID: " + warehouseID);
            }
            return locatorID;
        }
    }
}
