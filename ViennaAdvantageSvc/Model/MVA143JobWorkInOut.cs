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
using ViennaAdvantage.Model;
using ModelLibrary.Classes;
using VAdvantage.Logging;
using VAdvantage.Common;

namespace VA143.Model
{
    class MVA143JobWorkInOut : X_VA143_JobWorkInOut, DocAction
    {

        private string m_processMsg = null;
        private bool m_justPrepared = false;
        private System.Text.StringBuilder sql = new System.Text.StringBuilder();

        
        private bool isReceipt;
        decimal jobWorkInCost = Env.ZERO;
        decimal jobWorkOutCost = Env.ZERO;
        decimal standardCost = Env.ZERO;
        bool isStandardCost = false;
        ValueNamePair pp = null;
        bool IsReversal = false;
        private Decimal? trxQty = 0;

        //public MVA143JWInOutLineMA ma = null;

        /***
      * 	Standard Constructor
      *	@param ctx context
      *	@param X_VA143_JobWorkInOut_ID User
      *	@param trxName trx
      */
        public MVA143JobWorkInOut(Ctx ctx, int VA143_JobWorkInOut_ID, Trx trxName)
            : base(ctx, VA143_JobWorkInOut_ID, trxName)
        {

        }

        /**
         * 	Load Constructor
         *	@param ctx context
         *	@param dr result set
         *	@param trxName trx
         */
        public MVA143JobWorkInOut(Ctx ctx, DataRow dr, Trx trxName)
            : base(ctx, dr, trxName)
        {

        }

