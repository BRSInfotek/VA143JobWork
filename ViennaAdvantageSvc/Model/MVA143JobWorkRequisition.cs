using VAdvantage.Utility;
using VAdvantage.DataBase;
using System.Data;
using VAdvantage.Model;
using System;
using VAdvantage.Classes;
using System.Data.SqlClient;
using System.Collections.Generic;
using VAdvantage.Process;
using System.IO;

namespace VA143.Model
{
    class MVA143JobWorkRequisition : X_VA143_JobWorkRequisition, DocAction
    {

        private string m_processMsg = null;
        private bool m_justPrepared = false;

        /***
      * 	Standard Constructor
      *	@param ctx context
      *	@param X_VA143_JobWorkRequisition_ID User
      *	@param trxName trx
      */
        public MVA143JobWorkRequisition(Ctx ctx, int X_VA143_JobWorkRequisition_ID, Trx trxName)
            : base(ctx, X_VA143_JobWorkRequisition_ID, trxName)
        {

        }

        /**
         * 	Load Constructor
         *	@param ctx context
         *	@param dr result set
         *	@param trxName trx
         */
        public MVA143JobWorkRequisition(Ctx ctx, DataRow dr, Trx trxName)
            : base(ctx, dr, trxName)
        {

        }

        protected override bool BeforeSave(bool newRecord)
        {
            string docDateStr = GetVA143_DocumentDate().Value.ToString("yyyy-MM-dd");
            string reqDateStr = GetVA143_RequiredDate().Value.ToString("yyyy-MM-dd");

            if (string.Compare(reqDateStr, docDateStr) < 0)
            {
                log.SaveError("Error:", "Date Required must be greater than or equal to Document Date.");
                return false;
            }
            return true;
        }
        public bool ApproveIt()
        {
            return false;
            //throw new NotImplementedException();
        }

        public bool CloseIt()
        {
            log.Info(ToString());

            m_processMsg = ModelValidationEngine.Get().FireDocValidate(this, ModelValidatorVariables.DOCTIMING_BEFORE_COMPLETE);
            if (m_processMsg != null)
                return false;

            bool ok_to_close = false;

            if (DOCSTATUS_Completed.Equals(GetDocStatus()))
            {
                SetProcessed(true);
                SetDocAction(DOCACTION_None);
                ok_to_close = true;
            }
            else
                return false;

            m_processMsg = ModelValidationEngine.Get().FireDocValidate(this, ModelValidatorVariables.DOCTIMING_AFTER_COMPLETE);
            if (m_processMsg != null)
                return false;

            return ok_to_close;
        }

        public String CompleteIt()
        {
            if (!m_justPrepared)
            {
                string status = PrepareIt();
                if (!DocActionVariables.STATUS_INPROGRESS.Equals(status))
                    return status;
            }

            m_processMsg = ModelValidationEngine.Get().FireDocValidate(this, ModelValidatorVariables.DOCTIMING_BEFORE_COMPLETE);
            if (m_processMsg != null)
                return DocActionVariables.STATUS_INVALID;


            m_processMsg = ModelValidationEngine.Get().FireDocValidate(this, ModelValidatorVariables.DOCTIMING_AFTER_COMPLETE);
            if (m_processMsg != null)
            {
                return DocActionVariables.STATUS_INVALID;
            }

            SetProcessed(true);
            SetDocAction(DOCACTION_Close);
            return DocActionVariables.STATUS_COMPLETED;
        }

        public FileInfo CreatePDF()
        {
            return null;
            //throw new NotImplementedException();
        }


        public string GetDocBaseType()
        {
            return null;
            //throw new NotImplementedException();
        }

        public DateTime? GetDocumentDate()
        {
            return null;
            //throw new NotImplementedException();
        }

        public string GetDocumentInfo()
        {
            return null;
            //throw new NotImplementedException();
        }



        public Env.QueryParams GetLineOrgsQueryInfo()
        {
            return null;

            //throw new NotImplementedException();
        }

        public string GetProcessMsg() { return m_processMsg; }
        public int GetDoc_User_ID() { return GetCreatedBy(); }
        public int GetC_Currency_ID() { return 0; }
        public decimal GetApprovalAmt() { return 0; }

        public bool InvalidateIt()
        {
            return true;
            //throw new NotImplementedException();
        }

