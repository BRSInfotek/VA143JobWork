using System;
using System.Data;
using System.Text;
using VAdvantage.DataBase;
using VAdvantage.Logging;
using VAdvantage.Model;
using VAdvantage.ProcessEngine;
using VAdvantage.Utility;
//using VIS.DBase;
using VA143.Model;

namespace VA143.Process
{
    // VA143.Process.VA143_IssueComponentProcess
    public class VA143_IssueComponentProcess : SvrProcess
    {
        private int jobOrderId = 0;

        protected override void Prepare()
        {
            jobOrderId = GetRecord_ID(); // Get selected Job Work Order ID
        }

        protected override string DoIt()
        {
            if (jobOrderId <= 0)
            {
                return "Invalid Job Work Order";
            }
            int docTypeID = GetJobWorkIssueDocType();
            // Fetch Job Order
            MVA143JobWorkOrder jobOrder = new MVA143JobWorkOrder(GetCtx(), jobOrderId, Get_TrxName());
            if (false && !"CO".Equals(jobOrder.GetDocStatus()))
            {
                return "Document must be in Complete status to generate Job Work(-).";
            }

            // Check if already exists
            if (JobWorkIssueExists(jobOrderId, docTypeID))
            {
                //throw new Exception("Job Work (-) already exists for this Vendor & Location.");
                return "Job Work Out already exists for this Vendor & Location.";
            }

            string sql = "SELECT MIN(C_ConversionType_ID) FROM C_ConversionType WHERE IsDefault='Y'";

            int C_ConversionType_ID = Util.GetValueOfInt(DB.ExecuteScalar(sql, null, null));

            string sqlCurr = "SELECT C_Currency_ID FROM VA143_JobWorkOrder WHERE VA143_JobWorkOrder_ID=" + jobOrderId;
            int C_Currency_ID = Util.GetValueOfInt(DB.ExecuteScalar(sqlCurr, null, null));

            // Create Job Work Issue (M_InOut -> VA143)
            MVA143JobWorkInOut jobWorkIssue = new MVA143JobWorkInOut(GetCtx(), 0, Get_TrxName());

            DateTime now = DateTime.Now;

            
            if (docTypeID <= 0)
            {
                throw new Exception("No valid Job Work Issue Document Type found.");
            }

            jobWorkIssue.SetC_DocType_ID(docTypeID);
            jobWorkIssue.SetDocStatus("DR");
            jobWorkIssue.SetDocAction("CO");
            //jobWorkIssue.SetMovementType("J-");

            // Fetch details from Job Work Order
            jobWorkIssue.SetC_BPartner_ID(jobOrder.GetC_BPartner_ID());
            jobWorkIssue.SetC_BPartner_Location_ID(jobOrder.GetC_BPartner_Location_ID());
            jobWorkIssue.SetAD_User_ID(jobOrder.GetAD_User_ID());
            jobWorkIssue.SetM_Warehouse_ID(jobOrder.GetM_Warehouse_ID());
            // jobWorkIssue.SetPriorityRule(jobOrder.GetPriority());
           // jobWorkIssue.SetDateAcct(jobOrder.GetDocumentDate());
            if(C_Currency_ID > 0)
            {
                jobWorkIssue.SetC_Currency_ID(C_Currency_ID);
            }
            
            if(C_ConversionType_ID > 0)
            {
                jobWorkIssue.SetC_ConversionType_ID(C_ConversionType_ID);
            }
            jobWorkIssue.SetMovementDate(jobOrder.GetDateOrdered());
            jobWorkIssue.SetDateAcct(now);
            //jobWorkIssue.Set_ValueNoCheck("IsJobWork", true);
            jobWorkIssue.Set_ValueNoCheck("VA143_JobWorkOrder_ID", jobOrderId);
            jobWorkIssue.Save();

            int jobWorkIssueID = jobWorkIssue.Get_ID();

            // Create Lines
            CreateJobWorkLines(jobWorkIssueID);

            // Update JobOrder with InOutID
            UpdateJobOrderWithInOutID(jobOrderId, jobWorkIssueID);

            return "Job Work Out Created: " + jobWorkIssue.GetDocumentNo();
        }

