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
    using System.Data;/** Generated Model for VA143_JobWorkOrderLine
 *  @author Raghu (Updated) 
 *  @version Vienna Framework 1.1.1 - $Id$ */
    public class X_VA143_JobWorkOrderLine : PO
    {
        public X_VA143_JobWorkOrderLine(Context ctx, int VA143_JobWorkOrderLine_ID, Trx trxName) : base(ctx, VA143_JobWorkOrderLine_ID, trxName)
        {/** if (VA143_JobWorkOrderLine_ID == 0){SetVA143_JobWorkOrder_ID (0);SetVA143_JobWorkOrderLine_ID (0);} */
        }
        public X_VA143_JobWorkOrderLine(Ctx ctx, int VA143_JobWorkOrderLine_ID, Trx trxName) : base(ctx, VA143_JobWorkOrderLine_ID, trxName)
        {/** if (VA143_JobWorkOrderLine_ID == 0){SetVA143_JobWorkOrder_ID (0);SetVA143_JobWorkOrderLine_ID (0);} */
        }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_VA143_JobWorkOrderLine(Context ctx, DataRow rs, Trx trxName) : base(ctx, rs, trxName) { }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_VA143_JobWorkOrderLine(Ctx ctx, DataRow rs, Trx trxName) : base(ctx, rs, trxName) { }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_VA143_JobWorkOrderLine(Ctx ctx, IDataReader dr, Trx trxName) : base(ctx, dr, trxName) { }/** Static Constructor 
 Set Table ID By Table Name
 added by ->Harwinder */
        static X_VA143_JobWorkOrderLine() { Table_ID = Get_Table_ID(Table_Name); model = new KeyNamePair(Table_ID, Table_Name); }/** Serial Version No */
        static long serialVersionUID = 28056059829246L;/** Last Updated Timestamp 3/19/2026 9:05:12 PM */
        public static long updatedMS = 1773934512457L;/** AD_Table_ID=1001308 */
        public static int Table_ID; // =1001308;
        /** TableName=VA143_JobWorkOrderLine */
        public static String Table_Name = "VA143_JobWorkOrderLine";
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
        public override String ToString() { StringBuilder sb = new StringBuilder("X_VA143_JobWorkOrderLine[").Append(Get_ID()).Append("]"); return sb.ToString(); }/** Set Charge.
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
        public void SetDescription(String Description) { Set_Value("Description", Description); }/** Get Description.
@return Optional short description of the record */
        public String GetDescription() { return (String)Get_Value("Description"); }/** Set Export.
@param Export_ID Export */
        public void SetExport_ID(String Export_ID) { if (Export_ID != null && Export_ID.Length > 50) { log.Warning("Length > 50 - truncated"); Export_ID = Export_ID.Substring(0, 50); } Set_Value("Export_ID", Export_ID); }/** Get Export.
@return Export */
        public String GetExport_ID() { return (String)Get_Value("Export_ID"); }/** Set Line No.
@param Line Unique line for this document */
        public void SetLine(int Line) { Set_Value("Line", Line); }/** Get Line No.
@return Unique line for this document */
        public int GetLine() { Object ii = Get_Value("Line"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Get Record ID/ColumnName
@return ID/ColumnName pair */
        public KeyNamePair GetKeyNamePair() { return new KeyNamePair(Get_ID(), GetLine().ToString()); }/** Set Line Amount.
@param LineNetAmt Line Extended Amount (Quantity * Actual Price) without Freight and Charges */
        public void SetLineNetAmt(Decimal? LineNetAmt) { Set_Value("LineNetAmt", (Decimal?)LineNetAmt); }/** Get Line Amount.
@return Line Extended Amount (Quantity * Actual Price) without Freight and Charges */
        public Decimal GetLineNetAmt() { Object bd = Get_Value("LineNetAmt"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set Attribute Set Instance.
@param M_AttributeSetInstance_ID Product Attribute Set Instance */
        public void SetM_AttributeSetInstance_ID(int M_AttributeSetInstance_ID)
        {
            if (M_AttributeSetInstance_ID <= 0) Set_Value("M_AttributeSetInstance_ID", null);
            else
                Set_Value("M_AttributeSetInstance_ID", M_AttributeSetInstance_ID);
        }/** Get Attribute Set Instance.
@return Product Attribute Set Instance */
        public int GetM_AttributeSetInstance_ID() { Object ii = Get_Value("M_AttributeSetInstance_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set BOM.
@param M_BOM_ID Bill of Material */
        public void SetM_BOM_ID(int M_BOM_ID)
        {
            if (M_BOM_ID <= 0) Set_Value("M_BOM_ID", null);
            else
                Set_Value("M_BOM_ID", M_BOM_ID);
        }/** Get BOM.
@return Bill of Material */
        public int GetM_BOM_ID() { Object ii = Get_Value("M_BOM_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set BOM Line.
@param M_Product_BOM_ID BOM Line */
        public void SetM_Product_BOM_ID(int M_Product_BOM_ID)
        {
            if (M_Product_BOM_ID <= 0) Set_Value("M_Product_BOM_ID", null);
            else
                Set_Value("M_Product_BOM_ID", M_Product_BOM_ID);
        }/** Get BOM Line.
@return BOM Line */
        public int GetM_Product_BOM_ID() { Object ii = Get_Value("M_Product_BOM_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Product.
@param M_Product_ID Product, Service, Item */
        public void SetM_Product_ID(int M_Product_ID)
        {
            if (M_Product_ID <= 0) Set_Value("M_Product_ID", null);
            else
                Set_Value("M_Product_ID", M_Product_ID);
        }/** Get Product.
@return Product, Service, Item */
        public int GetM_Product_ID() { Object ii = Get_Value("M_Product_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Price.
@param Price Price */
        public void SetPrice(Decimal? Price) { Set_Value("Price", (Decimal?)Price); }/** Get Price.
@return Price */
        public Decimal GetPrice() { Object bd = Get_Value("Price"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set Price.
@param PriceEntered Price Entered - the price based on the selected/base UoM */
        public void SetPriceEntered(Decimal? PriceEntered) { Set_Value("PriceEntered", (Decimal?)PriceEntered); }/** Get Price.
@return Price Entered - the price based on the selected/base UoM */
        public Decimal GetPriceEntered() { Object bd = Get_Value("PriceEntered"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set Processed.
@param Processed The document has been processed */
        public void SetProcessed(Boolean Processed) { Set_Value("Processed", Processed); }/** Get Processed.
@return The document has been processed */
        public Boolean IsProcessed() { Object oo = Get_Value("Processed"); if (oo != null) { if (oo.GetType() == typeof(bool)) return Convert.ToBoolean(oo); return "Y".Equals(oo); } return false; }/** Set Quantity.
@param Qty Quantity */
        public void SetQty(Decimal? Qty) { Set_Value("Qty", (Decimal?)Qty); }/** Get Quantity.
@return Quantity */
        public Decimal GetQty() { Object bd = Get_Value("Qty"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set Quantity.
@param QtyEntered The Quantity Entered is based on the selected UOM */
        public void SetQtyEntered(Decimal? QtyEntered) { Set_Value("QtyEntered", (Decimal?)QtyEntered); }/** Get Quantity.
@return The Quantity Entered is based on the selected UOM */
        public Decimal GetQtyEntered() { Object bd = Get_Value("QtyEntered"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set Tax Amount.
@param TaxAmt Tax Amount for a document */
        public void SetTaxAmt(Decimal? TaxAmt) { Set_Value("TaxAmt", (Decimal?)TaxAmt); }/** Get Tax Amount.
@return Tax Amount for a document */
        public Decimal GetTaxAmt() { Object bd = Get_Value("TaxAmt"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set Components.
@param VA143_ComponentsTab Components */
        public void SetVA143_ComponentsTab(String VA143_ComponentsTab) { if (VA143_ComponentsTab != null && VA143_ComponentsTab.Length > 1) { log.Warning("Length > 1 - truncated"); VA143_ComponentsTab = VA143_ComponentsTab.Substring(0, 1); } Set_Value("VA143_ComponentsTab", VA143_ComponentsTab); }/** Get Components.
@return Components */
        public String GetVA143_ComponentsTab() { return (String)Get_Value("VA143_ComponentsTab"); }/** Set VA143_JobWorkOrder_ID.
@param VA143_JobWorkOrder_ID VA143_JobWorkOrder_ID */
        public void SetVA143_JobWorkOrder_ID(int VA143_JobWorkOrder_ID) { if (VA143_JobWorkOrder_ID < 1) throw new ArgumentException("VA143_JobWorkOrder_ID is mandatory."); Set_ValueNoCheck("VA143_JobWorkOrder_ID", VA143_JobWorkOrder_ID); }/** Get VA143_JobWorkOrder_ID.
@return VA143_JobWorkOrder_ID */
        public int GetVA143_JobWorkOrder_ID() { Object ii = Get_Value("VA143_JobWorkOrder_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set VA143_JobWorkOrderLine_GUID.
@param VA143_JobWorkOrderLine_GUID VA143_JobWorkOrderLine_GUID */
        public void SetVA143_JobWorkOrderLine_GUID(String VA143_JobWorkOrderLine_GUID) { if (VA143_JobWorkOrderLine_GUID != null && VA143_JobWorkOrderLine_GUID.Length > 500) { log.Warning("Length > 500 - truncated"); VA143_JobWorkOrderLine_GUID = VA143_JobWorkOrderLine_GUID.Substring(0, 500); } Set_Value("VA143_JobWorkOrderLine_GUID", VA143_JobWorkOrderLine_GUID); }/** Get VA143_JobWorkOrderLine_GUID.
@return VA143_JobWorkOrderLine_GUID */
        public String GetVA143_JobWorkOrderLine_GUID() { return (String)Get_Value("VA143_JobWorkOrderLine_GUID"); }/** Set VA143_JobWorkOrderLine_ID.
@param VA143_JobWorkOrderLine_ID VA143_JobWorkOrderLine_ID */
        public void SetVA143_JobWorkOrderLine_ID(int VA143_JobWorkOrderLine_ID) { if (VA143_JobWorkOrderLine_ID < 1) throw new ArgumentException("VA143_JobWorkOrderLine_ID is mandatory."); Set_ValueNoCheck("VA143_JobWorkOrderLine_ID", VA143_JobWorkOrderLine_ID); }/** Get VA143_JobWorkOrderLine_ID.
@return VA143_JobWorkOrderLine_ID */
        public int GetVA143_JobWorkOrderLine_ID() { Object ii = Get_Value("VA143_JobWorkOrderLine_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Job Work Requisition Line.
@param VA143_JobWorkRequisitionLine_ID Job Work Requisition Line */
        public void SetVA143_JobWorkRequisitionLine_ID(int VA143_JobWorkRequisitionLine_ID)
        {
            if (VA143_JobWorkRequisitionLine_ID <= 0) Set_Value("VA143_JobWorkRequisitionLine_ID", null);
            else
                Set_Value("VA143_JobWorkRequisitionLine_ID", VA143_JobWorkRequisitionLine_ID);
        }/** Get Job Work Requisition Line.
@return Job Work Requisition Line */
        public int GetVA143_JobWorkRequisitionLine_ID() { Object ii = Get_Value("VA143_JobWorkRequisitionLine_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Label.
@param VA143_Label Label */
        public void SetVA143_Label(Object VA143_Label) { Set_Value("VA143_Label", VA143_Label); }/** Get Label.
@return Label */
        public Object GetVA143_Label() { return Get_Value("VA143_Label"); }/** Set VA143_QtyConverted.
@param VA143_QtyConverted VA143_QtyConverted */
        public void SetVA143_QtyConverted(Decimal? VA143_QtyConverted) { Set_Value("VA143_QtyConverted", (Decimal?)VA143_QtyConverted); }/** Get VA143_QtyConverted.
@return VA143_QtyConverted */
        public Decimal GetVA143_QtyConverted() { Object bd = Get_Value("VA143_QtyConverted"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set Received Quantity.
@param VA143_ReceivedQty Received Quantity */
        public void SetVA143_ReceivedQty(Decimal? VA143_ReceivedQty) { Set_Value("VA143_ReceivedQty", (Decimal?)VA143_ReceivedQty); }/** Get Received Quantity.
@return Received Quantity */
        public Decimal GetVA143_ReceivedQty() { Object bd = Get_Value("VA143_ReceivedQty"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set VA143_TotalLineNetAmt.
@param VA143_TotalLineNetAmt VA143_TotalLineNetAmt */
        public void SetVA143_TotalLineNetAmt(Decimal? VA143_TotalLineNetAmt) { Set_Value("VA143_TotalLineNetAmt", (Decimal?)VA143_TotalLineNetAmt); }/** Get VA143_TotalLineNetAmt.
@return VA143_TotalLineNetAmt */
        public Decimal GetVA143_TotalLineNetAmt() { Object bd = Get_Value("VA143_TotalLineNetAmt"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }
    }
}