        public string PrepareIt()
        {
            log.Info("==== PrepareIt START ====");
            log.Info("Requisition ID = " + GetVA143_JobWorkRequisition_ID());

            m_processMsg = ModelValidationEngine.Get().FireDocValidate(this, ModelValidatorVariables.DOCTIMING_BEFORE_COMPLETE);
            if (m_processMsg != null)
            {
                log.Warning("Model Validation Failed (Before Complete): " + m_processMsg);
                return DocActionVariables.STATUS_INVALID;
            }

            // 🔥 NEW VALIDATION: CHECK LINES EXIST
            string lineCountSql = @"SELECT COUNT(*) 
                            FROM VA143_JobWorkRequisitionLine 
                            WHERE VA143_JobWorkRequisition_ID=" + GetVA143_JobWorkRequisition_ID();

            int lineCount = Util.GetValueOfInt(DB.ExecuteScalar(lineCountSql, null, Get_Trx()));

            log.Info("Line Count = " + lineCount);

            if (lineCount == 0)
            {
                m_processMsg = "Cannot Complete: No Requisition Lines found.";

                log.Warning(m_processMsg);

                return DocActionVariables.STATUS_INVALID; // ❌ Block completion
            }

            // 🔥 EXISTING VALIDATION (Charge Check)
            string sql = @"SELECT COUNT(*)
           FROM VA143_JobWorkRequisitionLine
           WHERE VA143_JobWorkRequisition_ID=" + GetVA143_JobWorkRequisition_ID() + @"
           AND (C_Charge_ID IS NULL OR C_Charge_ID=0)";

            int invalidChargeCount = Util.GetValueOfInt(DB.ExecuteScalar(sql, null, Get_Trx()));

            log.Info("Invalid Charge Count = " + invalidChargeCount);

            if (invalidChargeCount > 0)
            {
                m_processMsg = "Each requisition line must have a valid Charge selected.";

                log.Severe("Validation Error: Missing Charge in Requisition Lines");

                return DocActionVariables.STATUS_INVALID;
            }

            m_processMsg = ModelValidationEngine.Get().FireDocValidate(this, ModelValidatorVariables.DOCTIMING_AFTER_COMPLETE);
            if (m_processMsg != null)
            {
                log.Warning("Model Validation Failed (After Complete): " + m_processMsg);
                return DocActionVariables.STATUS_INVALID;
            }

            m_justPrepared = true;

            log.Info("==== PrepareIt SUCCESS ====");
            return DocActionVariables.STATUS_INPROGRESS;
        }

        public bool ProcessIt(String processAction)
        {
            m_processMsg = null;

            DocumentEngine engine = new DocumentEngine(this, GetDocStatus());
            return engine.ProcessIt(processAction, GetDocAction());
        }

        public bool ReActivateIt()
        {
            return true;
            //throw new NotImplementedException();
        }

        public bool RejectIt()
        {
            return false;
            //throw new NotImplementedException();
        }

        public bool ReverseAccrualIt()
        {
            return true;
            //throw new NotImplementedException();
        }

        public bool ReverseCorrectIt()
        {
            return true;
            //throw new NotImplementedException();
        }

        public bool UnlockIt()
        {
            return true;
            //throw new NotImplementedException();
        }

        public string GetSummary() { return null; }

        public bool VoidIt()
        {
            log.Info("==== VoidIt START ====");
            log.Info("DocStatus = " + GetDocStatus());

            // 🔥 NEW VALIDATION
            string existingDocs = GetExistingJobOrderDocumentNos();

            if (!string.IsNullOrEmpty(existingDocs))
            {
                m_processMsg = "Cannot Void Requisition. Please void related Job Work Order(s): " + existingDocs;

                log.Warning(m_processMsg);

                return false; // ❌ Block Void
            }

            m_processMsg = ModelValidationEngine.Get().FireDocValidate(this, ModelValidatorVariables.DOCTIMING_BEFORE_COMPLETE);
            if (m_processMsg != null)
            {
                log.Warning("Before Void Validation Failed: " + m_processMsg);
                return false;
            }

            bool ok_to_void = true;

            //if (DOCSTATUS_Drafted.Equals(GetDocStatus()) ||
            //    DOCSTATUS_Invalid.Equals(GetDocStatus()))
            //{
            //    log.Info("Voiding Draft/Invalid Document");

            //    SetProcessed(true);
            //    SetDocStatus(DOCSTATUS_Voided);
            //    SetDocAction(DOCACTION_None);

            //    ok_to_void = true;
            //}
            //else
            //{
            //    log.Warning("Void not allowed for DocStatus = " + GetDocStatus());
            //    return false;
            //}

            m_processMsg = ModelValidationEngine.Get().FireDocValidate(this, ModelValidatorVariables.DOCTIMING_AFTER_COMPLETE);
            if (m_processMsg != null)
            {
                log.Warning("After Void Validation Failed: " + m_processMsg);
                return false;
            }

            SetProcessed(true);
            SetDocStatus(DOCSTATUS_Voided);
            SetDocAction(DOCACTION_None);
            log.Info("==== VoidIt SUCCESS ====");
            return ok_to_void;
        }