        protected override bool BeforeSave(bool newRecord)
        {
            if (newRecord)
            {
                MWarehouse wh = MWarehouse.Get(GetCtx(), GetM_Warehouse_ID());
                if (wh.GetAD_Org_ID() != GetAD_Org_ID())
                {
                    log.SaveError("WarehouseOrgConflict", "");
                    return false;
                }
            }
            else if (Is_ValueChanged("M_Warehouse_ID"))
            {
                if (Util.GetValueOfInt(DB.ExecuteScalar("SELECT COUNT(VA143_JobWorkInOutLine_ID) FROM VA143_JobWorkInOutLine WHERE VA143_JobWorkInOut_ID = " + GetVA143_JobWorkInOut_ID(), null, Get_Trx())) > 0)
                {
                    log.SaveError("VIS_WarehouseCantChange", "");
                    return false;
                }
            }
 
            SetDateAcct(GetMovementDate());


            if (newRecord || Is_ValueChanged("C_BPartner_ID"))
            {
              
                string bpActive = Util.GetValueOfString(DB.ExecuteScalar("SELECT IsActive FROM C_BPartner WHERE C_BPartner_ID = " + GetC_BPartner_ID(), null, Get_Trx()));
                if (bpActive.Equals("N"))
                {
                    log.SaveError("NotActive", Msg.GetMsg(GetCtx(), "C_BPartner_ID"));
                    return false;
                }
            }

            // Costing column updation
            if (newRecord)
            {
                if (Get_ColumnIndex("IsReversedCostCalculated") >= 0)
                {
                    SetIsReversedCostCalculated(false);
                }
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

            isReceipt = getIsReceipt();
            String movementType = "J-";
            if (isReceipt)
            {
                movementType = "J+";
            }

            MVA143JobWorkInOutLine[] lines = GetJobWorkInOutLines(GetVA143_JobWorkInOut_ID());

            foreach (MVA143JobWorkInOutLine line in lines)
            {

                decimal qty = line.GetMovementQty();
                if (!isReceipt)
                    qty = decimal.Negate(qty);

                int locatorID = line.GetM_Locator_ID();
                int productID = line.GetM_Product_ID();

                MProduct product = MProduct.Get(GetCtx(), productID);

                string sqlMendatoryType = "SELECT MandatoryType FROM M_AttributeSet aset " +
                          "LEFT JOIN M_Product pr ON(pr.M_AttributeSet_ID = aset.M_AttributeSet_ID) " +
                          "WHERE M_Product_ID=" + productID;

                string mendatoryType = Util.GetValueOfString(DB.ExecuteScalar(sqlMendatoryType, null, null));

                if(line.GetM_AttributeSetInstance_ID() == 0)
                {
                    if ("Y".Equals(mendatoryType))
                    {
                        m_processMsg = "Attribute is mendatory for product - " + product.GetName();
                        return DocActionVariables.STATUS_INVALID;
                    }
                    else if ("S".Equals(mendatoryType) && !isReceipt)
                    {
                        m_processMsg = "Attribute is mendatory for product - " + product.GetName();
                        return DocActionVariables.STATUS_INVALID;
                    }
                }
               

                    if (product != null
                    && product.IsStocked())
                {
                    if (!IsReversal)
                    {
                        CheckMaterialPolicyForJobWork(line);

                        if (line.GetM_AttributeSetInstance_ID() == 0 || line.GetM_AttributeSetInstance_ID() != 0)
                        {
                            MVA143JWInOutLineMA[] mas = MVA143JWInOutLineMA.Get(GetCtx(),
                                line.GetVA143_JobWorkInOutLine_ID(), Get_TrxName());
                            for (int j = 0; j < mas.Length; j++)
                            {

                                MVA143JWInOutLineMA ma = mas[j];
                                Decimal QtyMA = ma.GetMovementQty();
                                if (!isReceipt) //	Job Work Out
                                {
                                    QtyMA = Decimal.Negate(QtyMA);
                                }

                                if (!MStorage.Add(GetCtx(), GetM_Warehouse_ID(),
                                    line.GetM_Locator_ID(),
                                    line.GetM_Product_ID(),
                                    ma.GetM_AttributeSetInstance_ID(), 0,
                                    QtyMA, Env.ZERO, Env.ZERO, Get_TrxName()))
                                {
                                    ValueNamePair pp = VLogger.RetrieveError();
                                    if (pp != null && !String.IsNullOrEmpty(pp.GetName()))
                                        m_processMsg = "Cannot correct Inventory (MA). " + pp.GetName();
                                    else
                                        m_processMsg = "Cannot correct Inventory (MA)";
                                    return DocActionVariables.STATUS_INVALID;
                                }

                                #region Update Transaction / Future Date entry

                                sql.Clear();
                                sql.Append(@"SELECT DISTINCT First_VALUE(t.CurrentQty) OVER (PARTITION BY t.M_Product_ID, t.M_AttributeSetInstance_ID ORDER BY t.MovementDate DESC, t.M_Transaction_ID DESC) AS CurrentQty FROM m_transaction t 
                            INNER JOIN M_Locator l ON t.M_Locator_ID = l.M_Locator_ID WHERE t.MovementDate <= " + GlobalVariable.TO_DATE(GetMovementDate(), true) +
                                " AND t.MovementType NOT IN ('VI', 'IR') AND t.AD_Client_ID = " + GetAD_Client_ID() + " AND t.M_Locator_ID = " + line.GetM_Locator_ID() +
                                " AND t.M_Product_ID = " + line.GetM_Product_ID() + " AND NVL(t.M_AttributeSetInstance_ID,0) = " + ma.GetM_AttributeSetInstance_ID());
                                trxQty = Util.GetValueOfDecimal(DB.ExecuteScalar(sql.ToString(), null, Get_Trx()));



                                //	Create Transaction
                                MTransaction mtrx = new MTransaction(GetCtx(), line.GetAD_Org_ID(),
                                    movementType, line.GetM_Locator_ID(),
                                    line.GetM_Product_ID(), ma.GetM_AttributeSetInstance_ID(),
                                    QtyMA, GetMovementDate(), Get_TrxName());
                                mtrx.Set_ValueNoCheck("VA143_JobWorkInOutLine_ID", line.Get_ID());
                                mtrx.SetCurrentQty(trxQty + QtyMA);
                            
                                mtrx.SetMMPolicyDate(ma.GetMMPolicyDate());
                              
                                if (!mtrx.Save())
                                {
                                    ValueNamePair pp = VLogger.RetrieveError();
                                    if (pp != null && !String.IsNullOrEmpty(pp.GetName()))
                                        m_processMsg = pp.GetName();
                                    else
                                        m_processMsg = "Could not create Material Transaction (MA)";
                                    return DocActionVariables.STATUS_INVALID;
                                }
                                else
                                {
                                    ma.Set_Value("M_Transaction_ID", mtrx.GetM_Transaction_ID());
                                    ma.Save();
                                }

                              
                                UpdateTransaction(line, mtrx, qty + trxQty.Value);

                                MClient client = MClient.Get(GetCtx(), GetAD_Client_ID());

                                if (!CostingCalculation(client, this, line, ma.GetM_AttributeSetInstance_ID(), 
                                    ma.GetMovementQty(), mtrx.GetM_Transaction_ID(), false, false, Get_Trx()))
                                {
                                    return DocActionVariables.STATUS_INVALID;
                                }


                                #endregion

                            }
                        }

                        if (isReceipt)
                        {
                            string sqlReceivedQty = "UPDATE VA143_JobWorkOrderLine SET VA143_ReceivedQty = @VA143_ReceivedQty WHERE " +
                                "VA143_JobWorkOrderLine_ID=" + line.GetVA143_JobWorkOrderLine_ID();
                           
                            SqlParameter[] param = new SqlParameter[]
                            {
                                new SqlParameter("@VA143_ReceivedQty", line.GetMovementQty())
                            };

                            int noReceivedQty = DB.ExecuteQuery(sqlReceivedQty, param, Get_Trx());

                            log.Info("Job Work Order Line Received Qty Updated " + noReceivedQty);
                        }
                    }
                }

            }

            m_processMsg = ModelValidationEngine.Get().FireDocValidate(this, ModelValidatorVariables.DOCTIMING_AFTER_COMPLETE);
            if (m_processMsg != null)
            {
                return DocActionVariables.STATUS_INVALID;
            }
            if(!isReceipt)
            {
                int no = DB.ExecuteQuery("UPDATE VA143_JobWorkOrder SET VA143_IsIssuedComponent='Y' WHERE VA143_JobWorkOrder_ID=" + GetVA143_JobWorkOrder_ID(), null, Get_Trx());
            }
           
            
            SetRecordProcessed(true);
            SetDocAction(DOCACTION_Close);
            return DocActionVariables.STATUS_COMPLETED;
        }

        public bool getIsReceipt()
        {
            bool reciept = false;
            String docBaseType = Util.GetValueOfString(DB.ExecuteScalar("SELECT DocBaseType FROM C_DocType " +
                "WHERE C_DocType_ID=" + GetC_DocType_ID()));
            reciept = "JW+".Equals(docBaseType);
            return reciept;
        }

        public void UpdateTransaction(MVA143JobWorkInOutLine sLine, MTransaction mtrx, decimal Qty)
        {
                MProduct pro = new MProduct(Env.GetCtx(), sLine.GetM_Product_ID(), Get_TrxName());
                MTransaction trx = null;
                int attribSet_ID = pro.GetM_AttributeSet_ID();
                string sql = "";
                DataSet ds = new DataSet();
                try
                {
                    if (attribSet_ID > 0)
                    {
                        sql = @"SELECT M_AttributeSetInstance_ID ,  M_Locator_ID ,  M_Product_ID ,  movementqty ,  currentqty ,  movementdate ,  TO_CHAR(Created, 'DD-MON-YY HH24:MI:SS') , m_transaction_id ,  MovementType , M_InventoryLine_ID
                              FROM m_transaction WHERE movementdate >= " + GlobalVariable.TO_DATE(mtrx.GetMovementDate().Value.AddDays(1), true)
                                  + " AND MovementType NOT IN ('VI', 'IR') AND M_Product_ID = " + sLine.GetM_Product_ID() + " AND M_Locator_ID = " + sLine.GetM_Locator_ID() + " AND M_AttributeSetInstance_ID = " + sLine.GetM_AttributeSetInstance_ID()
                                  + " ORDER BY movementdate ASC , m_transaction_id ASC, created ASC";
                    }
                    else
                    {
                        sql = @"SELECT M_AttributeSetInstance_ID ,  M_Locator_ID ,  M_Product_ID ,  movementqty ,  currentqty ,  movementdate ,  TO_CHAR(Created, 'DD-MON-YY HH24:MI:SS') , m_transaction_id ,  MovementType , M_InventoryLine_ID
                              FROM m_transaction WHERE movementdate >= " + GlobalVariable.TO_DATE(mtrx.GetMovementDate().Value.AddDays(1), true)
                                  + " AND MovementType NOT IN ('VI', 'IR') AND M_Product_ID = " + sLine.GetM_Product_ID() + " AND M_Locator_ID = " + sLine.GetM_Locator_ID() + " AND M_AttributeSetInstance_ID = 0 "
                                  + " ORDER BY movementdate ASC , m_transaction_id ASC , created ASC";
                    }
                    ds = DB.ExecuteDataset(sql, null, Get_TrxName());
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            int i = 0;
                            for (i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                trx = new MTransaction(GetCtx(), Util.GetValueOfInt(ds.Tables[0].Rows[i]["m_transaction_id"]), Get_TrxName());
                                trx.SetCurrentQty(Qty + trx.GetMovementQty());
                                if (!trx.Save())
                                {
                                    log.Info("Current Quantity Not Updated at Transaction Tab for this ID" + Util.GetValueOfInt(ds.Tables[0].Rows[i]["m_transaction_id"]));
                                }
                                else
                                {
                                    Qty = trx.GetCurrentQty();
                                }
                                if (i == ds.Tables[0].Rows.Count - 1)
                                {
                                    MStorage storage = MStorage.Get(GetCtx(), Util.GetValueOfInt(ds.Tables[0].Rows[i]["M_Locator_ID"]),
                                                                      Util.GetValueOfInt(ds.Tables[0].Rows[i]["M_Product_ID"]), Util.GetValueOfInt(ds.Tables[0].Rows[i]["M_AttributeSetInstance_ID"]), Get_TrxName());
                                    if (storage == null)
                                    {
                                        storage = MStorage.GetCreate(GetCtx(), Util.GetValueOfInt(ds.Tables[0].Rows[i]["M_Locator_ID"]),
                                                                 Util.GetValueOfInt(ds.Tables[0].Rows[i]["M_Product_ID"]), Util.GetValueOfInt(ds.Tables[0].Rows[i]["M_AttributeSetInstance_ID"]), Get_TrxName());
                                    }
                                    if (storage.GetQtyOnHand() != Qty)
                                    {
                                        storage.SetQtyOnHand(Qty);
                                        storage.Save();
                                    }
                                }
                            }
                        }
                    }
                    ds.Dispose();
                }
                catch
                {
                    if (ds != null)
                    {
                        ds.Dispose();
                    }
                    log.Info("Current Quantity Not Updated at Transaction Tab");
                }
        }

