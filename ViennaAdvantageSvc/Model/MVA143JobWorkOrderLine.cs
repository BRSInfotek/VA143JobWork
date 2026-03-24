using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using VAdvantage.DataBase;
using VAdvantage.Logging;
using VAdvantage.Model;
using VAdvantage.Utility;
//using VIS.DBase;

namespace VA143.Model
{
    public class MVA143JobWorkOrderLine : X_VA143_JobWorkOrderLine
    {
        private static readonly VLogger log = VLogger.GetVLogger(typeof(MVA143JobWorkOrderLine).FullName);

        private MVA143JWComponentLine[] m_lines = null;

        public MVA143JobWorkOrderLine(Ctx ctx, int VA143_JobWorkOrderLine_ID, Trx trxName)
            : base(ctx, VA143_JobWorkOrderLine_ID, trxName)
        {
        }

        public MVA143JobWorkOrderLine(Ctx ctx, DataRow rs, Trx trxName)
            : base(ctx, rs, trxName)
        {
        }

        protected override bool BeforeSave(bool newRecord)
        {
            if (!newRecord && Is_ValueChanged("Qty"))
            {
                if (HasComponents())
                {
                    //UpdateComponentQuantities();
                    DeleteOldComponents();
                    if (GetM_BOM_ID() > 0)
                        CreateBOMComponents();
                }
            }

            // Get Line No
            if (GetLine() == 0)
            {
                string sql = "SELECT COALESCE(MAX(Line),0)+10 FROM VA143_JobWorkOrderLine_ID WHERE VA143_JobWorkOrder_ID=" + GetVA143_JobWorkOrder_ID();
                int ii = Util.GetValueOfInt(DB.ExecuteScalar(sql, null, Get_Trx()));
                SetLine(ii);
            }

            return true;
        }

        private void UpdateComponentQuantities()
        {
            //string sql = @"UPDATE VA143_JWComponentLine
            //       SET QtyEntered = QtyEntered / @OldQty * @NewQty
            //       WHERE VA143_JobWorkOrderLine_ID=@VA143_JobWorkOrderLine_ID";

            string sql = @"UPDATE VA143_JWComponentLine
                   SET VA143_ComponentQty = VA143_ComponentQty / @OldQty * @NewQty, VA143_ConvertedQty = VA143_ComponentQty / @OldQty * @ConvertedNewQty
                   WHERE VA143_JobWorkOrderLine_ID=@VA143_JobWorkOrderLine_ID";

            int updated = 0;
            try
            {
                SqlParameter[] param = new SqlParameter[3];
                param[0] = new SqlParameter("@OldQty", GetQtyEnteredOld());
                param[1] = new SqlParameter("@NewQty", GetQty());
                param[2] = new SqlParameter("@VA143_JobWorkOrderLine_ID", Get_ID());
                param[3] = new SqlParameter("@ConvertedNewQty", GetVA143_QtyConverted());

                updated = DB.ExecuteQuery(sql, param, Get_TrxName());
            }
            catch (Exception ex)
            {
                log.Log(Level.SEVERE, "Error updating component quantities", ex);
            }

            log.Info("Updated Component Quantities: " + updated);
        }

        private Decimal GetQtyEnteredOld()
        {
            string sql = "SELECT QtyEntered FROM VA143_JobWorkOrderLine WHERE VA143_JobWorkOrderLine_ID=@VA143_JobWorkOrderLine_ID";
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("@VA143_JobWorkOrderLine_ID", Get_ID());

            object val = DB.ExecuteScalar(sql, param, Get_TrxName());
            return Util.GetValueOfDecimal(val);
        }

        private bool HasComponents()
        {
            string sql = "SELECT COUNT(*) FROM VA143_JWComponentLine WHERE VA143_JobWorkOrderLine_ID=" + Get_ID();
            int count = Util.GetValueOfInt(DB.ExecuteScalar(sql, null, Get_Trx()));
            return count > 0;
        }

        protected override bool AfterSave(bool newRecord, bool success)
        {
            if (success)
            {
                if (GetC_Charge_ID() > 0)
                {
                    UpdateJobOrderHeaderTotals();
                }

                string sql = "SELECT VA143_JobOrderType FROM VA143_JobWorkOrder WHERE VA143_JobWorkOrder_ID=" + GetVA143_JobWorkOrder_ID();
                string jobType = Util.GetValueOfString(DB.ExecuteScalar(sql, null, Get_Trx()));

                if ("IO".Equals(jobType, StringComparison.InvariantCultureIgnoreCase))
                {
                    if (!newRecord && Is_ValueChanged("M_BOM_ID"))
                    {
                        DeleteOldComponents();
                        if (GetM_BOM_ID() > 0)
                            CreateBOMComponents();
                    }
                    else if (newRecord)
                    {
                        CreateBOMComponents();
                    }

                    string sqlcost = "select sum(VA143_ConvertedQty * currentcostprice) from VA143_JWComponentLine where VA143_JobWorkOrderLine_ID=" + GetVA143_JobWorkOrderLine_ID();
                    decimal costPrice = Util.GetValueOfDecimal(DB.ExecuteScalar(sqlcost, null, Get_Trx()));

                    if (costPrice > 0)
                    {
                        decimal currentcostprice = costPrice / GetVA143_QtyConverted();
                        string sqlCost = "UPDATE VA143_JobWorkOrderLine SET currentcostprice=" + currentcostprice +
                                         " WHERE VA143_JobWorkOrderLine_ID=" + GetVA143_JobWorkOrderLine_ID();
                        int no = DB.ExecuteQuery(sqlCost, null, Get_Trx());
                        if (no != 1)
                            log.Warning("(1) #" + no);
                    }
                    else
                    {
                        decimal currentcostprice = 0;
                        string sqlCost = "UPDATE VA143_JobWorkOrderLine SET currentcostprice=" + currentcostprice +
                                         " WHERE VA143_JobWorkOrderLine_ID=" + GetVA143_JobWorkOrderLine_ID();
                        int no = DB.ExecuteQuery(sqlCost, null, Get_Trx());
                        if (no != 1)
                            log.Warning("(1) #" + no);
                    }
                }
                else
                {
                    DeleteOldComponents();
                }
            }

            return true;
        }

