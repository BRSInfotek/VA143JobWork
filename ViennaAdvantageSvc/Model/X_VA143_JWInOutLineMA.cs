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
    using System.Data;/** Generated Model for VA143_JWInOutLineMA
 *  @author Raghu (Updated) 
 *  @version Vienna Framework 1.1.1 - $Id$ */
    public class X_VA143_JWInOutLineMA : PO
    {
        public X_VA143_JWInOutLineMA(Context ctx, int VA143_JWInOutLineMA_ID, Trx trxName) : base(ctx, VA143_JWInOutLineMA_ID, trxName)
        {/** if (VA143_JWInOutLineMA_ID == 0){SetVA143_JobWorkInOutLine_ID (0);SetVA143_JWInOutLineMA_ID (0);} */
        }
        public X_VA143_JWInOutLineMA(Ctx ctx, int VA143_JWInOutLineMA_ID, Trx trxName) : base(ctx, VA143_JWInOutLineMA_ID, trxName)
        {/** if (VA143_JWInOutLineMA_ID == 0){SetVA143_JobWorkInOutLine_ID (0);SetVA143_JWInOutLineMA_ID (0);} */
        }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_VA143_JWInOutLineMA(Context ctx, DataRow rs, Trx trxName) : base(ctx, rs, trxName) { }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_VA143_JWInOutLineMA(Ctx ctx, DataRow rs, Trx trxName) : base(ctx, rs, trxName) { }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_VA143_JWInOutLineMA(Ctx ctx, IDataReader dr, Trx trxName) : base(ctx, dr, trxName) { }/** Static Constructor 
 Set Table ID By Table Name
 added by ->Harwinder */
        static X_VA143_JWInOutLineMA() { Table_ID = Get_Table_ID(Table_Name); model = new KeyNamePair(Table_ID, Table_Name); }/** Serial Version No */
        static long serialVersionUID = 28055870268985L;/** Last Updated Timestamp 3/17/2026 4:25:52 PM */
        public static long updatedMS = 1773744952196L;/** AD_Table_ID=1001313 */
        public static int Table_ID; // =1001313;
        /** TableName=VA143_JWInOutLineMA */
        public static String Table_Name = "VA143_JWInOutLineMA";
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
        public override String ToString() { StringBuilder sb = new StringBuilder("X_VA143_JWInOutLineMA[").Append(Get_ID()).Append("]"); return sb.ToString(); }/** Set Export.
@param Export_ID Export */
        public void SetExport_ID(String Export_ID) { if (Export_ID != null && Export_ID.Length > 50) { log.Warning("Length > 50 - truncated"); Export_ID = Export_ID.Substring(0, 50); } Set_Value("Export_ID", Export_ID); }/** Get Export.
@return Export */
        public String GetExport_ID() { return (String)Get_Value("Export_ID"); }/** Set Attribute Set Instance.
@param M_AttributeSetInstance_ID Product Attribute Set Instance */
        public void SetM_AttributeSetInstance_ID(int M_AttributeSetInstance_ID)
        {
            if (M_AttributeSetInstance_ID <= 0) Set_Value("M_AttributeSetInstance_ID", null);
            else
                Set_Value("M_AttributeSetInstance_ID", M_AttributeSetInstance_ID);
        }/** Get Attribute Set Instance.
@return Product Attribute Set Instance */
        public int GetM_AttributeSetInstance_ID() { Object ii = Get_Value("M_AttributeSetInstance_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Inventory Transaction.
@param M_Transaction_ID Inventory Transaction */
        public void SetM_Transaction_ID(int M_Transaction_ID)
        {
            if (M_Transaction_ID <= 0) Set_Value("M_Transaction_ID", null);
            else
                Set_Value("M_Transaction_ID", M_Transaction_ID);
        }/** Get Inventory Transaction.
@return Inventory Transaction */
        public int GetM_Transaction_ID() { Object ii = Get_Value("M_Transaction_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Material Policy Date.
@param MMPolicyDate Time used for LIFO and FIFO Material Policy */
        public void SetMMPolicyDate(DateTime? MMPolicyDate) { Set_Value("MMPolicyDate", (DateTime?)MMPolicyDate); }/** Get Material Policy Date.
@return Time used for LIFO and FIFO Material Policy */
        public DateTime? GetMMPolicyDate() { return (DateTime?)Get_Value("MMPolicyDate"); }/** Set Movement Quantity.
@param MovementQty Quantity of a product moved. */
        public void SetMovementQty(Decimal? MovementQty) { Set_Value("MovementQty", (Decimal?)MovementQty); }/** Get Movement Quantity.
@return Quantity of a product moved. */
        public Decimal GetMovementQty() { Object bd = Get_Value("MovementQty"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set VA143_JobWorkInOutLine_ID.
@param VA143_JobWorkInOutLine_ID VA143_JobWorkInOutLine_ID */
        public void SetVA143_JobWorkInOutLine_ID(int VA143_JobWorkInOutLine_ID) { if (VA143_JobWorkInOutLine_ID < 1) throw new ArgumentException("VA143_JobWorkInOutLine_ID is mandatory."); Set_ValueNoCheck("VA143_JobWorkInOutLine_ID", VA143_JobWorkInOutLine_ID); }/** Get VA143_JobWorkInOutLine_ID.
@return VA143_JobWorkInOutLine_ID */
        public int GetVA143_JobWorkInOutLine_ID() { Object ii = Get_Value("VA143_JobWorkInOutLine_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set VA143_JWInOutLineMA_GUID.
@param VA143_JWInOutLineMA_GUID VA143_JWInOutLineMA_GUID */
        public void SetVA143_JWInOutLineMA_GUID(String VA143_JWInOutLineMA_GUID) { if (VA143_JWInOutLineMA_GUID != null && VA143_JWInOutLineMA_GUID.Length > 500) { log.Warning("Length > 500 - truncated"); VA143_JWInOutLineMA_GUID = VA143_JWInOutLineMA_GUID.Substring(0, 500); } Set_Value("VA143_JWInOutLineMA_GUID", VA143_JWInOutLineMA_GUID); }/** Get VA143_JWInOutLineMA_GUID.
@return VA143_JWInOutLineMA_GUID */
        public String GetVA143_JWInOutLineMA_GUID() { return (String)Get_Value("VA143_JWInOutLineMA_GUID"); }/** Set VA143_JWInOutLineMA_ID.
@param VA143_JWInOutLineMA_ID VA143_JWInOutLineMA_ID */
        public void SetVA143_JWInOutLineMA_ID(int VA143_JWInOutLineMA_ID) { if (VA143_JWInOutLineMA_ID < 1) throw new ArgumentException("VA143_JWInOutLineMA_ID is mandatory."); Set_ValueNoCheck("VA143_JWInOutLineMA_ID", VA143_JWInOutLineMA_ID); }/** Get VA143_JWInOutLineMA_ID.
@return VA143_JWInOutLineMA_ID */
        public int GetVA143_JWInOutLineMA_ID() { Object ii = Get_Value("VA143_JWInOutLineMA_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Label.
@param VA143_Label Label */
        public void SetVA143_Label(Object VA143_Label) { Set_Value("VA143_Label", VA143_Label); }/** Get Label.
@return Label */
        public Object GetVA143_Label() { return Get_Value("VA143_Label"); }/** Set Transaction Cost.
@param VA143_TrxCost Transaction Cost */
        public void SetVA143_TrxCost(Decimal? VA143_TrxCost) { Set_Value("VA143_TrxCost", (Decimal?)VA143_TrxCost); }/** Get Transaction Cost.
@return Transaction Cost */
        public Decimal GetVA143_TrxCost() { Object bd = Get_Value("VA143_TrxCost"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }
    }
}