        private void CheckMaterialPolicyForJobWork(MVA143JobWorkInOutLine line)
        {
            int no = MVA143JWInOutLineMA.DeleteJobWorkInOutLineMA(line.GetVA143_JobWorkInOutLine_ID(), Get_Trx());
            if (no > 0)
            {
                log.Config("Delete old #" + no);
            }

            //// check is any record available of physical Inventory after date Movement -
            //// if available - then not to create Attribute Record - neither to take impacts on Container Storage
            //if (isContainrApplicable && Util.GetValueOfInt(DB.ExecuteScalar(@"SELECT COUNT(M_Product_ID) FROM M_ContainerStorage WHERE IsPhysicalInventory = 'Y'
            //     AND MMPolicyDate > " + GlobalVariable.TO_DATE(GetMovementDate(), true) +
            //          @" AND M_Product_ID = " + line.GetM_Product_ID() +
            //          @" AND NVL(M_AttributeSetInstance_ID , 0) = " + line.GetM_AttributeSetInstance_ID() +
            //          @" AND M_Locator_ID = " + line.GetM_Locator_ID() +
            //          @" AND NVL(M_ProductContainer_ID , 0) = " + line.GetM_ProductContainer_ID(), null, Get_Trx())) > 0)
            //{
            //    return;
            //}

            //	Incoming Trx
        
            MClient client = MClient.Get(GetCtx());

            bool needSave = false;
            MProduct product = MProduct.Get(GetCtx(), line.GetM_Product_ID());

            ////	Need to have Location
            //if (product != null
            //    && line.GetM_Locator_ID() == 0)
            //{
            //    //line.SetM_Warehouse_ID(GetM_Warehouse_ID());
            //    line.SetM_Locator_ID(inTrx ? Env.ZERO : line.GetMovementQty()); //	default Locator
            //    needSave = true;
            //}

            if (product != null)
            {
                if (isReceipt && line.GetMovementQty() > 0)
                {
                    #region Job Work In
                    Decimal qtyToReceive = line.GetMovementQty();
                    ////auto balance negative on hand when container functionality applicable
                    //if (isContainrApplicable)
                    //{
                    //    qtyToReceive = autoBalanceNegative(line, product, line.GetMovementQty());
                    //}

                    //Allocate remaining qty.
                    if (qtyToReceive.CompareTo(Env.ZERO) > 0)
                    {
                        MVA143JWInOutLineMA ma = MVA143JWInOutLineMA.GetOrCreate(line, line.GetM_AttributeSetInstance_ID(), qtyToReceive, GetMovementDate());
                        if (!ma.Save(line.Get_Trx()))
                        {
                            // Handle exception
                            ValueNamePair pp = VLogger.RetrieveError();
                            if (!String.IsNullOrEmpty(pp.GetName()))
                                throw new ArgumentException("Attribute Tab not saved. " + pp.GetName());
                            else
                                throw new ArgumentException("Attribute Tab not saved");
                        }
                    }
                    #endregion
                }
                
                // Create - consume the Product using policy FIFO/LIFO
                else if (!isReceipt || (isReceipt && line.GetMovementQty() < 0))
                {
                    #region Job Work Out
                    dynamic[] storages = null;

                    // Is Used to get Material Policy
                    MProductCategory pc = MProductCategory.Get(GetCtx(), product.GetM_Product_Category_ID());
                    String MMPolicy = pc.GetMMPolicy();

                    // Is used for handling Gurantee Date - In Case of ASI
                    //DateTime? minGuaranteeDate = GetMovementDate();

                    // Get Data from Container Storage based on Policy
                   
                    storages = MStorage.GetWarehouse(GetCtx(), GetM_Warehouse_ID(), line.GetM_Product_ID(),
                        line.GetM_AttributeSetInstance_ID(), product.GetM_AttributeSet_ID(),
                            line.GetM_AttributeSetInstance_ID() == 0, (DateTime?)GetMovementDate(),
                            MClient.MMPOLICY_FiFo.Equals(MMPolicy), Get_TrxName());


                    // qty which is need to handle
                    // In Case of Vendor Receipt - need to negate movement qty
                    Decimal qtyToDeliver = isReceipt ? Decimal.Negate(line.GetMovementQty()) : line.GetMovementQty();

                    //LIFOManage:
                    // Create Attribute Tab entry 
                    for (int ii = 0; ii < storages.Length; ii++)
                    {
                        dynamic storage = storages[ii];

                        // when storage qty is less than equal to ZERO then continue to other record 
                        if (storage.GetQtyOnHand() <= 0)
                            continue;

                        if (storage.GetQtyOnHand().CompareTo(qtyToDeliver) >= 0)
                        {
                            MVA143JWInOutLineMA ma = MVA143JWInOutLineMA.GetOrCreate(line,
                                    storage.GetM_AttributeSetInstance_ID(),
                                    isReceipt ? Decimal.Negate(qtyToDeliver) : qtyToDeliver,
                                    GetMovementDate());
                            if (!ma.Save(line.Get_Trx()))
                            {
                                // Handle exception
                                ValueNamePair pp = VLogger.RetrieveError();
                                if (!String.IsNullOrEmpty(pp.GetName()))
                                    throw new ArgumentException("Attribute Tab not saved. " + pp.GetName());
                                else
                                    throw new ArgumentException("Attribute Tab not saved");
                            }
                            qtyToDeliver = Env.ZERO;
                        }
                        else
                        {
                            log.Config("Split - " + line);
                            MVA143JWInOutLineMA ma = MVA143JWInOutLineMA.GetOrCreate(line,
                                    storage.GetM_AttributeSetInstance_ID(),
                                    isReceipt ?
                                    Decimal.Negate(storage.GetQtyOnHand()) :
                                    storage.GetQtyOnHand(),
                                    GetMovementDate());
                            
                            if (!ma.Save(line.Get_Trx()))
                            {
                                // Handle exception
                                ValueNamePair pp = VLogger.RetrieveError();
                                if (!String.IsNullOrEmpty(pp.GetName()))
                                    throw new ArgumentException("Attribute Tab not saved. " + pp.GetName());
                                else
                                    throw new ArgumentException("Attribute Tab not saved");
                            }
                            qtyToDeliver = Decimal.Subtract(qtyToDeliver, storage.GetQtyOnHand());
                            log.Fine("#" + ": " + ma + ", QtyToDeliver=" + qtyToDeliver);
                        }

                        if (qtyToDeliver == 0)
                            break;

                        //if (isContainrApplicable && ii == storages.Length - 1 && !MClient.MMPOLICY_FiFo.Equals(MMPolicy))
                        //{
                        //    storages = MProductContainer.GetContainerStorage(GetCtx(), 0, line.GetM_Locator_ID(), line.GetM_ProductContainer_ID(),
                        //                 line.GetM_Product_ID(), line.GetM_AttributeSetInstance_ID(), product.GetM_AttributeSet_ID(),
                        //                 line.GetM_AttributeSetInstance_ID() == 0, (DateTime?)GetMovementDate(),
                        //                 MClient.MMPOLICY_FiFo.Equals(MMPolicy), true, Get_TrxName());
                        //    ii = -1;
                        //}
                    }

               
                    // In Case of Over Delivery, then did entry on Attribute Tab with remaning qty
                    if (qtyToDeliver != 0)
                    {
                        //Over Delivery
                        MVA143JWInOutLineMA ma = MVA143JWInOutLineMA.GetOrCreate(line, line.GetM_AttributeSetInstance_ID(),
                            isReceipt ? Decimal.Negate(qtyToDeliver) : qtyToDeliver, GetMovementDate());
                        if (!ma.Save(line.Get_Trx()))
                        {
                            // Handle exception
                            ValueNamePair pp = VLogger.RetrieveError();
                            if (!String.IsNullOrEmpty(pp.GetName()))
                                throw new ArgumentException("Attribute Tab not saved. " + pp.GetName());
                            else
                                throw new ArgumentException("Attribute Tab not saved");
                        }
                        log.Fine("##: " + ma);
                    }
                    #endregion
                }
            }

            if (needSave && !line.Save())
            {
                log.Severe("NOT saved " + line);
            }
        }