        protected override bool BeforeDelete()
        {
            if (GetC_Charge_ID() > 0)
            {
                UpdateJobOrderHeaderTotals();
            }

            DeleteOldComponents();
            return true;
        }

        private void DeleteOldComponents()
        {
            string sql = "DELETE FROM VA143_JWComponentLine WHERE VA143_JobWorkOrderLine_ID=" + Get_ID();
            int deleted = DB.ExecuteQuery(sql, null, Get_Trx());
            log.Info("Deleted Components: " + deleted);
        }

        private void CreateBOMComponents()
        {

            //string sql = "SELECT M_Product_ID, Line, C_UOM_ID, Description, QtyBOM " +
            //             "FROM M_BOMProduct WHERE M_BOM_ID=" + GetM_BOM_ID();

            string sql = "SELECT prbom.M_ProductBOM_ID, prbom.Line, p.C_UOM_ID, prbom.vamfg_uom_id, prbom.BOMQty " +
                       "FROM M_BOMProduct prbom " +
                       "JOIN M_Product p ON p.M_Product_ID=prbom.M_ProductBOM_ID " +
                       "WHERE prbom.M_BOM_ID=" + GetM_BOM_ID();

            DataSet ds = DB.ExecuteDataset(sql, null, Get_Trx());
            if (ds == null || ds.Tables[0].Rows.Count == 0)
                return;

            foreach (DataRow rs in ds.Tables[0].Rows)
            {
                int productId = Util.GetValueOfInt(rs["M_ProductBOM_ID"]);
                decimal qtyBOM = Util.GetValueOfDecimal(rs["BOMQty"]);

                if (qtyBOM == 0)
                    qtyBOM = 0;

                decimal qty = GetQty() == 0 ? 1 : GetQty();
                decimal qtyConverted = GetVA143_QtyConverted() == 0 ? 1 : GetVA143_QtyConverted();

                MVA143JWComponentLine component = new MVA143JWComponentLine(GetCtx(), 0, Get_Trx());
                component.SetAD_Org_ID(GetAD_Org_ID());
                component.SetVA143_JobWorkOrderLine_ID(Get_ID());
                component.SetLine(Util.GetValueOfInt(rs["Line"]));
                //component.SetDescription(Util.GetValueOfString(rs["Description"]));
                component.SetM_Product_ID(productId);
                component.SetVA143_ComponentQty(qtyBOM * qty);
                component.SetC_UOM_ID(Util.GetValueOfInt(rs["C_UOM_ID"]));
                component.SetVA143_ConvertedQty(qtyBOM * qtyConverted);
                component.Set_ValueNoCheck("QtyComponent", qtyBOM);

                if (component.Save())
                    UpdateComponentCurrentCost(component);
            }
        }

        private List<MVA143JWComponentLine> GetJobLineComponents(MVA143JobWorkOrderLine jobOrderLine)
        {
            List<MVA143JWComponentLine> components = new List<MVA143JWComponentLine>();
            string sql = "SELECT * FROM VA143_JWComponentLine WHERE VA143_JobWorkOrderLine_ID=" + jobOrderLine.GetVA143_JobWorkOrderLine_ID();
            DataSet ds = DB.ExecuteDataset(sql, null, Get_Trx());

            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    components.Add(new MVA143JWComponentLine(GetCtx(), dr, Get_Trx()));
                }
            }
            return components;
        }

        private string UpdateComponentCurrentCost(MVA143JWComponentLine line)
        {
            string sql = "UPDATE VA143_JWComponentLine SET CurrentCostPrice=0 WHERE VA143_JWComponentLine_ID=" + line.GetVA143_JWComponentLine_ID();
            DB.ExecuteQuery(sql, null, Get_Trx());
            log.Fine("Current Cost updated at C_JobLineComponents");
            return "";
        }

        private void UpdateJobOrderHeaderTotals()
        {
            string sql = "SELECT SUM(LineNetAmt) FROM VA143_JobWorkOrderLine WHERE VA143_JobWorkOrder_ID=" + GetVA143_JobWorkOrder_ID() + " AND C_Charge_ID IS NOT NULL";
            decimal lineNet = Util.GetValueOfDecimal(DB.ExecuteScalar(sql, null, Get_Trx()));

            string sqlTotal = "SELECT SUM(VA143_TotalLineNetAmt) FROM VA143_JobWorkOrderLine WHERE VA143_JobWorkOrder_ID=" + GetVA143_JobWorkOrder_ID() + " AND C_Charge_ID IS NOT NULL";
            decimal totalNet = Util.GetValueOfDecimal(DB.ExecuteScalar(sqlTotal, null, Get_Trx()));

            string update = "UPDATE VA143_JobWorkOrder SET TotalLines=" + lineNet + ", GrandTotal=" + totalNet +
                            " WHERE VA143_JobWorkOrder_ID=" + GetVA143_JobWorkOrder_ID();
            DB.ExecuteQuery(update, null, Get_Trx());
        }
    }
}
