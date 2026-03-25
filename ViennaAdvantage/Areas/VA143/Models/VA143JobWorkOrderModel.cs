using System;
using System.Collections.Generic;
using System.Data;
using VAdvantage.Utility;
using VIS.DBase;

namespace VA143.Models
{
    /// <summary>
    /// Model Class:
    /// This class provides helper methods to fetch and update
    /// Job Work related data from database.
    ///
    /// Purpose:
    /// - Used in callouts / processes / UI layer
    /// - Encapsulates database queries
    /// - Returns data in Dictionary format for flexibility
    /// </summary>
    public class VA143JobWorkOrderModel
    {
        /// <summary>
        /// Fetch Job Work Requisition header details.
        ///
        /// Returns:
        /// - AD_User_ID
        /// - M_Warehouse_ID
        /// - PriorityRule
        /// </summary>
        public Dictionary<string, object> GetJobWorkRequisition(Ctx ctx, int jobRequisitionID)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            string sql = @"SELECT AD_User_ID, 
                                  M_Warehouse_ID, VA143_PriorityRule
                           FROM VA143_JobWorkRequisition
                           WHERE VA143_JobWorkRequisition_ID=" + jobRequisitionID;

            DataSet ds = DB.ExecuteDataset(sql);

            // Check if data exists
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                DataRow dr = ds.Tables[0].Rows[0];

                // Map values into dictionary
                // result["C_BPartner_ID"] = Util.GetValueOfInt(dr["C_BPartner_ID"]);
                // result["C_BPartner_Location_ID"] = Util.GetValueOfInt(dr["C_BPartner_Location_ID"]);
                result["AD_User_ID"] = Util.GetValueOfInt(dr["AD_User_ID"]);
                result["M_Warehouse_ID"] = Util.GetValueOfInt(dr["M_Warehouse_ID"]);
                result["PriorityRule"] = Util.GetValueOfString(dr["VA143_PriorityRule"]);
            }

            return result;
        }

        /// <summary>
        /// Fetch Job Work Requisition Line details.
        ///
        /// Returns:
        /// - Product
        /// - Charge
        /// - PriceEntered
        /// - Attribute Set Instance
        /// - UOM
        /// - Quantity
        /// - Converted Quantity
        /// </summary>
        public Dictionary<string, object> GetJobWorkRequisitionLine(Ctx ctx, int lineID)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            string sql = @"SELECT M_Product_ID, C_Charge_ID, PriceEntered,
                                  M_AttributeSetInstance_ID, C_UOM_ID, Qty, VA143_QtyConverted
                           FROM VA143_JobWorkRequisitionLine
                           WHERE VA143_JobWorkRequisitionLine_ID=" + lineID;

            DataSet ds = DB.ExecuteDataset(sql);

            // Check if data exists
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                DataRow dr = ds.Tables[0].Rows[0];

                // Map values into dictionary
                result["M_Product_ID"] = Util.GetValueOfInt(dr["M_Product_ID"]);
                result["C_Charge_ID"] = Util.GetValueOfInt(dr["C_Charge_ID"]);
                result["PriceEntered"] = Util.GetValueOfDecimal(dr["PriceEntered"]);
                result["M_AttributeSetInstance_ID"] = Util.GetValueOfInt(dr["M_AttributeSetInstance_ID"]);
                result["C_UOM_ID"] = Util.GetValueOfInt(dr["C_UOM_ID"]);
                result["Qty"] = Util.GetValueOfDecimal(dr["Qty"]);
                result["VA143_QtyConverted"] = Util.GetValueOfDecimal(dr["VA143_QtyConverted"]);
            }

            return result;
        }

        /// <summary>
        /// Fetch Document Type details.
        ///
        /// Returns:
        /// - IsJobWork flag (used to identify Job Work related document types)
        /// </summary>
        public Dictionary<string, object> GetDocumentType(Ctx ctx, int docTypeID)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            string sql = "SELECT IsJobWork FROM C_DocType WHERE C_DocType_ID=" + docTypeID;
            DataSet ds = DB.ExecuteDataset(sql);

            // Check if data exists
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                result["IsJobWork"] = Util.GetValueOfString(ds.Tables[0].Rows[0]["IsJobWork"]);
            }

            return result;
        }

        /// <summary>
        /// Fetch Tax Rate for given Tax ID.
        ///
        /// Returns:
        /// - Rate (Tax percentage)
        /// </summary>
        public Dictionary<string, object> GetTaxRate(Ctx ctx, int taxID)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            string sql = "SELECT Rate FROM C_Tax WHERE C_Tax_ID=" + taxID;

            // Execute scalar query to get tax rate
            object rate = DB.ExecuteScalar(sql, null, null);

            result["Rate"] = Util.GetValueOfDecimal(rate);

            return result;
        }

        /// <summary>
        /// Updates Component Converted Quantities
        /// based on Job Work Order Line converted quantity.
        ///
        /// Logic:
        /// - Fetch all component lines linked to Job Work Order Line
        /// - Multiply BOM quantity with converted quantity
        /// - Update QtyConverted in component lines
        /// </summary>
        public void UpdateComponentQuantities(Ctx ctx, int jobOrderLineID, decimal convertedQty)
        {
            string sql = @"SELECT VA143_JWComponentLine_ID, QtyComponent 
                           FROM VA143_JWComponentLine 
                           WHERE VA143_JobWorkOrderLine_ID=" + jobOrderLineID;

            DataSet ds = DB.ExecuteDataset(sql);

            // Check if component lines exist
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    int componentID = Util.GetValueOfInt(dr["VA143_JWComponentLine_ID"]);
                    decimal bomQty = Util.GetValueOfDecimal(dr["QtyComponent"]);

                    // Calculate new converted quantity
                    decimal newQty = bomQty * convertedQty;

                    string update = @"UPDATE VA143_JWComponentLine 
                                      SET QtyConverted=" + newQty +
                                      " WHERE VA143_JWComponentLine_ID=" + componentID;

                    // Update database
                    DB.ExecuteQuery(update, null, null);
                }
            }
        }

        /// <summary>
        /// Fetch Tax ID based on Charge.
        ///
        /// Returns:
        /// - C_Tax_ID linked with given Charge
        /// </summary>
        public Dictionary<string, object> GetChargeTax(Ctx ctx, int chargeID)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            string sql = "SELECT C_Tax_ID FROM C_Charge WHERE C_Charge_ID=" + chargeID;

            // Execute scalar query to get tax ID
            object tax = DB.ExecuteScalar(sql, null, null);

            result["C_Tax_ID"] = Util.GetValueOfInt(tax);

            return result;
        }
    }
}