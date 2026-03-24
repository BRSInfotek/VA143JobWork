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
    using System.Data;/** Generated Model for VA143_JobWorkOrder
 *  @author Raghu (Updated) 
 *  @version Vienna Framework 1.1.1 - $Id$ */
    public class X_VA143_JobWorkOrder : PO
    {
        public X_VA143_JobWorkOrder(Context ctx, int VA143_JobWorkOrder_ID, Trx trxName) : base(ctx, VA143_JobWorkOrder_ID, trxName)
        {/** if (VA143_JobWorkOrder_ID == 0){SetVA143_JobWorkOrder_GUID (null);SetVA143_JobWorkOrder_ID (0);} */
        }
        public X_VA143_JobWorkOrder(Ctx ctx, int VA143_JobWorkOrder_ID, Trx trxName) : base(ctx, VA143_JobWorkOrder_ID, trxName)
        {/** if (VA143_JobWorkOrder_ID == 0){SetVA143_JobWorkOrder_GUID (null);SetVA143_JobWorkOrder_ID (0);} */
        }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_VA143_JobWorkOrder(Context ctx, DataRow rs, Trx trxName) : base(ctx, rs, trxName) { }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_VA143_JobWorkOrder(Ctx ctx, DataRow rs, Trx trxName) : base(ctx, rs, trxName) { }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_VA143_JobWorkOrder(Ctx ctx, IDataReader dr, Trx trxName) : base(ctx, dr, trxName) { }/** Static Constructor 
 Set Table ID By Table Name
 added by ->Harwinder */
        static X_VA143_JobWorkOrder() { Table_ID = Get_Table_ID(Table_Name); model = new KeyNamePair(Table_ID, Table_Name); }/** Serial Version No */
        static long serialVersionUID = 28055270591497L;/** Last Updated Timestamp 3/10/2026 5:51:14 PM */
        public static long updatedMS = 1773145274708L;/** AD_Table_ID=1001307 */
        public static int Table_ID; // =1001307;
        /** TableName=VA143_JobWorkOrder */
        public static String Table_Name = "VA143_JobWorkOrder";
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
        public override String ToString() { StringBuilder sb = new StringBuilder("X_VA143_JobWorkOrder[").Append(Get_ID()).Append("]"); return sb.ToString(); }/** Set User/Contact.
@param AD_User_ID User within the system - Internal or Customer/Prospect Contact. */
        public void SetAD_User_ID(int AD_User_ID)
        {
            if (AD_User_ID <= 0) Set_Value("AD_User_ID", null);
            else
                Set_Value("AD_User_ID", AD_User_ID);
        }/** Get User/Contact.
@return User within the system - Internal or Customer/Prospect Contact. */
        public int GetAD_User_ID() { Object ii = Get_Value("AD_User_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }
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
        public int GetC_BPartner_Location_ID() { Object ii = Get_Value("C_BPartner_Location_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Currency Rate Type.
@param C_ConversionType_ID Currency Conversion Rate Type */
        public void SetC_ConversionType_ID(int C_ConversionType_ID)
        {
            if (C_ConversionType_ID <= 0) Set_Value("C_ConversionType_ID", null);
            else
                Set_Value("C_ConversionType_ID", C_ConversionType_ID);
        }/** Get Currency Rate Type.
@return Currency Conversion Rate Type */
        public int GetC_ConversionType_ID() { Object ii = Get_Value("C_ConversionType_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Currency.
@param C_Currency_ID The Currency for this record */
        public void SetC_Currency_ID(int C_Currency_ID)
        {
            if (C_Currency_ID <= 0) Set_Value("C_Currency_ID", null);
            else
                Set_Value("C_Currency_ID", C_Currency_ID);
        }/** Get Currency.
@return The Currency for this record */
        public int GetC_Currency_ID() { Object ii = Get_Value("C_Currency_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Document Type.
@param C_DocType_ID Document type or rules */
        public void SetC_DocType_ID(int C_DocType_ID)
        {
            if (C_DocType_ID <= 0) Set_Value("C_DocType_ID", null);
            else
                Set_Value("C_DocType_ID", C_DocType_ID);
        }/** Get Document Type.
@return Document type or rules */
        public int GetC_DocType_ID() { Object ii = Get_Value("C_DocType_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Date Ordered.
@param DateOrdered Date of Order */
        public void SetDateOrdered(DateTime? DateOrdered) { Set_Value("DateOrdered", (DateTime?)DateOrdered); }/** Get Date Ordered.
@return Date of Order */
        public DateTime? GetDateOrdered() { return (DateTime?)Get_Value("DateOrdered"); }/** Set Description.
@param Description Optional short description of the record */
        public void SetDescription(String Description) { Set_Value("Description", Description); }/** Get Description.
@return Optional short description of the record */
        public String GetDescription() { return (String)Get_Value("Description"); }
        /** DocAction AD_Reference_ID=135 */
        public static int DOCACTION_AD_Reference_ID = 135;/** Post = PO */
        public static String DOCACTION_Post = "PO";/** Prepare = PR */
        public static String DOCACTION_Prepare = "PR";/** Reject = RJ */
        public static String DOCACTION_Reject = "RJ";/** Unlock = XL */
        public static String DOCACTION_Unlock = "XL";/** In Process = IP */
        public static String DOCACTION_InProcess = "IP";/** Reverse - Correct = RC */
        public static String DOCACTION_Reverse_Correct = "RC";/** Wait Complete = WC */
        public static String DOCACTION_WaitComplete = "WC";/** <None> = -- */
        public static String DOCACTION_None = "--";/** Reverse - Accrual = RA */
        public static String DOCACTION_Reverse_Accrual = "RA";/** Close = CL */
        public static String DOCACTION_Close = "CL";/** Approve = AP */
        public static String DOCACTION_Approve = "AP";/** Complete = CO */
        public static String DOCACTION_Complete = "CO";/** Void = VO */
        public static String DOCACTION_Void = "VO";/** Invalidate = IN */
        public static String DOCACTION_Invalidate = "IN";/** Re-activate = RE */
        public static String DOCACTION_Re_Activate = "RE";/** Is test a valid value.
@param test testvalue
@returns true if valid **/
        public bool IsDocActionValid(String test) { return test == null || test.Equals("PO") || test.Equals("PR") || test.Equals("RJ") || test.Equals("XL") || test.Equals("IP") || test.Equals("RC") || test.Equals("WC") || test.Equals("--") || test.Equals("RA") || test.Equals("CL") || test.Equals("AP") || test.Equals("CO") || test.Equals("VO") || test.Equals("IN") || test.Equals("RE"); }/** Set Document Action.
@param DocAction The targeted status of the document */
        public void SetDocAction(String DocAction)
        {
            if (!IsDocActionValid(DocAction))
                throw new ArgumentException("DocAction Invalid value - " + DocAction + " - Reference_ID=135 - PO - PR - RJ - XL - IP - RC - WC - -- - RA - CL - AP - CO - VO - IN - RE"); if (DocAction != null && DocAction.Length > 2) { log.Warning("Length > 2 - truncated"); DocAction = DocAction.Substring(0, 2); }
            Set_Value("DocAction", DocAction);
        }/** Get Document Action.
@return The targeted status of the document */
        public String GetDocAction() { return (String)Get_Value("DocAction"); }
        /** DocStatus AD_Reference_ID=131 */
        public static int DOCSTATUS_AD_Reference_ID = 131;/** Unknown = ?? */
        public static String DOCSTATUS_Unknown = "??";/** Approved = AP */
        public static String DOCSTATUS_Approved = "AP";/** Closed = CL */
        public static String DOCSTATUS_Closed = "CL";/** Completed = CO */
        public static String DOCSTATUS_Completed = "CO";/** Drafted = DR */
        public static String DOCSTATUS_Drafted = "DR";/** Invalid = IN */
        public static String DOCSTATUS_Invalid = "IN";/** In Progress = IP */
        public static String DOCSTATUS_InProgress = "IP";/** Not Approved = NA */
        public static String DOCSTATUS_NotApproved = "NA";/** Reversed = RE */
        public static String DOCSTATUS_Reversed = "RE";/** Voided = VO */
        public static String DOCSTATUS_Voided = "VO";/** Waiting Confirmation = WC */
        public static String DOCSTATUS_WaitingConfirmation = "WC";/** Waiting Payment = WP */
        public static String DOCSTATUS_WaitingPayment = "WP";/** Is test a valid value.
@param test testvalue
@returns true if valid **/
        public bool IsDocStatusValid(String test) { return test == null || test.Equals("??") || test.Equals("AP") || test.Equals("CL") || test.Equals("CO") || test.Equals("DR") || test.Equals("IN") || test.Equals("IP") || test.Equals("NA") || test.Equals("RE") || test.Equals("VO") || test.Equals("WC") || test.Equals("WP"); }/** Set Document Status.
@param DocStatus The current status of the document */
        public void SetDocStatus(String DocStatus)
        {
            if (!IsDocStatusValid(DocStatus))
                throw new ArgumentException("DocStatus Invalid value - " + DocStatus + " - Reference_ID=131 - ?? - AP - CL - CO - DR - IN - IP - NA - RE - VO - WC - WP"); if (DocStatus != null && DocStatus.Length > 2) { log.Warning("Length > 2 - truncated"); DocStatus = DocStatus.Substring(0, 2); }
            Set_Value("DocStatus", DocStatus);
        }/** Get Document Status.
@return The current status of the document */
        public String GetDocStatus() { return (String)Get_Value("DocStatus"); }/** Set Document No..
@param DocumentNo Document sequence number of the document */
        public void SetDocumentNo(String DocumentNo) { if (DocumentNo != null && DocumentNo.Length > 50) { log.Warning("Length > 50 - truncated"); DocumentNo = DocumentNo.Substring(0, 50); } Set_Value("DocumentNo", DocumentNo); }/** Get Document No..
@return Document sequence number of the document */
        public String GetDocumentNo() { return (String)Get_Value("DocumentNo"); }/** Set Export.
@param Export_ID Export */
        public void SetExport_ID(String Export_ID) { if (Export_ID != null && Export_ID.Length > 50) { log.Warning("Length > 50 - truncated"); Export_ID = Export_ID.Substring(0, 50); } Set_Value("Export_ID", Export_ID); }/** Get Export.
@return Export */
        public String GetExport_ID() { return (String)Get_Value("Export_ID"); }/** Set Grand Total.
@param GrandTotal Total amount of document */
        public void SetGrandTotal(Decimal? GrandTotal) { Set_Value("GrandTotal", (Decimal?)GrandTotal); }/** Get Grand Total.
@return Total amount of document */
        public Decimal GetGrandTotal() { Object bd = Get_Value("GrandTotal"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set Price List.
@param M_PriceList_ID Unique identifier of a Price List */
        public void SetM_PriceList_ID(int M_PriceList_ID)
        {
            if (M_PriceList_ID <= 0) Set_Value("M_PriceList_ID", null);
            else
                Set_Value("M_PriceList_ID", M_PriceList_ID);
        }/** Get Price List.
@return Unique identifier of a Price List */
        public int GetM_PriceList_ID() { Object ii = Get_Value("M_PriceList_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Warehouse.
@param M_Warehouse_ID Storage Warehouse and Service Point */
        public void SetM_Warehouse_ID(int M_Warehouse_ID)
        {
            if (M_Warehouse_ID <= 0) Set_Value("M_Warehouse_ID", null);
            else
                Set_Value("M_Warehouse_ID", M_Warehouse_ID);
        }/** Get Warehouse.
@return Storage Warehouse and Service Point */
        public int GetM_Warehouse_ID() { Object ii = Get_Value("M_Warehouse_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Processed.
@param Processed The document has been processed */
        public void SetProcessed(Boolean Processed) { Set_Value("Processed", Processed); }/** Get Processed.
@return The document has been processed */
        public Boolean IsProcessed() { Object oo = Get_Value("Processed"); if (oo != null) { if (oo.GetType() == typeof(bool)) return Convert.ToBoolean(oo); return "Y".Equals(oo); } return false; }/** Set SubTotal.
@param TotalLines Total of all document lines (excluding Tax) */
        public void SetTotalLines(Decimal? TotalLines) { Set_Value("TotalLines", (Decimal?)TotalLines); }/** Get SubTotal.
@return Total of all document lines (excluding Tax) */
        public Decimal GetTotalLines() { Object bd = Get_Value("TotalLines"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set VA143_FinishedGood.
@param VA143_FinishedGood VA143_FinishedGood */
        public void SetVA143_FinishedGood(String VA143_FinishedGood) { if (VA143_FinishedGood != null && VA143_FinishedGood.Length > 1) { log.Warning("Length > 1 - truncated"); VA143_FinishedGood = VA143_FinishedGood.Substring(0, 1); } Set_Value("VA143_FinishedGood", VA143_FinishedGood); }/** Get VA143_FinishedGood.
@return VA143_FinishedGood */
        public String GetVA143_FinishedGood() { return (String)Get_Value("VA143_FinishedGood"); }/** Set VA143_IsIssuedComponent.
@param VA143_IsIssuedComponent VA143_IsIssuedComponent */
        public void SetVA143_IsIssuedComponent(Boolean VA143_IsIssuedComponent) { Set_Value("VA143_IsIssuedComponent", VA143_IsIssuedComponent); }/** Get VA143_IsIssuedComponent.
@return VA143_IsIssuedComponent */
        public Boolean IsVA143_IsIssuedComponent() { Object oo = Get_Value("VA143_IsIssuedComponent"); if (oo != null) { if (oo.GetType() == typeof(bool)) return Convert.ToBoolean(oo); return "Y".Equals(oo); } return false; }/** Set Issued Component.
@param VA143_IssuedComponent Issued Component */
        public void SetVA143_IssuedComponent(String VA143_IssuedComponent) { if (VA143_IssuedComponent != null && VA143_IssuedComponent.Length > 1) { log.Warning("Length > 1 - truncated"); VA143_IssuedComponent = VA143_IssuedComponent.Substring(0, 1); } Set_Value("VA143_IssuedComponent", VA143_IssuedComponent); }/** Get Issued Component.
@return Issued Component */
        public String GetVA143_IssuedComponent() { return (String)Get_Value("VA143_IssuedComponent"); }
        /** VA143_JobOrderType AD_Reference_ID=1000637 */
        public static int VA143_JOBORDERTYPE_AD_Reference_ID = 1000637;/** Component Issued by Organization = IO */
        public static String VA143_JOBORDERTYPE_ComponentIssuedByOrganization = "IO";/** Component Provided by Vendor = PV */
        public static String VA143_JOBORDERTYPE_ComponentProvidedByVendor = "PV";/** Is test a valid value.
@param test testvalue
@returns true if valid **/
        public bool IsVA143_JobOrderTypeValid(String test) { return test == null || test.Equals("IO") || test.Equals("PV"); }/** Set JobOrderType.
@param VA143_JobOrderType JobOrderType */
        public void SetVA143_JobOrderType(String VA143_JobOrderType)
        {
            if (!IsVA143_JobOrderTypeValid(VA143_JobOrderType))
                throw new ArgumentException("VA143_JobOrderType Invalid value - " + VA143_JobOrderType + " - Reference_ID=1000637 - IO - PV"); if (VA143_JobOrderType != null && VA143_JobOrderType.Length > 2) { log.Warning("Length > 2 - truncated"); VA143_JobOrderType = VA143_JobOrderType.Substring(0, 2); }
            Set_Value("VA143_JobOrderType", VA143_JobOrderType);
        }/** Get JobOrderType.
@return JobOrderType */
        public String GetVA143_JobOrderType() { return (String)Get_Value("VA143_JobOrderType"); }/** Set VA143_JobWorkOrder_GUID.
@param VA143_JobWorkOrder_GUID VA143_JobWorkOrder_GUID */
        public void SetVA143_JobWorkOrder_GUID(String VA143_JobWorkOrder_GUID) { if (VA143_JobWorkOrder_GUID == null) throw new ArgumentException("VA143_JobWorkOrder_GUID is mandatory."); if (VA143_JobWorkOrder_GUID.Length > 500) { log.Warning("Length > 500 - truncated"); VA143_JobWorkOrder_GUID = VA143_JobWorkOrder_GUID.Substring(0, 500); } Set_Value("VA143_JobWorkOrder_GUID", VA143_JobWorkOrder_GUID); }/** Get VA143_JobWorkOrder_GUID.
@return VA143_JobWorkOrder_GUID */
        public String GetVA143_JobWorkOrder_GUID() { return (String)Get_Value("VA143_JobWorkOrder_GUID"); }/** Set VA143_JobWorkOrder_ID.
@param VA143_JobWorkOrder_ID VA143_JobWorkOrder_ID */
        public void SetVA143_JobWorkOrder_ID(int VA143_JobWorkOrder_ID) { if (VA143_JobWorkOrder_ID < 1) throw new ArgumentException("VA143_JobWorkOrder_ID is mandatory."); Set_ValueNoCheck("VA143_JobWorkOrder_ID", VA143_JobWorkOrder_ID); }/** Get VA143_JobWorkOrder_ID.
@return VA143_JobWorkOrder_ID */
        public int GetVA143_JobWorkOrder_ID() { Object ii = Get_Value("VA143_JobWorkOrder_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Label.
@param VA143_Label Label */
        public void SetVA143_Label(Object VA143_Label) { Set_Value("VA143_Label", VA143_Label); }/** Get Label.
@return Label */
        public Object GetVA143_Label() { return Get_Value("VA143_Label"); }/** Set Order Line.
@param VA143_OrderLineTab Order Line */
        public void SetVA143_OrderLineTab(String VA143_OrderLineTab) { if (VA143_OrderLineTab != null && VA143_OrderLineTab.Length > 1) { log.Warning("Length > 1 - truncated"); VA143_OrderLineTab = VA143_OrderLineTab.Substring(0, 1); } Set_Value("VA143_OrderLineTab", VA143_OrderLineTab); }/** Get Order Line.
@return Order Line */
        public String GetVA143_OrderLineTab() { return (String)Get_Value("VA143_OrderLineTab"); }
        /** VA143_PriorityRule AD_Reference_ID=1000636 */
        public static int VA143_PRIORITYRULE_AD_Reference_ID = 1000636;/** Urgent = 1 */
        public static String VA143_PRIORITYRULE_Urgent = "1";/** High = 3 */
        public static String VA143_PRIORITYRULE_High = "3";/** Medium = 5 */
        public static String VA143_PRIORITYRULE_Medium = "5";/** Low = 7 */
        public static String VA143_PRIORITYRULE_Low = "7";/** Minor = 9 */
        public static String VA143_PRIORITYRULE_Minor = "9";/** Is test a valid value.
@param test testvalue
@returns true if valid **/
        public bool IsVA143_PriorityRuleValid(String test) { return test == null || test.Equals("1") || test.Equals("3") || test.Equals("5") || test.Equals("7") || test.Equals("9"); }/** Set Priority Rule.
@param VA143_PriorityRule Priority Rule */
        public void SetVA143_PriorityRule(String VA143_PriorityRule)
        {
            if (!IsVA143_PriorityRuleValid(VA143_PriorityRule))
                throw new ArgumentException("VA143_PriorityRule Invalid value - " + VA143_PriorityRule + " - Reference_ID=1000636 - 1 - 3 - 5 - 7 - 9"); if (VA143_PriorityRule != null && VA143_PriorityRule.Length > 1) { log.Warning("Length > 1 - truncated"); VA143_PriorityRule = VA143_PriorityRule.Substring(0, 1); }
            Set_Value("VA143_PriorityRule", VA143_PriorityRule);
        }/** Get Priority Rule.
@return Priority Rule */
        public String GetVA143_PriorityRule() { return (String)Get_Value("VA143_PriorityRule"); }/** Set Date Required.
@param VA143_RequiredDate Date Required */
        public void SetVA143_RequiredDate(DateTime? VA143_RequiredDate) { Set_Value("VA143_RequiredDate", (DateTime?)VA143_RequiredDate); }/** Get Date Required.
@return Date Required */
        public DateTime? GetVA143_RequiredDate() { return (DateTime?)Get_Value("VA143_RequiredDate"); }
    }
}