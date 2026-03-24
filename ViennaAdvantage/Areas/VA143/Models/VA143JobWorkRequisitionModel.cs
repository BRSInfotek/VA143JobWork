using System;
using System.Collections.Generic;
using System.Data;
using VAdvantage.Utility;
using VIS.DBase;

namespace VA143.Models
{
    public class VA143JobWorkRequisitionModel
    {
        public Dictionary<string, object> GetJobOrderType(Ctx ctx, int requisitionID)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            string sql = "SELECT VA143_JobOrderType FROM VA143_JobWorkRequisition WHERE VA143_JobWorkRequisition_ID=" + requisitionID;
            DataSet ds = DB.ExecuteDataset(sql);

            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                result.Add("VA143_JobOrderType", Util.GetValueOfString(ds.Tables[0].Rows[0]["VA143_JobOrderType"]));
            }

            return result;
        }

        public Dictionary<string, object> GetUOMPrecision(Ctx ctx, int C_UOM_ID)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            string sql = "SELECT StdPrecision FROM C_UOM WHERE C_UOM_ID=" + C_UOM_ID;
            DataSet ds = DB.ExecuteDataset(sql);

            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                result.Add("Precision", Util.GetValueOfInt(ds.Tables[0].Rows[0]["StdPrecision"]));
            }

            return result;
        }

        public Dictionary<string, object> GetFromProduct(Ctx ctx, int M_Product_ID)
        {
            Dictionary<string, object> productDetails = new Dictionary<string, object>();

            String sql = "SELECT pr.C_UOM_ID, bom.M_BOM_ID " +
                "FROM M_Product pr JOIN M_BOM bom ON (pr.M_Product_ID=bom.M_Product_ID) " +
                "WHERE pr.M_Product_ID=" + M_Product_ID;

            DataSet ds = DB.ExecuteDataset(sql);

            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                DataRow dr = ds.Tables[0].Rows[0];

                productDetails.Add("C_UOM_ID", Util.GetValueOfInt(dr["C_UOM_ID"]));
                productDetails.Add("M_BOM_ID", Util.GetValueOfInt(dr["M_BOM_ID"]));
            }

            return productDetails;
        }
    }
}
