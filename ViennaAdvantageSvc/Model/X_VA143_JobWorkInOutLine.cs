namespace VA143.Model
{
    /** Generated Model - DO NOT CHANGE */
    using System;
    using System.Text;
    using VAdvantage.DataBase;
    using VAdvantage.Common;
    using VAdvantage.Classes;
    using VAdvantage.Process;
    using VAdvantage.Model;
    using VAdvantage.Utility;
    using System.Data;/** Generated Model for VA143_JobWorkInOutLine
 *  @author Raghu (Updated) 
 *  @version Vienna Framework 1.1.1 - $Id$ */
    public class X_VA143_JobWorkInOutLine : PO
    {
        public X_VA143_JobWorkInOutLine(Context ctx, int VA143_JobWorkInOutLine_ID, Trx trxName) : base(ctx, VA143_JobWorkInOutLine_ID, trxName)
        {/** if (VA143_JobWorkInOutLine_ID == 0){SetLine (0);// @SQL=SELECT NVL(MAX(Line),0)+10 AS DefaultValue FROM VA143_JobWorkInOutLine WHERE VA143_JobWorkInOut_ID=@VA143_JobWorkInOut_ID@
SetVA143_JobWorkInOut_ID (0);SetVA143_JobWorkInOutLine_ID (0);} */
        }
        public X_VA143_JobWorkInOutLine(Ctx ctx, int VA143_JobWorkInOutLine_ID, Trx trxName) : base(ctx, VA143_JobWorkInOutLine_ID, trxName)
        {/** if (VA143_JobWorkInOutLine_ID == 0){SetLine (0);// @SQL=SELECT NVL(MAX(Line),0)+10 AS DefaultValue FROM VA143_JobWorkInOutLine WHERE VA143_JobWorkInOut_ID=@VA143_JobWorkInOut_ID@
SetVA143_JobWorkInOut_ID (0);SetVA143_JobWorkInOutLine_ID (0);} */
        }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_VA143_JobWorkInOutLine(Context ctx, DataRow rs, Trx trxName) : base(ctx, rs, trxName) { }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_VA143_JobWorkInOutLine(Ctx ctx, DataRow rs, Trx trxName) : base(ctx, rs, trxName) { }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_VA143_JobWorkInOutLine(Ctx ctx, IDataReader dr, Trx trxName) : base(ctx, dr, trxName) { }/** Static Constructor 
 Set Table ID By Table Name
 added by ->Harwinder */
        static X_VA143_JobWorkInOutLine() { Table_ID = Get_Table_ID(Table_Name); model = new KeyNamePair(Table_ID, Table_Name); }/** Serial Version No */
        static long serialVersionUID = 28055936439860L;/** Last Updated Timestamp 3/18/2026 10:48:43 AM */
        public static long updatedMS = 1773811123071L;/** AD_Table_ID=1001312 */
        public static int Table_ID; // =1001312;
        /** TableName=VA143_JobWorkInOutLine */
        public static String Table_Name = "VA143_JobWorkInOutLine";
        protected static KeyNamePair model; protected Decimal accessLevel = new Decimal(3);/** AccessLevel
@return 3 - Client - Org 
*/
        protected override int Get_AccessLevel() { return Convert.ToInt32(accessLevel.ToString()); }/** Load Meta Data
@param ctx context
@return PO Info
*/
        protected override POInfo InitPO(Context ctx) { POInfo poi = POInfo.GetPOInfo(ctx, Table_ID); return poi; }/** Load Meta Data
@param ctx context
@return PO Info
*/
        protected override POInfo InitPO(Ctx ctx) { POInfo poi = POInfo.GetPOInfo(ctx, Table_ID); return poi; }/** Info
@return info
*/
        public override String ToString() { StringBuilder sb = new StringBuilder("X_VA143_JobWorkInOutLine[").Append(Get_ID()).Append("]"); return sb.ToString(); }/** Set Actual Cost.
@param ActualCost Actual Cost */
        public void SetActualCost(Decimal? ActualCost) { Set_Value("ActualCost", (Decimal?)ActualCost); }/** Get Actual Cost.
@return Actual Cost */
        public Decimal GetActualCost() { Object bd = Get_Value("ActualCost"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set Charge.
@param C_Charge_ID Additional document charges */
        public void SetC_Charge_ID(int C_Charge_ID)
        {
            if (C_Charge_ID <= 0) Set_Value("C_Charge_ID", null);
            else
                Set_Value("C_Charge_ID", C_Charge_ID);
        }/** Get Charge.
@return Additional document charges */
        public int GetC_Charge_ID() { Object ii = Get_Value("C_Charge_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Tax.
@param C_Tax_ID Tax identifier */
        public void SetC_Tax_ID(int C_Tax_ID)
        {
            if (C_Tax_ID <= 0) Set_Value("C_Tax_ID", null);
            else
                Set_Value("C_Tax_ID", C_Tax_ID);
        }/** Get Tax.
@return Tax identifier */
        public int GetC_Tax_ID() { Object ii = Get_Value("C_Tax_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set UOM.
@param C_UOM_ID Unit of Measure */
        public void SetC_UOM_ID(int C_UOM_ID)
        {
            if (C_UOM_ID <= 0) Set_Value("C_UOM_ID", null);
            else
                Set_Value("C_UOM_ID", C_UOM_ID);
        }/** Get UOM.
@return Unit of Measure */
        public int GetC_UOM_ID() { Object ii = Get_Value("C_UOM_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Description.
@param Description Optional short description of the record */
        public void SetDescription(String Description) { if (Description != null && Description.Length > 255) { log.Warning("Length > 255 - truncated"); Description = Description.Substring(0, 255); } Set_Value("Description", Description); }/** Get Description.
@return Optional short description of the record */
        public String GetDescription() { return (String)Get_Value("Description"); }/** Set Export.
@param Export_ID Export */
        public void SetExport_ID(String Export_ID) { if (Export_ID != null && Export_ID.Length > 50) { log.Warning("Length > 50 - truncated"); Export_ID = Export_ID.Substring(0, 50); } Set_Value("Export_ID", Export_ID); }/** Get Export.
@return Export */
        public String GetExport_ID() { return (String)Get_Value("Export_ID"); }/** Set Cost Calculated.
@param IsCostCalculated This checkbox will auto set "True", when the cost is calculated for the document. */
        public void SetIsCostCalculated(Boolean IsCostCalculated) { Set_Value("IsCostCalculated", IsCostCalculated); }/** Get Cost Calculated.
@return This checkbox will auto set "True", when the cost is calculated for the document. */
        public Boolean IsCostCalculated() { Object oo = Get_Value("IsCostCalculated"); if (oo != null) { if (oo.GetType() == typeof(bool)) return Convert.ToBoolean(oo); return "Y".Equals(oo); } return false; }/** Set Cost Immediately.
@param IsCostImmediate If selected, costs are calculated immediately on completion of the document. */
        public void SetIsCostImmediate(Boolean IsCostImmediate) { Set_Value("IsCostImmediate", IsCostImmediate); }/** Get Cost Immediately.
@return If selected, costs are calculated immediately on completion of the document. */
        public Boolean IsCostImmediate() { Object oo = Get_Value("IsCostImmediate"); if (oo != null) { if (oo.GetType() == typeof(bool)) return Convert.ToBoolean(oo); return "Y".Equals(oo); } return false; }/** Set Reversed Cost Calculated.
@param IsReversedCostCalculated This checkbox will auto set "True", when the impact of cost is reversed for the document if any. */
        public void SetIsReversedCostCalculated(Boolean IsReversedCostCalculated) { Set_Value("IsReversedCostCalculated", IsReversedCostCalculated); }/** Get Reversed Cost Calculated.
@return This checkbox will auto set "True", when the impact of cost is reversed for the document if any. */
        public Boolean IsReversedCostCalculated() { Object oo = Get_Value("IsReversedCostCalculated"); if (oo != null) { if (oo.GetType() == typeof(bool)) return Convert.ToBoolean(oo); return "Y".Equals(oo); } return false; }/** Set Line No.
@param Line Unique line for this document */
        public void SetLine(int Line) { Set_Value("Line", Line); }/** Get Line No.
@return Unique line for this document */
        public int GetLine() { Object ii = Get_Value("Line"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Attribute Set Instance.
@param M_AttributeSetInstance_ID Product Attribute Set Instance */
        public void SetM_AttributeSetInstance_ID(int M_AttributeSetInstance_ID)
        {
            if (M_AttributeSetInstance_ID <= 0) Set_Value("M_AttributeSetInstance_ID", null);
            else
                Set_Value("M_AttributeSetInstance_ID", M_AttributeSetInstance_ID);
        }/** Get Attribute Set Instance.
@return Product Attribute Set Instance */
        public int GetM_AttributeSetInstance_ID() { Object ii = Get_Value("M_AttributeSetInstance_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Locator.
@param M_Locator_ID Warehouse Locator */
        public void SetM_Locator_ID(int M_Locator_ID)
        {
            if (M_Locator_ID <= 0) Set_Value("M_Locator_ID", null);
            else
                Set_Value("M_Locator_ID", M_Locator_ID);
        }/** Get Locator.
@return Warehouse Locator */
        public int GetM_Locator_ID() { Object ii = Get_Value("M_Locator_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Product.
@param M_Product_ID Product, Service, Item */
        public void SetM_Product_ID(int M_Product_ID)
        {
            if (M_Product_ID <= 0) Set_Value("M_Product_ID", null);
            else
                Set_Value("M_Product_ID", M_Product_ID);
        }/** Get Product.
@return Product, Service, Item */
        public int GetM_Product_ID() { Object ii = Get_Value("M_Product_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Get Record ID/ColumnName
@return ID/ColumnName pair */
        public KeyNamePair GetKeyNamePair() { return new KeyNamePair(Get_ID(), GetM_Product_ID().ToString()); }/** Set Movement Quantity.
@param MovementQty Quantity of a product moved. */
        public void SetMovementQty(Decimal? MovementQty) { Set_Value("MovementQty", (Decimal?)MovementQty); }/** Get Movement Quantity.
@return Quantity of a product moved. */
        public Decimal GetMovementQty() { Object bd = Get_Value("MovementQty"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set Price.
@param Price Price */
        public void SetPrice(Decimal? Price) { Set_Value("Price", (Decimal?)Price); }/** Get Price.
@return Price */
        public Decimal GetPrice() { Object bd = Get_Value("Price"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set Processed.
@param Processed The document has been processed */
        public void SetProcessed(Boolean Processed) { Set_Value("Processed", Processed); }/** Get Processed.
@return The document has been processed */
        public Boolean IsProcessed() { Object oo = Get_Value("Processed"); if (oo != null) { if (oo.GetType() == typeof(bool)) return Convert.ToBoolean(oo); return "Y".Equals(oo); } return false; }/** Set Quantity.
@param QtyEntered The Quantity Entered is based on the selected UOM */
        public void SetQtyEntered(Decimal? QtyEntered) { Set_Value("QtyEntered", (Decimal?)QtyEntered); }/** Get Quantity.
@return The Quantity Entered is based on the selected UOM */
        public Decimal GetQtyEntered() { Object bd = Get_Value("QtyEntered"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }
        /** ReversalDoc_ID AD_Reference_ID=1000647 */
        public static int REVERSALDOC_ID_AD_Reference_ID = 1000647;/** Set Reversal Document.
@param ReversalDoc_ID Reference of its original document */
        public void SetReversalDoc_ID(int ReversalDoc_ID)
        {
            if (ReversalDoc_ID <= 0) Set_Value("ReversalDoc_ID", null);
            else
                Set_Value("ReversalDoc_ID", ReversalDoc_ID);
        }/** Get Reversal Document.
@return Reference of its original document */
        public int GetReversalDoc_ID() { Object ii = Get_Value("ReversalDoc_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Attribute.
@param VA143_AttributeTab Attribute */
        public void SetVA143_AttributeTab(String VA143_AttributeTab) { if (VA143_AttributeTab != null && VA143_AttributeTab.Length > 1) { log.Warning("Length > 1 - truncated"); VA143_AttributeTab = VA143_AttributeTab.Substring(0, 1); } Set_Value("VA143_AttributeTab", VA143_AttributeTab); }/** Get Attribute.
@return Attribute */
        public String GetVA143_AttributeTab() { return (String)Get_Value("VA143_AttributeTab"); }/** Set Cost Variance.
@param VA143_CostVariance Cost Variance */
        public void SetVA143_CostVariance(Decimal? VA143_CostVariance) { Set_Value("VA143_CostVariance", (Decimal?)VA143_CostVariance); }/** Get Cost Variance.
@return Cost Variance */
        public Decimal GetVA143_CostVariance() { Object bd = Get_Value("VA143_CostVariance"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set VA143_JobWorkInOut_ID.
@param VA143_JobWorkInOut_ID VA143_JobWorkInOut_ID */
        public void SetVA143_JobWorkInOut_ID(int VA143_JobWorkInOut_ID) { if (VA143_JobWorkInOut_ID < 1) throw new ArgumentException("VA143_JobWorkInOut_ID is mandatory."); Set_ValueNoCheck("VA143_JobWorkInOut_ID", VA143_JobWorkInOut_ID); }/** Get VA143_JobWorkInOut_ID.
@return VA143_JobWorkInOut_ID */
        public int GetVA143_JobWorkInOut_ID() { Object ii = Get_Value("VA143_JobWorkInOut_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set VA143_JobWorkInOutLine_GUID.
@param VA143_JobWorkInOutLine_GUID VA143_JobWorkInOutLine_GUID */
        public void SetVA143_JobWorkInOutLine_GUID(String VA143_JobWorkInOutLine_GUID) { if (VA143_JobWorkInOutLine_GUID != null && VA143_JobWorkInOutLine_GUID.Length > 500) { log.Warning("Length > 500 - truncated"); VA143_JobWorkInOutLine_GUID = VA143_JobWorkInOutLine_GUID.Substring(0, 500); } Set_Value("VA143_JobWorkInOutLine_GUID", VA143_JobWorkInOutLine_GUID); }/** Get VA143_JobWorkInOutLine_GUID.
@return VA143_JobWorkInOutLine_GUID */
        public String GetVA143_JobWorkInOutLine_GUID() { return (String)Get_Value("VA143_JobWorkInOutLine_GUID"); }/** Set VA143_JobWorkInOutLine_ID.
@param VA143_JobWorkInOutLine_ID VA143_JobWorkInOutLine_ID */
        public void SetVA143_JobWorkInOutLine_ID(int VA143_JobWorkInOutLine_ID) { if (VA143_JobWorkInOutLine_ID < 1) throw new ArgumentException("VA143_JobWorkInOutLine_ID is mandatory."); Set_ValueNoCheck("VA143_JobWorkInOutLine_ID", VA143_JobWorkInOutLine_ID); }/** Get VA143_JobWorkInOutLine_ID.
@return VA143_JobWorkInOutLine_ID */
        public int GetVA143_JobWorkInOutLine_ID() { Object ii = Get_Value("VA143_JobWorkInOutLine_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Job Work Order Line.
@param VA143_JobWorkOrderLine_ID Job Work Order Line */
        public void SetVA143_JobWorkOrderLine_ID(int VA143_JobWorkOrderLine_ID)
        {
            if (VA143_JobWorkOrderLine_ID <= 0) Set_Value("VA143_JobWorkOrderLine_ID", null);
            else
                Set_Value("VA143_JobWorkOrderLine_ID", VA143_JobWorkOrderLine_ID);
        }/** Get Job Work Order Line.
@return Job Work Order Line */
        public int GetVA143_JobWorkOrderLine_ID() { Object ii = Get_Value("VA143_JobWorkOrderLine_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Components.
@param VA143_JWComponentLine_ID Components */
        public void SetVA143_JWComponentLine_ID(int VA143_JWComponentLine_ID)
        {
            if (VA143_JWComponentLine_ID <= 0) Set_Value("VA143_JWComponentLine_ID", null);
            else
                Set_Value("VA143_JWComponentLine_ID", VA143_JWComponentLine_ID);
        }/** Get Components.
@return Components */
        public int GetVA143_JWComponentLine_ID() { Object ii = Get_Value("VA143_JWComponentLine_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Label.
@param VA143_Label Label */
        public void SetVA143_Label(Object VA143_Label) { Set_Value("VA143_Label", VA143_Label); }/** Get Label.
@return Label */
        public Object GetVA143_Label() { return Get_Value("VA143_Label"); }/** Set Transaction Cost.
@param VA143_TrxCost Transaction Cost */
        public void SetVA143_TrxCost(Decimal? VA143_TrxCost) { Set_Value("VA143_TrxCost", (Decimal?)VA143_TrxCost); }/** Get Transaction Cost.
@return Transaction Cost */
        public Decimal GetVA143_TrxCost() { Object bd = Get_Value("VA143_TrxCost"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set Standard Costing.
@param VAS_IsStandardCosting Standard Costing */
        public void SetVAS_IsStandardCosting(Boolean VAS_IsStandardCosting) { Set_Value("VAS_IsStandardCosting", VAS_IsStandardCosting); }/** Get Standard Costing.
@return Standard Costing */
        public Boolean IsVAS_IsStandardCosting() { Object oo = Get_Value("VAS_IsStandardCosting"); if (oo != null) { if (oo.GetType() == typeof(bool)) return Convert.ToBoolean(oo); return "Y".Equals(oo); } return false; }
    }
}