using System;
using System.Collections.Generic;
using System.Data;
using VAdvantage.Utility;
using VIS.DBase;

namespace VA143.Models
{
    /// <summary>
    /// Model Class:
    /// This class provides helper methods to fetch
    /// Job Work Requisition related data from database.
    ///
    /// Purpose:
    /// - Used in callouts / UI / backend validations
    /// - Encapsulates frequently used SQL queries
    /// - Returns values in Dictionary format for flexibility
    /// </summary>
    public class VA143JobWorkRequisitionModel
    {
        /// <summary>
        /// Fetch Job Order Type from Job Work Requisition header.
        ///
        /// Returns:
        /// - VA143_JobOrderType
        /// 
        /// Used to identify whether requisition is:
        /// - Component Issued by Organization
        /// - Component Issued by Vendor
        /// - Other custom Job Order types
        /// </summary>
        public Dictionary<string, object> GetJobOrderType(Ctx ctx, int requisitionID)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            string sql = "SELECT VA143_JobOrderType FROM VA143_JobWorkRequisition WHERE VA143_JobWorkRequisition_ID=" + requisitionID;
            DataSet ds = DB.ExecuteDataset(sql);

            // Check if record exists
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                result.Add("VA143_JobOrderType", Util.GetValueOfString(ds.Tables[0].Rows[0]["VA143_JobOrderType"]));
            }

            return result;
        }

        /// <summary>
        /// Fetch Standard Precision of given UOM.
        ///
        /// Returns:
        /// - Precision (StdPrecision)
        ///
        /// Used for:
        /// - Quantity rounding
        /// - UOM-based decimal precision handling
        /// </summary>
        public Dictionary<string, object> GetUOMPrecision(Ctx ctx, int C_UOM_ID)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            string sql = "SELECT StdPrecision FROM C_UOM WHERE C_UOM_ID=" + C_UOM_ID;
            DataSet ds = DB.ExecuteDataset(sql);

            // Check if UOM exists
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                result.Add("Precision", Util.GetValueOfInt(ds.Tables[0].Rows[0]["StdPrecision"]));
            }

            return result;
        }

        /// <summary>
        /// Fetch Product-related default values.
        ///
        /// Returns:
        /// - C_UOM_ID
        /// - M_BOM_ID
        ///
        /// Used when product is selected in Job Work Requisition Line,
        /// to auto-fill:
        /// - UOM
        /// - BOM
        /// </summary>
        public Dictionary<string, object> GetFromProduct(Ctx ctx, int M_Product_ID)
        {
            Dictionary<string, object> productDetails = new Dictionary<string, object>();

            String sql = "SELECT pr.C_UOM_ID, bom.M_BOM_ID " +
                "FROM M_Product pr JOIN M_BOM bom ON (pr.M_Product_ID=bom.M_Product_ID) " +
                "WHERE pr.M_Product_ID=" + M_Product_ID;

            DataSet ds = DB.ExecuteDataset(sql);

            // Check if product + BOM data exists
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