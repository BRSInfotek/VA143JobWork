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
    /// <summary>
    /// Process Class:
    /// This process creates a Job Work Out / Component Issue document
    /// from a selected Job Work Order.
    /// 
    /// Main Flow:
    /// 1. Validate selected Job Work Order
    /// 2. Check whether Job Work Out already exists
    /// 3. Create Job Work InOut header (Job Work Out)
    /// 4. Create Job Work InOut lines from Job Work Component Lines
    /// 5. Link created InOut back to Job Work Order
    /// </summary>
    public class VA143_IssueComponentProcess : SvrProcess
    {
        /// <summary>
        /// Stores selected Job Work Order ID from process context.
        /// </summary>
        private int jobOrderId = 0;

        /// <summary>
        /// Prepare method is called before DoIt().
        /// 
        /// Purpose:
        /// - Reads selected Job Work Order ID from process context.
        /// </summary>
        protected override void Prepare()
        {
            jobOrderId = GetRecord_ID(); // Get selected Job Work Order ID
        }

        /// <summary>
        /// Main process execution method.
        /// 
        /// Steps:
        /// 1. Validate Job Work Order ID
        /// 2. Fetch Job Work Issue DocType
        /// 3. Validate duplicate Job Work Out should not exist
        /// 4. Fetch required currency and conversion type
        /// 5. Create Job Work InOut header
        /// 6. Create Job Work InOut lines from component lines
        /// 7. Update Job Work Order with generated InOut ID
        /// </summary>
        protected override string DoIt()
        {
            if (jobOrderId <= 0)
            {
                return "Invalid Job Work Order";
            }

            // Fetch Job Work Issue document type
            int docTypeID = GetJobWorkIssueDocType();

            // Fetch selected Job Work Order
            MVA143JobWorkOrder jobOrder = new MVA143JobWorkOrder(GetCtx(), jobOrderId, Get_TrxName());

            // Optional validation for completed status (currently disabled)
            if (false && !"CO".Equals(jobOrder.GetDocStatus()))
            {
                return "Document must be in Complete status to generate Job Work(-).";
            }

            // Check if Job Work Out already exists for this Job Work Order
            if (JobWorkIssueExists(jobOrderId, docTypeID))
            {
                return "Job Work Out already exists for this Vendor & Location.";
            }

            // Fetch default Conversion Type
            string sql = "SELECT MIN(C_ConversionType_ID) FROM C_ConversionType WHERE IsDefault='Y'";
            int C_ConversionType_ID = Util.GetValueOfInt(DB.ExecuteScalar(sql, null, null));

            // Fetch Currency from Job Work Order
            string sqlCurr = "SELECT C_Currency_ID FROM VA143_JobWorkOrder WHERE VA143_JobWorkOrder_ID=" + jobOrderId;
            int C_Currency_ID = Util.GetValueOfInt(DB.ExecuteScalar(sqlCurr, null, null));

            // ==========================================================
            // Create Job Work InOut Header (Job Work Out)
            // ==========================================================
            MVA143JobWorkInOut jobWorkIssue = new MVA143JobWorkInOut(GetCtx(), 0, Get_TrxName());

            DateTime now = DateTime.Now;

            if (docTypeID <= 0)
            {
                throw new Exception("No valid Job Work Issue Document Type found.");
            }

            // Set document type and initial document workflow values
            jobWorkIssue.SetC_DocType_ID(docTypeID);
            jobWorkIssue.SetDocStatus("DR");
            jobWorkIssue.SetDocAction("CO");
            //jobWorkIssue.SetMovementType("J-");

            // Fetch and copy details from Job Work Order
            jobWorkIssue.SetC_BPartner_ID(jobOrder.GetC_BPartner_ID());
            jobWorkIssue.SetC_BPartner_Location_ID(jobOrder.GetC_BPartner_Location_ID());
            jobWorkIssue.SetAD_User_ID(jobOrder.GetAD_User_ID());
            jobWorkIssue.SetM_Warehouse_ID(jobOrder.GetM_Warehouse_ID());
            // jobWorkIssue.SetPriorityRule(jobOrder.GetPriority());
            // jobWorkIssue.SetDateAcct(jobOrder.GetDocumentDate());

            // Set Currency if available
            if (C_Currency_ID > 0)
            {
                jobWorkIssue.SetC_Currency_ID(C_Currency_ID);
            }

            // Set Conversion Type if available
            if (C_ConversionType_ID > 0)
            {
                jobWorkIssue.SetC_ConversionType_ID(C_ConversionType_ID);
            }

            // Set movement/accounting dates
            jobWorkIssue.SetMovementDate(jobOrder.GetDateOrdered());
            jobWorkIssue.SetDateAcct(now);

            // Link back to Job Work Order
            jobWorkIssue.Set_ValueNoCheck("VA143_JobWorkOrder_ID", jobOrderId);

            // Save Job Work InOut header
            jobWorkIssue.Save();

            int jobWorkIssueID = jobWorkIssue.Get_ID();

            // Create Job Work Out lines from component lines
            CreateJobWorkLines(jobWorkIssueID);

            // Update Job Work Order with created InOut ID
            UpdateJobOrderWithInOutID(jobOrderId, jobWorkIssueID);

            return "Job Work Out Created: " + jobWorkIssue.GetDocumentNo();
        }

        /// <summary>
        /// Creates Job Work InOut Lines from Job Work Component Lines.
        /// 
        /// Logic:
        /// - Fetches warehouse and default locator
        /// - Validates component lines exist
        /// - Reads all component lines for selected Job Work Order
        /// - Creates one Job Work InOut line per component line
        /// </summary>
        private void CreateJobWorkLines(int jobWorkIssueID)
        {
            // Fetch created Job Work InOut header
            MVA143JobWorkInOut jobWorkIssue = new MVA143JobWorkInOut(GetCtx(), jobWorkIssueID, Get_TrxName());

            // Fetch Warehouse ID from Job Work InOut
            int warehouseID = jobWorkIssue.GetM_Warehouse_ID();

            // Fetch default locator for warehouse
            int locatorID = GetDefaultLocator(warehouseID);
            if (locatorID <= 0)
            {
                throw new Exception("No default Locator found for Warehouse ID: " + warehouseID);
            }

            // Validate that component lines exist for this Job Work Order
            if (!HasValidJobLineComponents(jobOrderId))
            {
                throw new Exception("No valid Job Line Components found");
            }

            bool hasCreatedLines = false;

            // Fetch all component lines linked to Job Work Order Lines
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
                    decimal qty = Util.GetValueOfDecimal(rs["VA143_ComponentQty"]);
                    decimal VA143_ConvertedQty = Util.GetValueOfDecimal(rs["VA143_ConvertedQty"]);
                    int chargeID = Util.GetValueOfInt(rs["C_Charge_ID"]);

                    // Create new Job Work InOut Line
                    MVA143JobWorkInOutLine jobWorkLine = new MVA143JobWorkInOutLine(GetCtx(), 0, Get_TrxName());

                    // Set line values
                    jobWorkLine.SetVA143_JobWorkInOut_ID(jobWorkIssueID);
                    //jobWorkLine.SetM_InOut_ID(jobWorkIssueID);
                    jobWorkLine.SetM_Product_ID(productId);
                    jobWorkLine.SetC_UOM_ID(uomId);
                    jobWorkLine.SetLine(lineNo);
                    jobWorkLine.SetMovementQty(VA143_ConvertedQty);
                    jobWorkLine.SetQtyEntered(qty);
                    jobWorkLine.SetM_Locator_ID(locatorID);

                    // Link back to component line and Job Work Order line
                    jobWorkLine.Set_ValueNoCheck("VA143_JWComponentLine_ID", componentID);
                    jobWorkLine.Set_ValueNoCheck("VA143_JobWorkOrderLine_ID", C_JobOrderLine_ID);

                    // Set charge if available
                    jobWorkLine.SetC_Charge_ID(chargeID);

                    // Save Job Work InOut Line
                    jobWorkLine.Save();

                    hasCreatedLines = true;
                }
            }

            // Optional future update to mark Job Work Order as component issued
            //if (hasCreatedLines)
            //{
            //    UpdateIsIssuedComponent(jobOrderId);
            //}
        }

        /// <summary>
        /// Updates Job Work Order header flag IsIssuedComponent='Y'.
        /// 
        /// Note:
        /// This method is currently not called because related code is commented.
        /// </summary>
        private void UpdateIsIssuedComponent(int jobOrderId)
        {
            string sql = "UPDATE VA143_JobWorkOrder SET IsIssuedComponent='Y' WHERE VA143_JobWorkOrder_ID=" + jobOrderId;
            DB.ExecuteQuery(sql, null, Get_TrxName());
        }

        /// <summary>
        /// Returns Document Type ID for Job Work Issue / Job Work Out.
        /// 
        /// Uses DocBaseType = 'JW-'
        /// </summary>
        private int GetJobWorkIssueDocType()
        {
            string sql = "SELECT C_DocType_ID FROM C_DocType WHERE DocBaseType='JW-' AND AD_Client_ID=" + GetAD_Client_ID();
            return Util.GetValueOfInt(DB.ExecuteScalar(sql, null, Get_TrxName()));
        }

        /// <summary>
        /// Returns default Locator ID for a given Warehouse.
        /// 
        /// Used while creating Job Work InOut Lines.
        /// </summary>
        private int GetDefaultLocator(int warehouseID)
        {
            string sql = "SELECT M_Locator_ID FROM M_Locator WHERE M_Warehouse_ID=" + warehouseID + " AND IsDefault='Y' AND IsActive='Y'";
            return Util.GetValueOfInt(DB.ExecuteScalar(sql, null, Get_TrxName()));
        }

        /// <summary>
        /// Checks whether valid active Job Work Component Lines exist
        /// for the selected Job Work Order.
        /// 
        /// Returns:
        /// - true  = component lines exist
        /// - false = no component lines found
        /// </summary>
        private bool HasValidJobLineComponents(int jobOrderId)
        {
            string sql = @"SELECT COUNT(*) FROM VA143_JWComponentLine 
                           WHERE VA143_JobWorkOrderLine_ID IN 
                           (SELECT VA143_JobWorkOrderLine_ID FROM VA143_JobWorkOrderLine WHERE VA143_JobWorkOrder_ID=" + jobOrderId + @")
                           AND IsActive='Y'";
            int count = Util.GetValueOfInt(DB.ExecuteScalar(sql, null, Get_TrxName()));
            return count > 0;
        }

        /// <summary>
        /// Checks whether a Job Work Issue / Job Work Out already exists
        /// for the selected Job Work Order and DocType.
        /// 
        /// Excludes:
        /// - Voided (VO)
        /// - Reversed (RE)
        /// 
        /// Returns:
        /// - true  = already exists
        /// - false = not exists
        /// </summary>
        private bool JobWorkIssueExists(int jobOrderId, int docTypeID)
        {
            string sql = "SELECT COUNT(*) FROM VA143_JobWorkInOut WHERE VA143_JobWorkOrder_ID=" + jobOrderId +
                " AND C_DocType_ID=" + docTypeID +
                " AND DocStatus NOT IN ('VO','RE')";
            int count = Util.GetValueOfInt(DB.ExecuteScalar(sql, null, Get_TrxName()));
            return count > 0;
        }

        /// <summary>
        /// Updates Job Work Order with created Job Work InOut ID.
        /// 
        /// This creates link between:
        /// - Job Work Order
        /// - Generated Job Work Out document
        /// </summary>
        private void UpdateJobOrderWithInOutID(int jobOrderId, int inOutId)
        {
            string sql = "UPDATE VA143_JobWorkOrder SET VA143_JobWorkInOut_ID=" + inOutId + " WHERE VA143_JobWorkOrder_ID=" + jobOrderId;
            DB.ExecuteQuery(sql, null, Get_TrxName());
        }
    }
}