        private decimal GetJobOrderCost()
        {
            decimal cost = Env.ZERO;
            decimal trxCost = Env.ZERO;

            // JWI DocType
            int jwiDocType = Util.GetValueOfInt(DB.ExecuteScalar(
                "SELECT C_DocType_ID FROM C_DocType " +
                "WHERE DocBaseType='JW-'",
                null, Get_Trx()));

            // Job Work ISSUE header
            int jobWorkOutID = Util.GetValueOfInt(DB.ExecuteScalar(
                "SELECT VA143_JobWorkInOut_ID FROM VA143_JobWorkInOut " +
                "WHERE VA143_JobWorkOrder_ID=" + Get_ValueAsInt("VA143_JobWorkOrder_ID") +
                " AND C_DocType_ID=" + jwiDocType,
                null, Get_Trx()));

            if (jobWorkOutID <= 0)
                return Env.ZERO;

            // Read ISSUE lines
            string sql = @"SELECT TrxCost, QtyEntered
                   FROM VA143_JobWorkInOutLine
                   WHERE VA143_JobWorkInOut_ID=" + jobWorkOutID;

            IDataReader dr = DB.ExecuteReader(sql, null, Get_Trx());

            try
            {
                while (dr.Read())
                {
                    decimal tc = Util.GetValueOfDecimal(dr["TrxCost"]);
                    decimal qty = Util.GetValueOfDecimal(dr["QtyEntered"]);

                    trxCost = tc * qty;
                    cost += trxCost;
                }
            }
            finally
            {
                dr.Close();
            }

            return cost;
        }

        public void SetProcessed(bool processed)
        {
            base.SetProcessed(processed);
            if (Get_ID() == 0)
                return;

            string set = "SET Processed='" + (processed ? "Y" : "N") +
                         "' WHERE VA143_JobWorkRequisition_ID=" + GetVA143_JobWorkRequisition_ID();

            int noLine = DB.ExecuteQuery("UPDATE VA143_JobWorkRequisitionLine " + set, null, Get_Trx());
            log.Fine("setProcessed - " + processed + " - Lines=" + noLine);
        }

        private string GetExistingJobOrderDocumentNos()
        {
            int requisitionID = GetVA143_JobWorkRequisition_ID();

            log.Info("Checking Job Work Orders before Void. Requisition ID = " + requisitionID);

            string sql = @"
                SELECT DISTINCT jwo.DocumentNo
                FROM VA143_JobWorkOrderLine jol
                INNER JOIN VA143_JobWorkRequisitionLine jrl 
                    ON jol.VA143_JobWorkRequisitionLine_ID = jrl.VA143_JobWorkRequisitionLine_ID
                INNER JOIN VA143_JobWorkOrder jwo 
                    ON jwo.VA143_JobWorkOrder_ID = jol.VA143_JobWorkOrder_ID
                WHERE jrl.VA143_JobWorkRequisition_ID = " + requisitionID;

            DataTable dt = DB.ExecuteDataset(sql, null, Get_Trx()).Tables[0];

            List<string> docs = new List<string>();

            foreach (DataRow dr in dt.Rows)
            {
                string docNo = dr["DocumentNo"].ToString();
                if (!string.IsNullOrEmpty(docNo))
                    docs.Add(docNo);
            }

            string result = string.Join(",", docs);

            log.Info("Existing Job Orders = " + result);

            return result;
        }

    }
}
