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
    using System.Data;/** Generated Model for VA143_JWComponentLine
 *  @author Raghu (Updated) 
 *  @version Vienna Framework 1.1.1 - $Id$ */
    public class X_VA143_JWComponentLine : PO
    {
        public X_VA143_JWComponentLine(Context ctx, int VA143_JWComponentLine_ID, Trx trxName) : base(ctx, VA143_JWComponentLine_ID, trxName)
        {/** if (VA143_JWComponentLine_ID == 0){SetVA143_JobWorkOrderLine_ID (0);SetVA143_JWComponentLine_GUID (null);SetVA143_JWComponentLine_ID (0);} */
        }
        public X_VA143_JWComponentLine(Ctx ctx, int VA143_JWComponentLine_ID, Trx trxName) : base(ctx, VA143_JWComponentLine_ID, trxName)
        {/** if (VA143_JWComponentLine_ID == 0){SetVA143_JobWorkOrderLine_ID (0);SetVA143_JWComponentLine_GUID (null);SetVA143_JWComponentLine_ID (0);} */
        }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_VA143_JWComponentLine(Context ctx, DataRow rs, Trx trxName) : base(ctx, rs, trxName) { }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_VA143_JWComponentLine(Ctx ctx, DataRow rs, Trx trxName) : base(ctx, rs, trxName) { }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_VA143_JWComponentLine(Ctx ctx, IDataReader dr, Trx trxName) : base(ctx, dr, trxName) { }/** Static Constructor 
 Set Table ID By Table Name
 added by ->Harwinder */
        static X_VA143_JWComponentLine() { Table_ID = Get_Table_ID(Table_Name); model = new KeyNamePair(Table_ID, Table_Name); }/** Serial Version No */
        static long serialVersionUID = 28055270735882L;/** Last Updated Timestamp 3/10/2026 5:53:39 PM */
        public static long updatedMS = 1773145419093L;/** AD_Table_ID=1001309 */
        public static int Table_ID; // =1001309;
        /** TableName=VA143_JWComponentLine */
        public static String Table_Name = "VA143_JWComponentLine";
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
        public override String ToString() { StringBuilder sb = new StringBuilder("X_VA143_JWComponentLine[").Append(Get_ID()).Append("]"); return sb.ToString(); }/** Set UOM.
@param C_UOM_ID Unit of Measure */
        public void SetC_UOM_ID(int C_UOM_ID)
        {
            if (C_UOM_ID <= 0) Set_Value("C_UOM_ID", null);
            else
                Set_Value("C_UOM_ID", C_UOM_ID);
        }/** Get UOM.
@return Unit of Measure */
        public int GetC_UOM_ID() { Object ii = Get_Value("C_UOM_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Current Cost.
@param CurrentCostPrice The currently used cost price */
        public void SetCurrentCostPrice(Decimal? CurrentCostPrice) { Set_Value("CurrentCostPrice", (Decimal?)CurrentCostPrice); }/** Get Current Cost.
@return The currently used cost price */
        public Decimal GetCurrentCostPrice() { Object bd = Get_Value("CurrentCostPrice"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set Description.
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
        public int GetLine() { Object ii = Get_Value("Line"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Product.
@param M_Product_ID Product, Service, Item */
        public void SetM_Product_ID(int M_Product_ID)
        {
            if (M_Product_ID <= 0) Set_Value("M_Product_ID", null);
            else
                Set_Value("M_Product_ID", M_Product_ID);
        }/** Get Product.
@return Product, Service, Item */
        public int GetM_Product_ID() { Object ii = Get_Value("M_Product_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Processed.
@param Processed The document has been processed */
        public void SetProcessed(Boolean Processed) { Set_Value("Processed", Processed); }/** Get Processed.
@return The document has been processed */
        public Boolean IsProcessed() { Object oo = Get_Value("Processed"); if (oo != null) { if (oo.GetType() == typeof(bool)) return Convert.ToBoolean(oo); return "Y".Equals(oo); } return false; }/** Set Quantity.
@param Qty Quantity */
        public void SetQty(Decimal? Qty) { Set_Value("Qty", (Decimal?)Qty); }/** Get Quantity.
@return Quantity */
        public Decimal GetQty() { Object bd = Get_Value("Qty"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set Component Quantity.
@param VA143_ComponentQty Component Quantity */
        public void SetVA143_ComponentQty(Decimal? VA143_ComponentQty) { Set_Value("VA143_ComponentQty", (Decimal?)VA143_ComponentQty); }/** Get Component Quantity.
@return Component Quantity */
        public Decimal GetVA143_ComponentQty() { Object bd = Get_Value("VA143_ComponentQty"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set Converted Quantity.
@param VA143_ConvertedQty Converted Quantity */
        public void SetVA143_ConvertedQty(Decimal? VA143_ConvertedQty) { Set_Value("VA143_ConvertedQty", (Decimal?)VA143_ConvertedQty); }/** Get Converted Quantity.
@return Converted Quantity */
        public Decimal GetVA143_ConvertedQty() { Object bd = Get_Value("VA143_ConvertedQty"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set VA143_JobWorkOrderLine_ID.
@param VA143_JobWorkOrderLine_ID VA143_JobWorkOrderLine_ID */
        public void SetVA143_JobWorkOrderLine_ID(int VA143_JobWorkOrderLine_ID) { if (VA143_JobWorkOrderLine_ID < 1) throw new ArgumentException("VA143_JobWorkOrderLine_ID is mandatory."); Set_ValueNoCheck("VA143_JobWorkOrderLine_ID", VA143_JobWorkOrderLine_ID); }/** Get VA143_JobWorkOrderLine_ID.
@return VA143_JobWorkOrderLine_ID */
        public int GetVA143_JobWorkOrderLine_ID() { Object ii = Get_Value("VA143_JobWorkOrderLine_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set VA143_JWComponentLine_GUID.
@param VA143_JWComponentLine_GUID VA143_JWComponentLine_GUID */
        public void SetVA143_JWComponentLine_GUID(String VA143_JWComponentLine_GUID) { if (VA143_JWComponentLine_GUID == null) throw new ArgumentException("VA143_JWComponentLine_GUID is mandatory."); if (VA143_JWComponentLine_GUID.Length > 500) { log.Warning("Length > 500 - truncated"); VA143_JWComponentLine_GUID = VA143_JWComponentLine_GUID.Substring(0, 500); } Set_Value("VA143_JWComponentLine_GUID", VA143_JWComponentLine_GUID); }/** Get VA143_JWComponentLine_GUID.
@return VA143_JWComponentLine_GUID */
        public String GetVA143_JWComponentLine_GUID() { return (String)Get_Value("VA143_JWComponentLine_GUID"); }/** Set VA143_JWComponentLine_ID.
@param VA143_JWComponentLine_ID VA143_JWComponentLine_ID */
        public void SetVA143_JWComponentLine_ID(int VA143_JWComponentLine_ID) { if (VA143_JWComponentLine_ID < 1) throw new ArgumentException("VA143_JWComponentLine_ID is mandatory."); Set_ValueNoCheck("VA143_JWComponentLine_ID", VA143_JWComponentLine_ID); }/** Get VA143_JWComponentLine_ID.
@return VA143_JWComponentLine_ID */
        public int GetVA143_JWComponentLine_ID() { Object ii = Get_Value("VA143_JWComponentLine_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Label.
@param VA143_Label Label */
        public void SetVA143_Label(Object VA143_Label) { Set_Value("VA143_Label", VA143_Label); }/** Get Label.
@return Label */
        public Object GetVA143_Label() { return Get_Value("VA143_Label"); }
    }
}