        private void CreateJobWorkLines(int jobWorkIssueID)
        {
            // Fetch Warehouse ID
            MVA143JobWorkInOut jobWorkIssue = new MVA143JobWorkInOut(GetCtx(), jobWorkIssueID, Get_TrxName());
            int warehouseID = jobWorkIssue.GetM_Warehouse_ID();

            int locatorID = GetDefaultLocator(warehouseID);
            if (locatorID <= 0)
            {
                throw new Exception("No default Locator found for Warehouse ID: " + warehouseID);
            }

            // Validate component existence
            if (!HasValidJobLineComponents(jobOrderId))
            {
                throw new Exception("No valid Job Line Components found");
            }

            bool hasCreatedLines = false;

            //string sql = @"SELECT VA143_JobWorkOrderLine_ID,VA143_JWComponentLine_ID, M_Product_ID, 
            //                      C_UOM_ID, LineNo, Description, QtyEntered
            //               FROM VA143_JWComponentLine 
            //               WHERE VA143_JobWorkOrderLine_ID IN 
            //               (SELECT VA143_JobWorkOrderLine_ID FROM VA143_JobWorkOrderLine WHERE VA143_JobWorkOrder_ID=" + jobOrderId + ")";

            string sql = @"SELECT jcl.VA143_JobWorkOrderLine_ID, jcl.VA143_JWComponentLine_ID, jcl.M_Product_ID, 
                                  jcl.C_UOM_ID, jcl.Line, jcl.VA143_ComponentQty, jol.C_Charge_ID, jcl.VA143_ConvertedQty
                           FROM VA143_JWComponentLine jcl
                            JOIN VA143_JobWorkOrderLine jol ON jol.VA143_JobWorkOrderLine_ID=jcl.VA143_JobWorkOrderLine_ID
                           WHERE jcl.VA143_JobWorkOrderLine_ID IN 
                           (SELECT VA143_JobWorkOrderLine_ID FROM VA143_JobWorkOrderLine WHERE VA143_JobWorkOrder_ID=" + jobOrderId + ")";

            DataSet ds = DB.ExecuteDataset(sql, null, Get_TrxName());

            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow rs in ds.Tables[0].Rows)
                {
                    int componentID = Util.GetValueOfInt(rs["VA143_JWComponentLine_ID"]);
                    int C_JobOrderLine_ID = Util.GetValueOfInt(rs["VA143_JobWorkOrderLine_ID"]);
                    int productId = Util.GetValueOfInt(rs["M_Product_ID"]);
                    int uomId = Util.GetValueOfInt(rs["C_UOM_ID"]);
                    int lineNo = Util.GetValueOfInt(rs["Line"]);
                    //decimal qty = Util.GetValueOfDecimal(rs["QtyEntered"]);
                    decimal qty = Util.GetValueOfDecimal(rs["VA143_ComponentQty"]);
                    decimal VA143_ConvertedQty = Util.GetValueOfDecimal(rs["VA143_ConvertedQty"]);
                    int chargeID = Util.GetValueOfInt(rs["C_Charge_ID"]);

                    MVA143JobWorkInOutLine jobWorkLine = new MVA143JobWorkInOutLine(GetCtx(), 0, Get_TrxName());
                    jobWorkLine.SetVA143_JobWorkInOut_ID(jobWorkIssueID);
                    //jobWorkLine.SetM_InOut_ID(jobWorkIssueID);
                    jobWorkLine.SetM_Product_ID(productId);
                    jobWorkLine.SetC_UOM_ID(uomId);
                    jobWorkLine.SetLine(lineNo);
                    jobWorkLine.SetMovementQty(VA143_ConvertedQty);
                    jobWorkLine.SetQtyEntered(qty);
                    jobWorkLine.SetM_Locator_ID(locatorID);
                    jobWorkLine.Set_ValueNoCheck("VA143_JWComponentLine_ID", componentID);
                    jobWorkLine.Set_ValueNoCheck("VA143_JobWorkOrderLine_ID", C_JobOrderLine_ID);
                    jobWorkLine.SetC_Charge_ID(chargeID);
                    jobWorkLine.Save();

                    hasCreatedLines = true;
                }
            }

            //if (hasCreatedLines)
            //{
            //    UpdateIsIssuedComponent(jobOrderId);
            //}
        }

        private void UpdateIsIssuedComponent(int jobOrderId)
        {
            string sql = "UPDATE VA143_JobWorkOrder SET IsIssuedComponent='Y' WHERE VA143_JobWorkOrder_ID=" + jobOrderId;
            DB.ExecuteQuery(sql, null, Get_TrxName());
        }

        private int GetJobWorkIssueDocType()
        {
            string sql = "SELECT C_DocType_ID FROM C_DocType WHERE DocBaseType='JW-' AND AD_Client_ID=" + GetAD_Client_ID();
            return Util.GetValueOfInt(DB.ExecuteScalar(sql, null, Get_TrxName()));
        }

        private int GetDefaultLocator(int warehouseID)
        {
            string sql = "SELECT M_Locator_ID FROM M_Locator WHERE M_Warehouse_ID=" + warehouseID + " AND IsDefault='Y' AND IsActive='Y'";
            return Util.GetValueOfInt(DB.ExecuteScalar(sql, null, Get_TrxName()));
        }

        private bool HasValidJobLineComponents(int jobOrderId)
        {
            string sql = @"SELECT COUNT(*) FROM VA143_JWComponentLine 
                           WHERE VA143_JobWorkOrderLine_ID IN 
                           (SELECT VA143_JobWorkOrderLine_ID FROM VA143_JobWorkOrderLine WHERE VA143_JobWorkOrder_ID=" + jobOrderId + @")
                           AND IsActive='Y'";
            int count = Util.GetValueOfInt(DB.ExecuteScalar(sql, null, Get_TrxName()));
            return count > 0;
        }

        private bool JobWorkIssueExists(int jobOrderId, int docTypeID)
        {
            string sql = "SELECT COUNT(*) FROM VA143_JobWorkInOut WHERE VA143_JobWorkOrder_ID=" + jobOrderId + 
                " AND C_DocType_ID=" + docTypeID +
                " AND DocStatus NOT IN ('VO','RE')";
            int count = Util.GetValueOfInt(DB.ExecuteScalar(sql, null, Get_TrxName()));
            return count > 0;
        }

        private void UpdateJobOrderWithInOutID(int jobOrderId, int inOutId)
        {
            string sql = "UPDATE VA143_JobWorkOrder SET VA143_JobWorkInOut_ID=" + inOutId + " WHERE VA143_JobWorkOrder_ID=" + jobOrderId;
            DB.ExecuteQuery(sql, null, Get_TrxName());
        }
    }
}
