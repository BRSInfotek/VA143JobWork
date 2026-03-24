using System;
using System.Collections.Generic;
using System.Data;
using VAdvantage.Utility;
using VIS.DBase;

namespace VA143.Models
{
    public class VA143JobWorkInoutModel
    {
        public VA143JobWorkInoutModel()
        {

        }

        /// <summary>
        /// GetFromJobWorkOrder
        /// </summary>
        /// <param name="ctx"></param>
        /// <param name="VA143_JobWorkOrder_ID"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetFromJobWorkOrder(Ctx ctx, int VA143_JobWorkOrder_ID)
        {
            Dictionary<string, object> orderDetails = new Dictionary<string, object>();

            string sql = @"SELECT 
                                C_BPartner_ID,
                                C_BPartner_Location_ID,
                                AD_User_ID,
                                M_Warehouse_ID,
                                VA143_PriorityRule, C_Currency_ID, DateOrdered
                           FROM VA143_JobWorkOrder
                           WHERE VA143_JobWorkOrder_ID = " + VA143_JobWorkOrder_ID;

            DataSet ds = DB.ExecuteDataset(sql);

            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                DataRow dr = ds.Tables[0].Rows[0];

                string sqlConversionType = "SELECT C_ConversionType_ID FROM C_ConversionType WHERE IsDefault='Y' ORDER BY C_ConversionType_ID LIMIT 1";

                int C_ConversionType_ID = Util.GetValueOfInt(DB.ExecuteScalar(sqlConversionType, null, null));
                DateTime now = DateTime.Now;

                orderDetails.Add("C_BPartner_ID", Util.GetValueOfInt(dr["C_BPartner_ID"]));
                orderDetails.Add("C_BPartner_Location_ID", Util.GetValueOfInt(dr["C_BPartner_Location_ID"]));
                orderDetails.Add("AD_User_ID", Util.GetValueOfInt(dr["AD_User_ID"]));
                orderDetails.Add("M_Warehouse_ID", Util.GetValueOfInt(dr["M_Warehouse_ID"]));
                orderDetails.Add("C_Currency_ID", Util.GetValueOfInt(dr["C_Currency_ID"]));
                orderDetails.Add("VA143_PriorityRule", Util.GetValueOfString(dr["VA143_PriorityRule"]));
                orderDetails.Add("DateOrdered", Util.GetValueOfDateTime(dr["DateOrdered"]));
                orderDetails.Add("CurrentDate", now);
                orderDetails.Add("C_ConversionType_ID", C_ConversionType_ID);
            }

            return orderDetails;
        }

        /// <summary>
        /// GetFromJobWorkOrderLine
        /// </summary>
        /// <param name="ctx"></param>
        /// <param name="VA143_JobWorkOrderLine_ID"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetFromJobWorkOrderLine(Ctx ctx, int VA143_JobWorkOrderLine_ID)
        {
            Dictionary<string, object> orderLineDetails = new Dictionary<string, object>();

            string sql = @"SELECT 
                                M_Product_ID,
                                C_Charge_ID,
                                PriceEntered,
                                M_AttributeSetInstance_ID,
                                C_UOM_ID,
                                Qty, VA143_QtyConverted
                           FROM VA143_JobWorkOrderLine
                           WHERE VA143_JobWorkOrderLine_ID = " + VA143_JobWorkOrderLine_ID;

            DataSet ds = DB.ExecuteDataset(sql);

            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                DataRow dr = ds.Tables[0].Rows[0];

                orderLineDetails.Add("M_Product_ID", Util.GetValueOfInt(dr["M_Product_ID"]));
                orderLineDetails.Add("C_Charge_ID", Util.GetValueOfInt(dr["C_Charge_ID"]));
                orderLineDetails.Add("Price", Util.GetValueOfDecimal(dr["PriceEntered"]));
                orderLineDetails.Add("M_AttributeSetInstance_ID", Util.GetValueOfInt(dr["M_AttributeSetInstance_ID"]));
                orderLineDetails.Add("C_UOM_ID", Util.GetValueOfInt(dr["C_UOM_ID"]));
                orderLineDetails.Add("QtyEntered", Util.GetValueOfInt(dr["Qty"]));
                orderLineDetails.Add("MovementQty", Util.GetValueOfInt(dr["VA143_QtyConverted"]));
            }

