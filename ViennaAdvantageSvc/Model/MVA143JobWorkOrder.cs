using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using VAdvantage.Model;
using VAdvantage.Process;
using VAdvantage.DataBase;
using VAdvantage.Logging;
using VAdvantage.Utility;
using System.Data.SqlClient;

namespace VA143.Model
{
    public class MVA143JobWorkOrder : X_VA143_JobWorkOrder, DocAction
    {
        private string m_processMsg = null;
        private bool m_justPrepared = false;
        private MVA143JobWorkOrderLine[] m_lines = null;

        public MVA143JobWorkOrder(Ctx ctx, int VA143_JobWorkOrder_ID, Trx trxName)
            : base(ctx, VA143_JobWorkOrder_ID, trxName)
        {
        }

        public MVA143JobWorkOrder(Ctx ctx, IDataReader dr, Trx trxName)
            : base(ctx, dr, trxName)
        {
        }

        protected override bool BeforeSave(bool newRecord)
        {
            string docDateStr = GetDateOrdered().Value.ToString("yyyy-MM-dd");
            string reqDateStr = GetVA143_RequiredDate().Value.ToString("yyyy-MM-dd");

            if (string.Compare(reqDateStr, docDateStr) < 0)
            {
                log.SaveError("Error", "Job Order Date cannot be greater than Date Required.");
                return false;
            }
            return true;
        }

        public bool ProcessIt(string processAction)
        {
            m_processMsg = null;
            DocumentEngine engine = new DocumentEngine(this, GetDocStatus());
            return engine.ProcessIt(processAction, GetDocAction());
        }

        public bool UnlockIt()
        {
            log.Info(ToString());
            SetProcessed(false);
            return true;
        }

        public bool InvalidateIt()
        {
            log.Info(ToString());
            return true;
        }

        public string PrepareIt()
        {
            log.Info(ToString());
            m_justPrepared = true;
            return DocActionVariables.STATUS_INPROGRESS;
        }

        public bool ApproveIt() { return false; }
        public bool RejectIt() { return false; }

        public string CompleteIt()
        {
            if (!m_justPrepared)
            {
                string status = PrepareIt();
                if (!DocActionVariables.STATUS_INPROGRESS.Equals(status))
                    return status;
            }

            MVA143JobWorkOrderLine[] lines = GetJobWorkOrderLines(false);
            MWarehouse warehouse = MWarehouse.Get(GetCtx(), GetM_Warehouse_ID());
            int locatorID = warehouse.GetDefaultM_Locator_ID();
            int chargeLineCount = 0;
            decimal unitPrice = Env.ZERO;

            foreach (MVA143JobWorkOrderLine line in lines)
            {
                if (!line.IsActive())
                    continue;

                if (line.GetC_Charge_ID() > 0)
                {
                    chargeLineCount++;
                    if (line.GetPrice() != null && line.GetPrice() > 0)
                        unitPrice = line.GetPrice();
                }

                //List<MVA143JWComponentLine> components = line.GetJWComponentLines(line);
                //foreach (MVA143JWComponentLine component in components)
                //{
                //    string err = UpdateComponentCurrentCost(component);
                //    if (!string.IsNullOrEmpty(err))
                //    {
                //        m_processMsg = err;
                //        return DocActionVariables.STATUS_INVALID;
                //    }
                //}


                MStorage storage = MStorage.GetCreate(GetCtx(), locatorID, line.GetM_Product_ID(), line.GetM_AttributeSetInstance_ID(), Get_TrxName());
                if (storage != null)
                {
                    decimal VA143_JobOrderQuantity = Util.GetValueOfDecimal(storage.Get_Value("VA143_JobOrderQuantity"));
                    decimal qty = (VA143_JobOrderQuantity.CompareTo(Env.ZERO) > 0) ? VA143_JobOrderQuantity : Env.ZERO;
                    decimal totalQty = decimal.Add(qty, line.GetVA143_QtyConverted());
                    storage.Set_ValueNoCheck("VA143_JobOrderQuantity", totalQty);
                    if (!storage.Save())
                    {
                        throw new Exception("Cannot update or create storage");
                    }
                }

            }

            if (chargeLineCount == 0 || unitPrice == 0)
            {
                m_processMsg = "Job Work Order cannot be completed without at least one valid Charge Line.";
                return DocActionVariables.STATUS_INVALID;
            }

            SetProcessed(true);
            SetDocAction(DOCACTION_Close);
            SetDocStatus(DOCSTATUS_Completed);
            return DocActionVariables.STATUS_COMPLETED;
        }

