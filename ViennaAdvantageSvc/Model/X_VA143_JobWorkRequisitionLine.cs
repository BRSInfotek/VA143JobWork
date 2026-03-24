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
    using System.Data;/** Generated Model for VA143_JobWorkRequisitionLine
 *  @author Raghu (Updated) 
 *  @version Vienna Framework 1.1.1 - $Id$ */
    public class X_VA143_JobWorkRequisitionLine : PO
    {
        public X_VA143_JobWorkRequisitionLine(Context ctx, int VA143_JobWorkRequisitionLine_ID, Trx trxName) : base(ctx, VA143_JobWorkRequisitionLine_ID, trxName)
        {/** if (VA143_JobWorkRequisitionLine_ID == 0){SetVA143_JobWorkRequisition_ID (0);SetVA143_JobWorkRequisitionLine_GUID (null);SetVA143_JobWorkRequisitionLine_ID (0);} */
        }
        public X_VA143_JobWorkRequisitionLine(Ctx ctx, int VA143_JobWorkRequisitionLine_ID, Trx trxName) : base(ctx, VA143_JobWorkRequisitionLine_ID, trxName)
        {/** if (VA143_JobWorkRequisitionLine_ID == 0){SetVA143_JobWorkRequisition_ID (0);SetVA143_JobWorkRequisitionLine_GUID (null);SetVA143_JobWorkRequisitionLine_ID (0);} */
        }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_VA143_JobWorkRequisitionLine(Context ctx, DataRow rs, Trx trxName) : base(ctx, rs, trxName) { }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_VA143_JobWorkRequisitionLine(Ctx ctx, DataRow rs, Trx trxName) : base(ctx, rs, trxName) { }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_VA143_JobWorkRequisitionLine(Ctx ctx, IDataReader dr, Trx trxName) : base(ctx, dr, trxName) { }/** Static Constructor 
 Set Table ID By Table Name
 added by ->Harwinder */
        static X_VA143_JobWorkRequisitionLine() { Table_ID = Get_Table_ID(Table_Name); model = new KeyNamePair(Table_ID, Table_Name); }/** Serial Version No */
        static long serialVersionUID = 28054148963196L;/** Last Updated Timestamp 2/25/2026 6:17:26 PM */
        public static long updatedMS = 1772023646407L;/** AD_Table_ID=1001306 */
        public static int Table_ID; // =1001306;
        /** TableName=VA143_JobWorkRequisitionLine */
        public static String Table_Name = "VA143_JobWorkRequisitionLine";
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
        public override String ToString() { StringBuilder sb = new StringBuilder("X_VA143_JobWorkRequisitionLine[").Append(Get_ID()).Append("]"); return sb.ToString(); }
        /** C_BPartner_ID AD_Reference_ID=192 */
        public static int C_BPARTNER_ID_AD_Reference_ID = 192;/** Set Business Partner.
@param C_BPartner_ID Identifies a Customer/Prospect */
        public void SetC_BPartner_ID(int C_BPartner_ID)
        {
            if (C_BPartner_ID <= 0) Set_Value("C_BPartner_ID", null);
            else
                Set_Value("C_BPartner_ID", C_BPartner_ID);
        }/** Get Business Partner.
@return Identifies a Customer/Prospect */
        public int GetC_BPartner_ID() { Object ii = Get_Value("C_BPartner_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Location.
@param C_BPartner_Location_ID Identifies the address for this Account/Prospect. */
        public void SetC_BPartner_Location_ID(int C_BPartner_Location_ID)
        {
            if (C_BPartner_Location_ID <= 0) Set_Value("C_BPartner_Location_ID", null);
            else
                Set_Value("C_BPartner_Location_ID", C_BPartner_Location_ID);
        }/** Get Location.
@return Identifies the address for this Account/Prospect. */
        public int GetC_BPartner_Location_ID() { Object ii = Get_Value("C_BPartner_Location_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Charge.
@param C_Charge_ID Additional document charges */
        public void SetC_Charge_ID(int C_Charge_ID)
        {
            if (C_Charge_ID <= 0) Set_Value("C_Charge_ID", null);
            else
                Set_Value("C_Charge_ID", C_Charge_ID);
        }/** Get Charge.
@return Additional document charges */
        public int GetC_Charge_ID() { Object ii = Get_Value("C_Charge_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set UOM.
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
        public int GetLine() { Object ii = Get_Value("Line"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Line Amount.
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
@param PriceEntered Price Entered - the price based on the selected/base UoM */
        public void SetPriceEntered(Decimal? PriceEntered) { Set_Value("PriceEntered", (Decimal?)PriceEntered); }/** Get Price.
@return Price Entered - the price based on the selected/base UoM */
        public Decimal GetPriceEntered() { Object bd = Get_Value("PriceEntered"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set Quantity.
@param Qty Quantity */
        public void SetQty(Decimal? Qty) { Set_Value("Qty", (Decimal?)Qty); }/** Get Quantity.
@return Quantity */
        public Decimal GetQty() { Object bd = Get_Value("Qty"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set Unit Price.
@param UnitPrice Unit Price */
        public void SetUnitPrice(Decimal? UnitPrice) { Set_Value("UnitPrice", (Decimal?)UnitPrice); }/** Get Unit Price.
@return Unit Price */
        public Decimal GetUnitPrice() { Object bd = Get_Value("UnitPrice"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set VA143_JobWorkRequisition_ID.
@param VA143_JobWorkRequisition_ID VA143_JobWorkRequisition_ID */
        public void SetVA143_JobWorkRequisition_ID(int VA143_JobWorkRequisition_ID) { if (VA143_JobWorkRequisition_ID < 1) throw new ArgumentException("VA143_JobWorkRequisition_ID is mandatory."); Set_ValueNoCheck("VA143_JobWorkRequisition_ID", VA143_JobWorkRequisition_ID); }/** Get VA143_JobWorkRequisition_ID.
@return VA143_JobWorkRequisition_ID */
        public int GetVA143_JobWorkRequisition_ID() { Object ii = Get_Value("VA143_JobWorkRequisition_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set VA143_JobWorkRequisitionLine_GUID.
@param VA143_JobWorkRequisitionLine_GUID VA143_JobWorkRequisitionLine_GUID */
        public void SetVA143_JobWorkRequisitionLine_GUID(String VA143_JobWorkRequisitionLine_GUID) { if (VA143_JobWorkRequisitionLine_GUID == null) throw new ArgumentException("VA143_JobWorkRequisitionLine_GUID is mandatory."); if (VA143_JobWorkRequisitionLine_GUID.Length > 500) { log.Warning("Length > 500 - truncated"); VA143_JobWorkRequisitionLine_GUID = VA143_JobWorkRequisitionLine_GUID.Substring(0, 500); } Set_Value("VA143_JobWorkRequisitionLine_GUID", VA143_JobWorkRequisitionLine_GUID); }/** Get VA143_JobWorkRequisitionLine_GUID.
@return VA143_JobWorkRequisitionLine_GUID */
        public String GetVA143_JobWorkRequisitionLine_GUID() { return (String)Get_Value("VA143_JobWorkRequisitionLine_GUID"); }/** Set VA143_JobWorkRequisitionLine_ID.
@param VA143_JobWorkRequisitionLine_ID VA143_JobWorkRequisitionLine_ID */
        public void SetVA143_JobWorkRequisitionLine_ID(int VA143_JobWorkRequisitionLine_ID) { if (VA143_JobWorkRequisitionLine_ID < 1) throw new ArgumentException("VA143_JobWorkRequisitionLine_ID is mandatory."); Set_ValueNoCheck("VA143_JobWorkRequisitionLine_ID", VA143_JobWorkRequisitionLine_ID); }/** Get VA143_JobWorkRequisitionLine_ID.
@return VA143_JobWorkRequisitionLine_ID */
        public int GetVA143_JobWorkRequisitionLine_ID() { Object ii = Get_Value("VA143_JobWorkRequisitionLine_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }
    }
}