            return orderLineDetails;
        }

        /// <summary>
        /// GetFromComponentLine
        /// </summary>
        /// <param name="ctx"></param>
        /// <param name="VA143_JWComponentLine_ID"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetFromComponentLine(Ctx ctx, int VA143_JWComponentLine_ID)
        {
            Dictionary<string, object> orderLineDetails = new Dictionary<string, object>();

            string sql = @"SELECT jcl.M_Product_ID, 
                                  jcl.C_UOM_ID, jcl.Line, jcl.VA143_ComponentQty, jol.C_Charge_ID, jcl.VA143_ConvertedQty, jol.M_AttributeSetInstance_ID
                           FROM VA143_JWComponentLine jcl
                            JOIN VA143_JobWorkOrderLine jol ON jol.VA143_JobWorkOrderLine_ID=jcl.VA143_JobWorkOrderLine_ID
                           WHERE jcl.VA143_JWComponentLine_ID =" + VA143_JWComponentLine_ID;

            DataSet ds = DB.ExecuteDataset(sql);

            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                DataRow dr = ds.Tables[0].Rows[0];

                orderLineDetails.Add("M_Product_ID", Util.GetValueOfInt(dr["M_Product_ID"]));
                orderLineDetails.Add("C_Charge_ID", Util.GetValueOfInt(dr["C_Charge_ID"]));
                orderLineDetails.Add("M_AttributeSetInstance_ID", Util.GetValueOfInt(dr["M_AttributeSetInstance_ID"]));
                orderLineDetails.Add("Line", Util.GetValueOfInt(dr["Line"]));
                orderLineDetails.Add("C_UOM_ID", Util.GetValueOfInt(dr["C_UOM_ID"]));
                orderLineDetails.Add("QtyEntered", Util.GetValueOfInt(dr["VA143_ComponentQty"]));
                orderLineDetails.Add("MovementQty", Util.GetValueOfInt(dr["VA143_ConvertedQty"]));
            }

            return orderLineDetails;
        }

        /// <summary>
        /// Get Job Work Order Line Details
        /// </summary>
        public Dictionary<string, object> GetJobWorkOrderLine(Ctx ctx, int VA143_JobWorkOrderLine_ID)
        {
            Dictionary<string, object> orderLineDetails = new Dictionary<string, object>();
           
            string sql = @"SELECT 
                                M_Product_ID,
                                C_UOM_ID,
                                Qty,
                                M_AttributeSetInstance_ID,
                                C_Charge_ID,
                                Description
                           FROM VA143_JobWorkOrderLine
                           WHERE VA143_JobWorkOrderLine_ID = " + VA143_JobWorkOrderLine_ID;

            DataSet ds = DB.ExecuteDataset(sql);

            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                DataRow dr = ds.Tables[0].Rows[0];

                orderLineDetails.Add("M_Product_ID", Util.GetValueOfInt(dr["M_Product_ID"]));
                orderLineDetails.Add("C_UOM_ID", Util.GetValueOfInt(dr["C_UOM_ID"]));
                orderLineDetails.Add("Qty", Util.GetValueOfDecimal(dr["Qty"]));
                orderLineDetails.Add("M_AttributeSetInstance_ID", Util.GetValueOfInt(dr["M_AttributeSetInstance_ID"]));
                orderLineDetails.Add("C_Charge_ID", Util.GetValueOfInt(dr["C_Charge_ID"]));
                orderLineDetails.Add("Description", Util.GetValueOfString(dr["Description"]));
            }

            return orderLineDetails;
        }

        /// <summary>
        /// GetFromBPartner
        /// </summary>
        /// <param name="ctx"></param>
        /// <param name="VA143_JobWorkOrderLine_ID"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetFromBPartner(Ctx ctx, int C_BPartner_ID)
        {
            Dictionary<string, object> bPartnerDetails = new Dictionary<string, object>();

            String sql = "SELECT l.C_BPartner_Location_ID,c.AD_User_ID "
            + "FROM C_BPartner p, C_BPartner_Location l, AD_User c "
            + "WHERE l.IsActive='Y' AND p.C_BPartner_ID=l.C_BPartner_ID(+)"
            + " AND p.C_BPartner_ID=c.C_BPartner_ID(+)"
            + " AND p.C_BPartner_ID=" + C_BPartner_ID;

            DataSet ds = DB.ExecuteDataset(sql);

            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                DataRow dr = ds.Tables[0].Rows[0];

                bPartnerDetails.Add("C_BPartner_Location_ID", Util.GetValueOfInt(dr["C_BPartner_Location_ID"]));
                bPartnerDetails.Add("AD_User_ID", Util.GetValueOfInt(dr["AD_User_ID"]));
            }

            return bPartnerDetails;
        }
    }
}