        private MVA143JobWorkInOutLine[] GetJobWorkInOutLines(int VA143_JobWorkInOut_ID)
        {
            MVA143JobWorkInOutLine[] m_lines = null;
            List<MVA143JobWorkInOutLine> list = new List<MVA143JobWorkInOutLine>();

            string sql = @"SELECT *
               FROM VA143_JobWorkInOutLine
               WHERE VA143_JobWorkInOut_ID=" + VA143_JobWorkInOut_ID;

            IDataReader dr = null;
            try
            {
                dr = DB.ExecuteReader(sql, null, Get_Trx());
                while (dr.Read())
                {
                    int lineID = Util.GetValueOfInt(dr["VA143_JobWorkInOutLine_ID"]);
                    list.Add(new MVA143JobWorkInOutLine(GetCtx(), lineID, Get_Trx()));
                }
            }
            finally
            {
                    dr.Close();
            }

            m_lines = list.ToArray();
            return m_lines;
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
        //public int GetC_Currency_ID() { return 0; }
        public decimal GetApprovalAmt() { return 0; }

        public bool InvalidateIt()
        {
            return true;
            //throw new NotImplementedException();
        }

        public string PrepareIt()
        {
            log.Info(ToString());

            int countLines = DB.GetSQLValue(null, "SELECT Count(*) FROM VA143_JobWorkInOutLine WHERE VA143_JobWorkInOut_ID=" + GetVA143_JobWorkInOut_ID());
            if (countLines == 0)
            {
                return "Can not complete document without Lines..";
            }
            m_processMsg = ModelValidationEngine.Get().FireDocValidate(this, ModelValidatorVariables.DOCTIMING_BEFORE_COMPLETE);
            if (m_processMsg != null)
                return DocActionVariables.STATUS_INVALID;

            m_processMsg = ModelValidationEngine.Get().FireDocValidate(this, ModelValidatorVariables.DOCTIMING_AFTER_COMPLETE);
            if (m_processMsg != null)
                return DocActionVariables.STATUS_INVALID;

            m_justPrepared = true;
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
            log.Info(ToString());
            string reversedDocno = null;
            string ss = ToString();
           
            DateTime? DateForPeriodCheck = GetDateAcct();
            MDocType dt = MDocType.Get(GetCtx(), GetC_DocType_ID());
            if (!MPeriod.IsOpen(GetCtx(), DateForPeriodCheck, dt.GetDocBaseType(), GetAD_Org_ID()))
            {
                m_processMsg = "@PeriodClosed@";
                return false;
            }


            //	Deep Copy
            MVA143JobWorkInOut reversal = CopyFrom(this, GetMovementDate(),
                GetC_DocType_ID(), false, Get_TrxName(), false);
     
            if (reversal.Get_ColumnIndex("ReversalDoc_ID") > 0)
            {
                reversal.SetReversalDoc_ID(GetVA143_JobWorkInOut_ID());
            }


            //Set DateAccount as orignal document
            reversal.SetMovementDate(GetMovementDate());
  
            if (!reversal.Save(Get_TrxName()))
            {
                pp = VLogger.RetrieveError();
                if (!String.IsNullOrEmpty(pp.GetName()))
                    m_processMsg = "Could not create Job Work In Out Reversal , " + pp.GetName();
                else
                    m_processMsg = "Could not create Job Work In Out Reversal";
                return false;
            }
            if (reversal == null)
            {
                m_processMsg = "Could not create Job Work In Out Reversal";
                return false;
            }

            reversedDocno = reversal.GetDocumentNo();

            //	Reverse Line Qty
            MVA143JobWorkInOutLine[] sLines = GetJobWorkInOutLines(GetVA143_JobWorkInOut_ID());
            MVA143JobWorkInOutLine[] rLines = reversal.GetJobWorkInOutLines(reversal.GetVA143_JobWorkInOut_ID());
            for (int i = 0; i < rLines.Length; i++)
            {
                MVA143JobWorkInOutLine rLine = rLines[i];

                MVA143JWInOutLineMA[] mas = MVA143JWInOutLineMA.Get(GetCtx(), rLine.GetReversalDoc_ID(), Get_TrxName());
                for (int j = 0; j < mas.Length; j++)
                {
                    MVA143JWInOutLineMA ma = new MVA143JWInOutLineMA(rLine, mas[j].GetM_AttributeSetInstance_ID(), Decimal.Negate(mas[j].GetMovementQty()), mas[j].GetMMPolicyDate());
                    if (!ma.Save(rLine.Get_Trx()))
                    {
                        pp = VLogger.RetrieveError();
                        if (!String.IsNullOrEmpty(pp.GetName()))
                            m_processMsg = "Could not create Reversal Attribute , " + pp.GetName();
                        else
                            m_processMsg = "Could not create Reversal Attribute";
                        return false;
                    }
                }
            
            }
            reversal.SetVA143_JobWorkOrder_ID(GetVA143_JobWorkOrder_ID());
            reversal.AddDescription("{->" + GetDocumentNo() + ")");
            reversal.Save(Get_TrxName());
          
            if (!reversal.ProcessIt(DocActionVariables.ACTION_COMPLETE)
                || !reversal.GetDocStatus().Equals(DocActionVariables.STATUS_COMPLETED))
            {
                m_processMsg = "Reversal ERROR: " + reversal.GetProcessMsg();
                return false;
            }
            //}
            reversal.CloseIt();
            reversal.SetProcessing(false);

            reversal.SetDocStatus(DOCSTATUS_Reversed);
            reversal.SetDocAction(DOCACTION_None);

            reversal.Save(Get_TrxName());
            
            //End here
            AddDescription("(" + reversal.GetDocumentNo() + "<-)");

            m_processMsg = Msg.GetMsg(GetCtx(), "VIS_DocumentReversed") + reversal.GetDocumentNo();
            SetProcessed(true);

            SetDocStatus(DOCSTATUS_Reversed);	
            SetDocAction(DOCACTION_None);

            IsReversal = true;

            return true;
        }

        public void AddDescription(string description)
        {
            String desc = GetDescription();
            if (desc == null)
                SetDescription(description);
            else
                SetDescription(desc + " | " + description);
        }

        public static MVA143JobWorkInOut CopyFrom(MVA143JobWorkInOut from, DateTime? dateDoc,
            int C_DocType_ID,
            bool counter, Trx trxName, bool setJobWorkOrder)
        {
            MVA143JobWorkInOut to = new MVA143JobWorkInOut(from.GetCtx(), 0, null);
            to.Set_TrxName(trxName);
            CopyValues(from, to, from.GetAD_Client_ID(), from.GetAD_Org_ID());
            to.Set_ValueNoCheck("VA143_JobWorkInOut_ID", I_ZERO);
            to.Set_ValueNoCheck("DocumentNo", null);
            //
            to.SetDocStatus(DOCSTATUS_Drafted);		//	Draft
            to.SetDocAction(DOCACTION_Complete);
            //
            to.SetC_DocType_ID(C_DocType_ID);

            to.SetDateAcct(dateDoc);
            to.SetMovementDate(dateDoc);

            to.SetC_Invoice_ID(0);
            //
            to.SetPosted(false);
            to.SetProcessed(false);
           
            if (counter)
            {
               
                if (from.GetC_Invoice_ID() != 0)
                {
                    MInvoice peer = new MInvoice(from.GetCtx(), from.GetC_Invoice_ID(), from.Get_TrxName());
                    if (peer.GetRef_Invoice_ID() != 0)
                        to.SetC_Invoice_ID(peer.GetRef_Invoice_ID());
                }
            }
           

            if (!counter)
            {
                
                to.SetDescription("RC");
            }
            //
            if (!to.Save(trxName))
            {
                ValueNamePair pp = VLogger.RetrieveError();
                if (!String.IsNullOrEmpty(pp.GetName()))
                    to.m_processMsg = "Could not create Shipment, " + pp.GetName();
                else
                    to.m_processMsg = "Could not create Shipment";

                throw new Exception(to.m_processMsg);
            }
            //if (counter)
            //{
            //    from.SetRef_InOut_ID(to.GetM_InOut_ID());
            //}

          
            if (!counter && to.CopyLinesFrom(from, counter) == 0)
            {
                ValueNamePair pp = VLogger.RetrieveError();
                if (!String.IsNullOrEmpty(pp.GetName()))
                    to.m_processMsg = "Could not create Job Work In Out Lines, " + pp.GetName();
                else
                    to.m_processMsg = "Could not create Job Work In Out Lines";

                throw new Exception(to.m_processMsg);
            }

            return to;
        }

        public int CopyLinesFrom(MVA143JobWorkInOut other, bool counter)
        {
            if (IsProcessed() || IsPosted() || other == null)
                return 0;
            MVA143JobWorkInOutLine[] fromLines = other.GetJobWorkInOutLines(GetVA143_JobWorkInOut_ID());
            int count = 0;
            for (int i = 0; i < fromLines.Length; i++)
            {
                MVA143JobWorkInOutLine line = new MVA143JobWorkInOutLine(this);
                MVA143JobWorkInOutLine fromLine = fromLines[i];
                line.Set_TrxName(Get_TrxName());
                if (counter)	//	header
                    PO.CopyValues(fromLine, line, GetAD_Client_ID(), GetAD_Org_ID());
                else
                    PO.CopyValues(fromLine, line, fromLine.GetAD_Client_ID(), fromLine.GetAD_Org_ID());
                line.SetVA143_JobWorkInOut_ID(GetVA143_JobWorkInOut_ID());
                line.Set_ValueNoCheck("VA143_JobWorkInOutLine_ID", I_ZERO);	//	new
           
                //	Set Locator based on header Warehouse
                if (GetM_Warehouse_ID() != other.GetM_Warehouse_ID())
                {
                    line.SetM_Locator_ID(0);
                    line.SetM_Locator_ID((int)Env.ZERO);
                }
                //
                if (counter)
                {
                    line.SetLine(fromLine.GetLine());
                  
                }
                //
                if (IsReversal)
                {
                    line.SetLine(fromLine.GetLine());

                    line.SetQtyEntered(Decimal.Negate(line.GetQtyEntered()));
                    line.SetMovementQty(Decimal.Negate(line.GetMovementQty()));
                    if (line.Get_ColumnIndex("ReversalDoc_ID") > 0)
                    {
                        line.SetReversalDoc_ID(fromLine.GetVA143_JobWorkInOutLine_ID());
                    }
                    line.SetM_AttributeSetInstance_ID(fromLine.GetM_AttributeSetInstance_ID());

                }
                line.SetProcessed(false);

                if (line.Save(Get_TrxName()))
                    count++;
                //	Cross Link
                if (counter)
                {
                    fromLine.Save(Get_TrxName());
                }
            }
            if (fromLines.Length != count)
            {
                log.Log(Level.SEVERE, "Line difference - From=" + fromLines.Length + " <> Saved=" + count);
            }
            return count;
        }

        public bool UnlockIt()
        {
            return true;
            //throw new NotImplementedException();
        }

        public string GetSummary() { return null; }

        public bool VoidIt()
        {
            log.Info(ToString());

            m_processMsg = ModelValidationEngine.Get().FireDocValidate(this, ModelValidatorVariables.DOCTIMING_BEFORE_COMPLETE);
            if (m_processMsg != null)
                return false;

            bool ok_to_void = false;

            if (DOCSTATUS_Drafted.Equals(GetDocStatus()) ||
                DOCSTATUS_Invalid.Equals(GetDocStatus()))
            {
                SetProcessed(true);
                SetDocAction(DOCACTION_None);
                ok_to_void = true;
            }
            else
                return false;

            m_processMsg = ModelValidationEngine.Get().FireDocValidate(this, ModelValidatorVariables.DOCTIMING_AFTER_COMPLETE);
            if (m_processMsg != null)
            {
                return false;
            }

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
                null, null));

