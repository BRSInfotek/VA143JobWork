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
    using System.Data;/** Generated Model for VA143_JobWorkRequisition
 *  @author Raghu (Updated) 
 *  @version Vienna Framework 1.1.1 - $Id$ */
    public class X_VA143_JobWorkRequisition : PO
    {
        public X_VA143_JobWorkRequisition(Context ctx, int VA143_JobWorkRequisition_ID, Trx trxName) : base(ctx, VA143_JobWorkRequisition_ID, trxName)
        {/** if (VA143_JobWorkRequisition_ID == 0){SetVA143_JobWorkRequisition_GUID (null);SetVA143_JobWorkRequisition_ID (0);} */
        }
        public X_VA143_JobWorkRequisition(Ctx ctx, int VA143_JobWorkRequisition_ID, Trx trxName) : base(ctx, VA143_JobWorkRequisition_ID, trxName)
        {/** if (VA143_JobWorkRequisition_ID == 0){SetVA143_JobWorkRequisition_GUID (null);SetVA143_JobWorkRequisition_ID (0);} */
        }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_VA143_JobWorkRequisition(Context ctx, DataRow rs, Trx trxName) : base(ctx, rs, trxName) { }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_VA143_JobWorkRequisition(Ctx ctx, DataRow rs, Trx trxName) : base(ctx, rs, trxName) { }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_VA143_JobWorkRequisition(Ctx ctx, IDataReader dr, Trx trxName) : base(ctx, dr, trxName) { }/** Static Constructor 
 Set Table ID By Table Name
 added by ->Harwinder */
        static X_VA143_JobWorkRequisition() { Table_ID = Get_Table_ID(Table_Name); model = new KeyNamePair(Table_ID, Table_Name); }/** Serial Version No */
        static long serialVersionUID = 28054588215126L;/** Last Updated Timestamp 3/2/2026 8:18:18 PM */
        public static long updatedMS = 1772462898337L;/** AD_Table_ID=1001305 */
        public static int Table_ID; // =1001305;
        /** TableName=VA143_JobWorkRequisition */
        public static String Table_Name = "VA143_JobWorkRequisition";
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
        public override String ToString() { StringBuilder sb = new StringBuilder("X_VA143_JobWorkRequisition[").Append(Get_ID()).Append("]"); return sb.ToString(); }/** Set User/Contact.
@param AD_User_ID User within the system - Internal or Customer/Prospect Contact. */
        public void SetAD_User_ID(int AD_User_ID)
        {
            if (AD_User_ID <= 0) Set_Value("AD_User_ID", null);
            else
                Set_Value("AD_User_ID", AD_User_ID);
        }/** Get User/Contact.
@return User within the system - Internal or Customer/Prospect Contact. */
        public int GetAD_User_ID() { Object ii = Get_Value("AD_User_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Document Type.
@param C_DocType_ID Document type or rules */
        public void SetC_DocType_ID(int C_DocType_ID)
        {
            if (C_DocType_ID <= 0) Set_Value("C_DocType_ID", null);
            else
                Set_Value("C_DocType_ID", C_DocType_ID);
        }/** Get Document Type.
@return Document type or rules */
        public int GetC_DocType_ID() { Object ii = Get_Value("C_DocType_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Description.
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
        public String GetExport_ID() { return (String)Get_Value("Export_ID"); }/** Set Price List.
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
        public int GetM_Warehouse_ID() { Object ii = Get_Value("M_Warehouse_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }
        /** PriorityRule AD_Reference_ID=154 */
        public static int PRIORITYRULE_AD_Reference_ID = 154;/** Urgent = 1 */
        public static String PRIORITYRULE_Urgent = "1";/** High = 3 */
        public static String PRIORITYRULE_High = "3";/** Medium = 5 */
        public static String PRIORITYRULE_Medium = "5";/** Low = 7 */
        public static String PRIORITYRULE_Low = "7";/** Minor = 9 */
        public static String PRIORITYRULE_Minor = "9";/** Is test a valid value.
@param test testvalue
@returns true if valid **/
        public bool IsPriorityRuleValid(String test) { return test == null || test.Equals("1") || test.Equals("3") || test.Equals("5") || test.Equals("7") || test.Equals("9"); }/** Set Priority.
@param PriorityRule Priority of a document */
        public void SetPriorityRule(String PriorityRule)
        {
            if (!IsPriorityRuleValid(PriorityRule))
                throw new ArgumentException("PriorityRule Invalid value - " + PriorityRule + " - Reference_ID=154 - 1 - 3 - 5 - 7 - 9"); if (PriorityRule != null && PriorityRule.Length > 1) { log.Warning("Length > 1 - truncated"); PriorityRule = PriorityRule.Substring(0, 1); }
            Set_Value("PriorityRule", PriorityRule);
        }/** Get Priority.
@return Priority of a document */
        public String GetPriorityRule() { return (String)Get_Value("PriorityRule"); }/** Set Processed.
@param Processed The document has been processed */
        public void SetProcessed(Boolean Processed) { Set_Value("Processed", Processed); }/** Get Processed.
@return The document has been processed */
        public Boolean IsProcessed() { Object oo = Get_Value("Processed"); if (oo != null) { if (oo.GetType() == typeof(bool)) return Convert.ToBoolean(oo); return "Y".Equals(oo); } return false; }/** Set SubTotal.
@param TotalLines Total of all document lines (excluding Tax) */
        public void SetTotalLines(Decimal? TotalLines) { Set_Value("TotalLines", (Decimal?)TotalLines); }/** Get SubTotal.
@return Total of all document lines (excluding Tax) */
        public Decimal GetTotalLines() { Object bd = Get_Value("TotalLines"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set Approved.
@param VA143_Approved Approved */
        public void SetVA143_Approved(Boolean VA143_Approved) { Set_Value("VA143_Approved", VA143_Approved); }/** Get Approved.
@return Approved */
        public Boolean IsVA143_Approved() { Object oo = Get_Value("VA143_Approved"); if (oo != null) { if (oo.GetType() == typeof(bool)) return Convert.ToBoolean(oo); return "Y".Equals(oo); } return false; }/** Set Comment.
@param VA143_Comment Comment */
        public void SetVA143_Comment(String VA143_Comment) { if (VA143_Comment != null && VA143_Comment.Length > 2000) { log.Warning("Length > 2000 - truncated"); VA143_Comment = VA143_Comment.Substring(0, 2000); } Set_Value("VA143_Comment", VA143_Comment); }/** Get Comment.
@return Comment */
        public String GetVA143_Comment() { return (String)Get_Value("VA143_Comment"); }/** Set Document Date.
@param VA143_DocumentDate Document Date */
        public void SetVA143_DocumentDate(DateTime? VA143_DocumentDate) { Set_Value("VA143_DocumentDate", (DateTime?)VA143_DocumentDate); }/** Get Document Date.
@return Document Date */
        public DateTime? GetVA143_DocumentDate() { return (DateTime?)Get_Value("VA143_DocumentDate"); }/** Set Generate Job Work Order.
@param VA143_GenerateJWOrder Generate Job Work Order */
        public void SetVA143_GenerateJWOrder(String VA143_GenerateJWOrder) { if (VA143_GenerateJWOrder != null && VA143_GenerateJWOrder.Length > 1) { log.Warning("Length > 1 - truncated"); VA143_GenerateJWOrder = VA143_GenerateJWOrder.Substring(0, 1); } Set_Value("VA143_GenerateJWOrder", VA143_GenerateJWOrder); }/** Get Generate Job Work Order.
@return Generate Job Work Order */
        public String GetVA143_GenerateJWOrder() { return (String)Get_Value("VA143_GenerateJWOrder"); }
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
        public String GetVA143_JobOrderType() { return (String)Get_Value("VA143_JobOrderType"); }/** Set VA143_JobWorkRequisition_GUID.
@param VA143_JobWorkRequisition_GUID VA143_JobWorkRequisition_GUID */
        public void SetVA143_JobWorkRequisition_GUID(String VA143_JobWorkRequisition_GUID) { if (VA143_JobWorkRequisition_GUID == null) throw new ArgumentException("VA143_JobWorkRequisition_GUID is mandatory."); if (VA143_JobWorkRequisition_GUID.Length > 500) { log.Warning("Length > 500 - truncated"); VA143_JobWorkRequisition_GUID = VA143_JobWorkRequisition_GUID.Substring(0, 500); } Set_Value("VA143_JobWorkRequisition_GUID", VA143_JobWorkRequisition_GUID); }/** Get VA143_JobWorkRequisition_GUID.
@return VA143_JobWorkRequisition_GUID */
        public String GetVA143_JobWorkRequisition_GUID() { return (String)Get_Value("VA143_JobWorkRequisition_GUID"); }/** Set VA143_JobWorkRequisition_ID.
@param VA143_JobWorkRequisition_ID VA143_JobWorkRequisition_ID */
        public void SetVA143_JobWorkRequisition_ID(int VA143_JobWorkRequisition_ID) { if (VA143_JobWorkRequisition_ID < 1) throw new ArgumentException("VA143_JobWorkRequisition_ID is mandatory."); Set_ValueNoCheck("VA143_JobWorkRequisition_ID", VA143_JobWorkRequisition_ID); }/** Get VA143_JobWorkRequisition_ID.
@return VA143_JobWorkRequisition_ID */
        public int GetVA143_JobWorkRequisition_ID() { Object ii = Get_Value("VA143_JobWorkRequisition_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Label.
@param VA143_Label Label */
        public void SetVA143_Label(Object VA143_Label) { Set_Value("VA143_Label", VA143_Label); }/** Get Label.
@return Label */
        public Object GetVA143_Label() { return Get_Value("VA143_Label"); }
        /** VA143_PriorityRule AD_Reference_ID=1000636 */
        public static int VA143_PRIORITYRULE_AD_Reference_ID = 1000636;/** Urgent = 1 */
        public static String VA143_PRIORITYRULE_Urgent = "1";/** High = 3 */
        public static String VA143_PRIORITYRULE_High = "3";/** Medium = 5 */
        public static String VA143_PRIORITYRULE_Medium = "5";/** Low = 7 */
        public static String VA143_PRIORITYRULE_Low = "7";/** Minor = 9 */
        public static String VA143_PRIORITYRULE_Minor = "9";/** Is test a valid value.
@param test testvalue
@returns true if valid **/
        public bool IsVA143_PriorityRuleValid(String test) { return test == null || test.Equals("1") || test.Equals("3") || test.Equals("5") || test.Equals("7") || test.Equals("9"); }/** Set Priority.
@param VA143_PriorityRule Priority */
        public void SetVA143_PriorityRule(String VA143_PriorityRule)
        {
            if (!IsVA143_PriorityRuleValid(VA143_PriorityRule))
                throw new ArgumentException("VA143_PriorityRule Invalid value - " + VA143_PriorityRule + " - Reference_ID=1000636 - 1 - 3 - 5 - 7 - 9"); if (VA143_PriorityRule != null && VA143_PriorityRule.Length > 1) { log.Warning("Length > 1 - truncated"); VA143_PriorityRule = VA143_PriorityRule.Substring(0, 1); }
            Set_Value("VA143_PriorityRule", VA143_PriorityRule);
        }/** Get Priority.
@return Priority */
        public String GetVA143_PriorityRule() { return (String)Get_Value("VA143_PriorityRule"); }/** Set Date Required.
@param VA143_RequiredDate Date Required */
        public void SetVA143_RequiredDate(DateTime? VA143_RequiredDate) { Set_Value("VA143_RequiredDate", (DateTime?)VA143_RequiredDate); }/** Get Date Required.
@return Date Required */
        public DateTime? GetVA143_RequiredDate() { return (DateTime?)Get_Value("VA143_RequiredDate"); }/** Set Requisition Line.
@param VA143_RequisitionLineTab Requisition Line */
        public void SetVA143_RequisitionLineTab(String VA143_RequisitionLineTab) { if (VA143_RequisitionLineTab != null && VA143_RequisitionLineTab.Length > 1) { log.Warning("Length > 1 - truncated"); VA143_RequisitionLineTab = VA143_RequisitionLineTab.Substring(0, 1); } Set_Value("VA143_RequisitionLineTab", VA143_RequisitionLineTab); }/** Get Requisition Line.
@return Requisition Line */
        public String GetVA143_RequisitionLineTab() { return (String)Get_Value("VA143_RequisitionLineTab"); }
    }
}