        public bool VoidIt()
        {
            log.Info(ToString());

            string docStatus = GetDocStatus();

            // ============================================
            // 🔥 NEW VALIDATION (ADD HERE)
            // ============================================
            string sql = @"
                SELECT DocumentNo 
                FROM VA143_JobWorkInOut
                WHERE VA143_JobWorkOrder_ID = " + GetVA143_JobWorkOrder_ID() + @"
                AND DocStatus NOT IN ('VO','RE')";

            DataTable dt = DB.ExecuteDataset(sql, null, Get_Trx()).Tables[0];

            if (dt.Rows.Count > 0)
            {
                List<string> docs = new List<string>();

                foreach (DataRow dr in dt.Rows)
                {
                    docs.Add(dr["DocumentNo"].ToString());
                }

                string docNos = string.Join(",", docs);

                m_processMsg = "Cannot Void: Job Work In/Out already exists (" + docNos + ")";

                log.Warning(m_processMsg);

                return false; // ❌ STOP VOID HERE
            }

            // ===============================
            // ✅ CASE 1: DRAFT / INPROGRESS
            // ===============================
            if (DOCSTATUS_Drafted.Equals(docStatus) ||
                DOCSTATUS_InProgress.Equals(docStatus) ||
                DOCSTATUS_Invalid.Equals(docStatus))
            {
                log.Info("Voiding without stock reversal");

                SetProcessed(true);
                SetDocAction(DOCACTION_None);
                SetDocStatus(DOCSTATUS_Voided);
                return true;
            }

            // ===============================
            // ✅ CASE 2: COMPLETED (IMPORTANT)
            // ===============================
            if (DOCSTATUS_Completed.Equals(docStatus))
            {
                log.Info("Voiding with stock reversal");

                MVA143JobWorkOrderLine[] lines = GetJobWorkOrderLines(false);
                MWarehouse warehouse = MWarehouse.Get(GetCtx(), GetM_Warehouse_ID());
                int locatorID = warehouse.GetDefaultM_Locator_ID();

                foreach (MVA143JobWorkOrderLine line in lines)
                {
                    if (!line.IsActive())
                        continue;

                    MStorage storage = MStorage.GetCreate(
                        GetCtx(),
                        locatorID,
                        line.GetM_Product_ID(),
                        line.GetM_AttributeSetInstance_ID(),
                        Get_TrxName());

                    if (storage != null)
                    {
                        decimal currentQty = Util.GetValueOfDecimal(storage.Get_Value("VA143_JobOrderQuantity"));
                        decimal reverseQty = line.GetVA143_QtyConverted();

                        decimal newQty = currentQty - reverseQty;

                        // ⚠️ Safety
                        if (newQty < 0)
                            newQty = Env.ZERO;

                        log.Info($"Reversing Product={line.GetM_Product_ID()} Qty={reverseQty}");

                        storage.Set_ValueNoCheck("VA143_JobOrderQuantity", newQty);

                        if (!storage.Save())
                        {
                            throw new Exception("Failed to reverse storage. ");
                        }
                    }
                }

                SetProcessed(true);
                SetDocAction(DOCACTION_None);
                SetDocStatus(DOCSTATUS_Voided);

                return true;
            }

            // ===============================
            // ❌ OTHER STATES NOT ALLOWED
            // ===============================
            m_processMsg = "Document cannot be voided in current status: " + docStatus;
            return false;
        }