            // Job Work ISSUE header
            int jobWorkOutID = Util.GetValueOfInt(DB.ExecuteScalar(
                "SELECT VA143_JobWorkInOut_ID FROM VA143_JobWorkInOut " +
                "WHERE VA143_JobWorkOrder_ID=" + Get_ValueAsInt("VA143_JobWorkOrder_ID") +
                " AND C_DocType_ID=" + jwiDocType,
                null, null));

            if (jobWorkOutID <= 0)
                return Env.ZERO;

            MVA143JobWorkInOutLine[] lines = GetJobWorkInOutLines(jobWorkOutID);

            foreach (MVA143JobWorkInOutLine line in lines)
            {
                decimal tc = Util.GetValueOfDecimal(line.GetVA143_TrxCost());
                decimal qty = Util.GetValueOfDecimal(line.GetMovementQty());

                trxCost = decimal.Multiply(tc, qty);
                cost = decimal.Add(cost, trxCost);
            }
              
            return cost;
        }

        public void SetRecordProcessed(bool processed)
        {

            if (Get_ID() == 0)
                return;

            string set = "SET Processed='" + (processed ? "Y" : "N") +
                         "' WHERE VA143_JobWorkInOut_ID=" + GetVA143_JobWorkInOut_ID();

            int no = DB.ExecuteQuery("UPDATE VA143_JobWorkInOut " + set, null, Get_Trx());

            int noLine = DB.ExecuteQuery("UPDATE VA143_JobWorkInOutLine " + set, null, Get_Trx());
            log.Fine("setProcessed - " + processed + " - Lines=" + noLine);
        }

        public bool CostingCalculation(MClient client, PO header , PO line, int ASI, decimal Qty, int M_Transaction_ID, bool isManual, bool callingbyProcess, Trx trx)
        {
            isReceipt = getIsReceipt();
            Decimal currentCostPrice = 0;
            jobWorkInCost = 0;
            String conversionNotFoundJW = String.Empty;
            MProduct product = MProduct.Get(GetCtx(), line.Get_ValueAsInt("M_Product_ID"));
            decimal qty = Util.GetValueOfDecimal(Qty);
            decimal price = decimal.Multiply(Convert.ToDecimal(line.Get_Value("Price")), qty); 
            String type = "In";
            if (!isReceipt)
            {
                qty = decimal.Negate(qty);
                type = "Out";
            }
            else
            {
                jobWorkInCost = GetJobOrderCost();
                if(jobWorkInCost.CompareTo(Env.ZERO) == 0)
                {
                    log.SaveError("", "Job Work In Cost not calculated");
                    return false;
                }
                if (price.CompareTo(Env.ZERO) > 0)
                {
                    jobWorkInCost = decimal.Add(jobWorkInCost, price);
                }
                currentCostPrice = jobWorkInCost;
            }
            if (MClient.Get(GetCtx(), GetAD_Client_ID()).IsCostImmediate())
            {
                if (product.GetProductType() == "I") // for Item Type product
                {
                    // Maintain Costing detail
                    CostingCheck costingCheck = new CostingCheck(GetCtx());
                    costingCheck.dsAccountingSchema = costingCheck.GetAccountingSchema(GetAD_Client_ID());
                    costingCheck.po = line;
                    costingCheck.isReversal = GetReversalDoc_ID() > 0 ? true : false;
                    costingCheck.M_Transaction_ID = M_Transaction_ID;
                    costingCheck.AD_Org_ID = GetAD_Org_ID();
                    costingCheck.M_Warehouse_ID = GetM_Warehouse_ID();
                    costingCheck.M_ASI_ID = ASI;
                    costingCheck.product = product;
                    costingCheck.movementDate = GetMovementDate();
                    costingCheck.SetTableName(line.GetTableName());
                    // check costing method is LIFO or FIFO
                    String costingMethod = MCostElement.CheckLifoOrFifoMethod(GetCtx(), GetAD_Client_ID(), line.Get_ValueAsInt("M_Product_ID"), trx);
                   

                    if (!MCostQueue.CreateProductCostsDetails(GetCtx(), GetAD_Client_ID(), GetAD_Org_ID(), product, ASI,
                   type, null, null, null, null, header, jobWorkInCost, qty, trx, costingCheck, out conversionNotFoundJW, optionalstr: (callingbyProcess ? "process" : "window")))
                    {
                        m_processMsg = Msg.GetMsg(GetCtx(), "VIS_CostNotCalculated");
                        if (!string.IsNullOrEmpty(costingCheck.errorMessage))
                        {
                            m_processMsg += costingCheck.errorMessage;
                        }
                        if ((MClient.Get(GetCtx(), GetAD_Client_ID()).Get_ColumnIndex("IsCostMandatory") > 0 && MClient.Get(GetCtx(), GetAD_Client_ID()).IsCostMandatory()) || callingbyProcess)
                        {
                            return false;
                        }
                    }
                    else
                    {
                        DB.ExecuteQuery(@"UPDATE VA143_JobWorkInOut SET IsCostImmediate = 'Y' 
                                WHERE VA143_JobWorkInOut_ID = " + GetVA143_JobWorkInOut_ID(), null, trx);

                        // Update M_Transaction with Cost Details
                        if (isReceipt)
                        {
                           
                            string standardCostingMethod = MCostElement.GetSelectedCostingMethod(GetCtx(), GetAD_Client_ID(), line.Get_ValueAsInt("M_Product_ID"), trx);
                           
                            
                            sql.Clear();
                            sql.Append("Update M_Transaction SET ");
                            if ("S".Equals(standardCostingMethod))
                            {
                                isStandardCost = true;
                                currentCostPrice = MCost.GetproductCosts(GetAD_Client_ID(), GetAD_Org_ID(),
                                            line.Get_ValueAsInt("M_Product_ID"), costingCheck.M_ASI_ID, trx, GetM_Warehouse_ID());
                                standardCost = currentCostPrice;
                                sql.Append($" ProductApproxCost = {currentCostPrice}");
                                sql.Append($", ProductCost = {currentCostPrice}");
                            }
                            else
                            {
                                sql.Append($" ProductApproxCost = {decimal.Divide(currentCostPrice, Qty)}");
                                sql.Append($", ProductCost = {decimal.Divide(currentCostPrice, Qty)}");
                            }
                        }
                        else
                        {
                            if (costingMethod != "" && Decimal.Negate(Qty) < 0)
                            {
                                currentCostPrice = MCost.GetLifoAndFifoCurrentCostFromCostQueueTransaction(GetCtx(), GetAD_Client_ID(), GetAD_Org_ID(),
                                                   line.Get_ValueAsInt("M_Product_ID"), costingCheck.M_ASI_ID, 7, line.Get_ValueAsInt("VA143_JobWorkInOutLine_ID"), costingMethod,
                                                   GetM_Warehouse_ID(), true, trx);
                            }
                            sql.Clear();
                            sql.Append("Update M_Transaction SET ");
                            if (currentCostPrice != 0)
                            {
                                sql.Append($" ProductApproxCost = {currentCostPrice}");
                            }
                            currentCostPrice = MCost.GetproductCosts(GetAD_Client_ID(), GetAD_Org_ID(),
                                            line.Get_ValueAsInt("M_Product_ID"), costingCheck.M_ASI_ID, trx, GetM_Warehouse_ID());
                            if (!sql.ToString().Contains("ProductApproxCost"))
                            {
                                sql.Append($" ProductApproxCost = {currentCostPrice}");
                            }
                            jobWorkOutCost = currentCostPrice;

                            sql.Append($", ProductCost = {currentCostPrice}");
                        }

                        //sql.Append($", ProductCost = {currentCostPrice}");
                        sql.Append($", M_CostElement_ID = {costingCheck.definedCostingElement}");
                        sql.Append($" , CostingLevel =  { GlobalVariable.TO_STRING(costingCheck.costinglevel)}");
                        sql.Append($" WHERE M_Transaction_ID = { costingCheck.M_Transaction_ID}");
                        DB.ExecuteQuery(sql.ToString(), null, trx);

                    }
                }
            }

            int updateCost = updateJobWorkInOutLineCost(line, trx);

            return true;
        }

        private int updateJobWorkInOutLineCost(PO line, Trx trx)
        {
            int updateLineCost = 0;
            if (isReceipt)
            {
                decimal trxCost = Env.ZERO;
                decimal movementQty = Convert.ToDecimal(line.Get_Value("MovementQty"));
                if (movementQty.CompareTo(Env.ZERO) != 0)
                {
                    trxCost = decimal.Divide(jobWorkInCost, movementQty);
                }
                if (isStandardCost)
                {
                    updateLineCost = DB.ExecuteQuery("UPDATE VA143_JobWorkInOutLine SET VA143_TrxCost=" + Math.Abs(trxCost) + " , ActualCost=" + Math.Abs(standardCost) + ", VA143_IsStandardCosting='Y', IsCostImmediate = 'Y', VA143_CostVariance=(ActualCost-VA143_TrxCost)  WHERE VA143_JobWorkInOutLine_ID=" + line.Get_ValueAsInt("VA143_JobWorkInOutLine_ID"), null, trx);
                }
                else
                {
                    updateLineCost = DB.ExecuteQuery("UPDATE VA143_JobWorkInOutLine SET VA143_TrxCost=" + Math.Abs(trxCost) + " , ActualCost=" + Math.Abs(trxCost) + ", IsCostImmediate = 'Y', VA143_CostVariance=(ActualCost-VA143_TrxCost) WHERE VA143_JobWorkInOutLine_ID=" + line.Get_ValueAsInt("VA143_JobWorkInOutLine_ID"), null, trx);
                }
                //int updateAttributeCost = DB.ExecuteQuery("UPDATE VA143_JWInOutLineMA SET VA143_TrxCost=" + Math.Abs(trxCost) + " WHERE VA143_JWInOutLineMA_ID=" + ma.GetVA143_JWInOutLineMA_ID(), null, trx);
            }
            else
            {
                updateLineCost = DB.ExecuteQuery("UPDATE VA143_JobWorkInOutLine SET VA143_TrxCost=" + Math.Abs(jobWorkOutCost) + " , ActualCost=" + Math.Abs(jobWorkOutCost) + ", IsCostImmediate = 'Y', VA143_CostVariance=(ActualCost-VA143_TrxCost) WHERE VA143_JobWorkInOutLine_ID=" + line.Get_ValueAsInt("VA143_JobWorkInOutLine_ID"), null, trx);
                //int updateAttributeCost = DB.ExecuteQuery("UPDATE VA143_JWInOutLineMA SET VA143_TrxCost=" + Math.Abs(jobWorkOutCost) + " WHERE VA143_JWInOutLineMA_ID=" + ma.GetVA143_JWInOutLineMA_ID(), null, trx);
            }
            log.Info("Job Work InOut Line Cost Updated " + updateLineCost);

            return updateLineCost;

        }
    }


}