        public void SetProcessed(bool processed)
        {
            //SetProcessed(processed);
            base.SetProcessed(processed);
            if (Get_ID() == 0)
                return;

            string set = "SET Processed='" + (processed ? "Y" : "N") +
                         "' WHERE VA143_JobWorkOrder_ID=" + GetVA143_JobWorkOrder_ID();

            string setComponentLine = "SET Processed='" + (processed ? "Y" : "N") +
                         "' WHERE jol.VA143_JobWorkOrder_ID=" + GetVA143_JobWorkOrder_ID();

            int no = DB.ExecuteQuery("UPDATE VA143_JobWorkOrder " + set, null, Get_Trx());

            int noLine = DB.ExecuteQuery("UPDATE VA143_JobWorkOrderLine " + set, null, Get_Trx());
            log.Fine("setProcessed - " + processed + " - Lines=" + noLine);

            //int noComponentLine = DB.ExecuteQuery("UPDATE VA143_JWComponentLine jwc " +
            //    "JOIN VA143_JobWorkOrderLine jol ON jol.VA143_JobWorkOrderLine_ID=jwc.VA143_JobWorkOrderLine_ID " + set, null, Get_Trx());

            int noComponentLine = DB.ExecuteQuery("UPDATE VA143_JWComponentLine  SET Processed = '" + (processed ? "Y" : "N") +
                         "'FROM VA143_JobWorkOrderLine " +
                          "WHERE VA143_JWComponentLine.VA143_JobWorkOrderLine_ID = VA143_JobWorkOrderLine.va143_jobworkorderline_id " +
                          "AND VA143_JobWorkOrderLine.VA143_JobWorkOrder_ID =" + GetVA143_JobWorkOrder_ID(), null, Get_Trx());
        }

        public bool CloseIt()
        {
            log.Info("==== CloseIt START ====");
            log.Info("DocStatus = " + GetDocStatus());

            if (!DOCSTATUS_Completed.Equals(GetDocStatus()))
            {
                log.Warning("Close not allowed for DocStatus = " + GetDocStatus());
                return false;
            }

            MVA143JobWorkOrderLine[] lines = GetJobWorkOrderLines(false);

            MWarehouse warehouse = MWarehouse.Get(GetCtx(), GetM_Warehouse_ID());
            int locatorID = warehouse.GetDefaultM_Locator_ID();

            log.Info("Warehouse=" + GetM_Warehouse_ID() + ", Locator=" + locatorID);

            foreach (MVA143JobWorkOrderLine line in lines)
            {
                if (!line.IsActive())
                    continue;

                decimal qtyConverted = line.GetVA143_QtyConverted();
                decimal receivedQty = line.GetVA143_ReceivedQty();

                log.Info($"Line={line.Get_ID()} Product={line.GetM_Product_ID()} QtyConv={qtyConverted} ReceivedQty={receivedQty}");

                // 🔥 Only process if ReceivedQty exists
                if (receivedQty <= 0)
                {
                    log.Info("Skipping line (no received qty)");
                    continue;
                }

                decimal tempQty = qtyConverted - receivedQty;

                if (tempQty <= 0)
                {
                    log.Info("No pending qty to adjust");
                    continue;
                }

                MStorage storage = MStorage.GetCreate(
                    GetCtx(),
                    locatorID,
                    line.GetM_Product_ID(),
                    line.GetM_AttributeSetInstance_ID(),
                    Get_TrxName());

                if (storage != null)
                {
                    decimal currentQty = Util.GetValueOfDecimal(storage.Get_Value("VA143_JobOrderQuantity"));

                    decimal newQty = currentQty - tempQty;

                    if (newQty < 0)
                        newQty = Env.ZERO;

                    log.Info($"Adjusting Storage: Product={line.GetM_Product_ID()} Current={currentQty} Deduct={tempQty} New={newQty}");

                    storage.Set_ValueNoCheck("VA143_JobOrderQuantity", newQty);

                    if (!storage.Save())
                    {
                        log.Severe("Failed to update storage for product=" + line.GetM_Product_ID());
                        throw new Exception("Failed to update storage during Close.");
                    }
                }
            }

            SetProcessed(true);
            SetDocAction(DOCACTION_None);

            log.Info("==== CloseIt SUCCESS ====");

            return true;
        }

        public bool ReverseCorrectIt() { return true; }
        public bool ReverseAccrualIt() { return true; }
        public bool ReActivateIt() { return false; }

        public string GetSummary() { return null; }
        public string GetDocumentInfo() { return null; }

        public FileInfo CreatePDF()
        {
            return null;
        }

        public string GetProcessMsg() { return m_processMsg; }
        public int GetDoc_User_ID() { return GetCreatedBy(); }
        public int GetC_Currency_ID() { return 0; }
        public decimal GetApprovalAmt() { return 0; }


        public MVA143JobWorkOrderLine[] GetJobWorkOrderLines(bool requery)
        {
            if (m_lines != null && !requery)
                return m_lines;

            List<MVA143JobWorkOrderLine> list = new List<MVA143JobWorkOrderLine>();

            string sql = @"SELECT * 
                   FROM VA143_JobWorkOrderLine 
                   WHERE VA143_JobWorkOrder_ID = @VA143_JobWorkOrder_ID";

            IDataReader dr = null;
            try
            {
                SqlParameter[] param = new SqlParameter[]
                {
            new SqlParameter("@VA143_JobWorkOrder_ID", GetVA143_JobWorkOrder_ID())
                };

                dr = DB.ExecuteReader(sql, param, Get_Trx());
                while (dr.Read())
                {
                    int lineID = Util.GetValueOfInt(dr["VA143_JobWorkOrderLine_ID"]);
                    list.Add(new MVA143JobWorkOrderLine(GetCtx(), lineID, Get_Trx()));
                }
            }
            finally
            {
                if (dr != null)
                    dr.Close();
            }

            m_lines = list.ToArray();
            return m_lines;
        }


        //public MVA143JobWorkOrderLine[] GetJobWorkOrderLines(bool requery)
        //{
        //    if (m_lines != null && !requery)
        //        return m_lines;

        //    List<MVA143JobWorkOrderLine> list = new Query(GetCtx(),
        //        "VA143_JobWorkOrderLine", "VA143_JobWorkOrder_ID=?", Get_Trx())
        //        .SetParameters(GetVA143_JobWorkOrder_ID())
        //        .List<MVA143JobWorkOrderLine>();

        //    m_lines = list.ToArray();
        //    return m_lines;
        //}

        //private string UpdateComponentCurrentCost(MVA143JWComponentLine line)
        //{
        //    MAcctSchema[] acctschemas = MAcctSchema.GetClientAcctSchema(GetCtx(), GetAD_Client_ID());

        //    foreach (MAcctSchema ass in acctschemas)
        //    {
        //        if (ass.IsSkipOrg(GetAD_Org_ID()) || ass.IsSkipOrg(line.GetAD_Org_ID()))
        //            continue;

        //        MProduct product = new MProduct(GetCtx(), line.GetM_Product_ID(), Get_Trx());
        //        string costingMethod = product.GetCostingMethod(ass);

        //        decimal unitCost = Env.ZERO;
        //        decimal costs = Env.ZERO;

        //        if (line.GetQtyConverted() > 0)
        //        {
        //            ProductCost pc = new ProductCost(GetCtx(), line.GetM_Product_ID(), 0, Get_Trx());
        //            pc.SetQty(line.GetQtyConverted());
        //            costs = pc.GetProductCosts(ass, line.GetAD_Org_ID(), costingMethod, 0, true);

        //            unitCost = costs / line.GetQtyConverted();
        //        }

        //        if (costs > 0)
        //        {
        //            string sql = "UPDATE VA143_JWComponentLine SET CurrentCostPrice=" + Math.Abs(unitCost)
        //                       + " WHERE VA143_JWComponentLine_ID=" + line.GetVA143_JWComponentLine_ID();

        //            DB.ExecuteQuery(sql, null, Get_Trx());
        //        }
        //    }
        //    return "";
        //}

        public Env.QueryParams GetLineOrgsQueryInfo()
        {
            throw new NotImplementedException();
        }

        public DateTime? GetDocumentDate()
        {
            throw new NotImplementedException();
        }

        public string GetDocBaseType()
        {
            throw new NotImplementedException();
        }

    }
}
