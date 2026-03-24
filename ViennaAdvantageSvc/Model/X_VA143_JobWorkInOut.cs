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
    using System.Data;/** Generated Model for VA143_JobWorkInOut
 *  @author Raghu (Updated) 
 *  @version Vienna Framework 1.1.1 - $Id$ */
    public class X_VA143_JobWorkInOut : PO
    {
        public X_VA143_JobWorkInOut(Context ctx, int VA143_JobWorkInOut_ID, Trx trxName) : base(ctx, VA143_JobWorkInOut_ID, trxName)
        {/** if (VA143_JobWorkInOut_ID == 0){SetVA143_JobWorkInOut_ID (0);} */
        }
        public X_VA143_JobWorkInOut(Ctx ctx, int VA143_JobWorkInOut_ID, Trx trxName) : base(ctx, VA143_JobWorkInOut_ID, trxName)
        {/** if (VA143_JobWorkInOut_ID == 0){SetVA143_JobWorkInOut_ID (0);} */
        }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_VA143_JobWorkInOut(Context ctx, DataRow rs, Trx trxName) : base(ctx, rs, trxName) { }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_VA143_JobWorkInOut(Ctx ctx, DataRow rs, Trx trxName) : base(ctx, rs, trxName) { }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_VA143_JobWorkInOut(Ctx ctx, IDataReader dr, Trx trxName) : base(ctx, dr, trxName) { }/** Static Constructor 
 Set Table ID By Table Name
 added by ->Harwinder */
        static X_VA143_JobWorkInOut() { Table_ID = Get_Table_ID(Table_Name); model = new KeyNamePair(Table_ID, Table_Name); }/** Serial Version No */
        static long serialVersionUID = 28054817446644L;/** Last Updated Timestamp 3/5/2026 11:58:49 AM */
        public static long updatedMS = 1772692129855L;/** AD_Table_ID=1001311 */
        public static int Table_ID; // =1001311;
        /** TableName=VA143_JobWorkInOut */
        public static String Table_Name = "VA143_JobWorkInOut";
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
        public override String ToString() { StringBuilder sb = new StringBuilder("X_VA143_JobWorkInOut[").Append(Get_ID()).Append("]"); return sb.ToString(); }/** Set User/Contact.
@param AD_User_ID User within the system - Internal or Customer/Prospect Contact. */
        public void SetAD_User_ID(int AD_User_ID)
        {
            if (AD_User_ID <= 0) Set_Value("AD_User_ID", null);
            else
                Set_Value("AD_User_ID", AD_User_ID);
        }/** Get User/Contact.
@return User within the system - Internal or Customer/Prospect Contact. */
        public int GetAD_User_ID() { Object ii = Get_Value("AD_User_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Business Partner.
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
        public int GetC_DocType_ID() { Object ii = Get_Value("C_DocType_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Invoice.
@param C_Invoice_ID Invoice Identifier */
        public void SetC_Invoice_ID(int C_Invoice_ID)
        {
            if (C_Invoice_ID <= 0) Set_Value("C_Invoice_ID", null);
            else
                Set_Value("C_Invoice_ID", C_Invoice_ID);
        }/** Get Invoice.
@return Invoice Identifier */
        public int GetC_Invoice_ID() { Object ii = Get_Value("C_Invoice_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Account Date.
@param DateAcct General Ledger Date */
        public void SetDateAcct(DateTime? DateAcct) { Set_Value("DateAcct", (DateTime?)DateAcct); }/** Get Account Date.
@return General Ledger Date */
        public DateTime? GetDateAcct() { return (DateTime?)Get_Value("DateAcct"); }/** Set Description.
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
        public void SetDocumentNo(String DocumentNo) { if (DocumentNo != null && DocumentNo.Length > 60) { log.Warning("Length > 60 - truncated"); DocumentNo = DocumentNo.Substring(0, 60); } Set_Value("DocumentNo", DocumentNo); }/** Get Document No..
@return Document sequence number of the document */
        public String GetDocumentNo() { return (String)Get_Value("DocumentNo"); }/** Set Export.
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
        public Boolean IsReversedCostCalculated() { Object oo = Get_Value("IsReversedCostCalculated"); if (oo != null) { if (oo.GetType() == typeof(bool)) return Convert.ToBoolean(oo); return "Y".Equals(oo); } return false; }/** Set Warehouse.
@param M_Warehouse_ID Storage Warehouse and Service Point */
        public void SetM_Warehouse_ID(int M_Warehouse_ID)
        {
            if (M_Warehouse_ID <= 0) Set_Value("M_Warehouse_ID", null);
            else
                Set_Value("M_Warehouse_ID", M_Warehouse_ID);
        }/** Get Warehouse.
@return Storage Warehouse and Service Point */
        public int GetM_Warehouse_ID() { Object ii = Get_Value("M_Warehouse_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Movement Date.
@param MovementDate Date a product was moved in or out of inventory */
        public void SetMovementDate(DateTime? MovementDate) { Set_Value("MovementDate", (DateTime?)MovementDate); }/** Get Movement Date.
@return Date a product was moved in or out of inventory */
        public DateTime? GetMovementDate() { return (DateTime?)Get_Value("MovementDate"); }/** Set Posted.
@param Posted Posting status */
        public void SetPosted(Boolean Posted) { Set_Value("Posted", Posted); }/** Get Posted.
@return Posting status */
        public Boolean IsPosted() { Object oo = Get_Value("Posted"); if (oo != null) { if (oo.GetType() == typeof(bool)) return Convert.ToBoolean(oo); return "Y".Equals(oo); } return false; }/** Set Processed.
@param Processed The document has been processed */
        public void SetProcessed(Boolean Processed) { Set_Value("Processed", Processed); }/** Get Processed.
@return The document has been processed */
        public Boolean IsProcessed() { Object oo = Get_Value("Processed"); if (oo != null) { if (oo.GetType() == typeof(bool)) return Convert.ToBoolean(oo); return "Y".Equals(oo); } return false; }/** Set Process Now.
@param Processing Process Now */
        public void SetProcessing(Boolean Processing) { Set_Value("Processing", Processing); }/** Get Process Now.
@return Process Now */
        public Boolean IsProcessing() { Object oo = Get_Value("Processing"); if (oo != null) { if (oo.GetType() == typeof(bool)) return Convert.ToBoolean(oo); return "Y".Equals(oo); } return false; }
        /** ReversalDoc_ID AD_Reference_ID=1000641 */
        public static int REVERSALDOC_ID_AD_Reference_ID = 1000641;/** Set Reversal Document.
@param ReversalDoc_ID Reference of its original document */
        public void SetReversalDoc_ID(int ReversalDoc_ID)
        {
            if (ReversalDoc_ID <= 0) Set_Value("ReversalDoc_ID", null);
            else
                Set_Value("ReversalDoc_ID", ReversalDoc_ID);
        }/** Get Reversal Document.
@return Reference of its original document */
        public int GetReversalDoc_ID() { Object ii = Get_Value("ReversalDoc_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Generate Invoice From JobWork.
@param VA143_GenerateInvoiceFromJobWork Generate Invoice From JobWork */
        public void SetVA143_GenerateInvoiceFromJobWork(String VA143_GenerateInvoiceFromJobWork) { if (VA143_GenerateInvoiceFromJobWork != null && VA143_GenerateInvoiceFromJobWork.Length > 1) { log.Warning("Length > 1 - truncated"); VA143_GenerateInvoiceFromJobWork = VA143_GenerateInvoiceFromJobWork.Substring(0, 1); } Set_Value("VA143_GenerateInvoiceFromJobWork", VA143_GenerateInvoiceFromJobWork); }/** Get Generate Invoice From JobWork.
@return Generate Invoice From JobWork */
        public String GetVA143_GenerateInvoiceFromJobWork() { return (String)Get_Value("VA143_GenerateInvoiceFromJobWork"); }/** Set Job Work Line.
@param VA143_JobLineTab Job Work Line */
        public void SetVA143_JobLineTab(String VA143_JobLineTab) { if (VA143_JobLineTab != null && VA143_JobLineTab.Length > 1) { log.Warning("Length > 1 - truncated"); VA143_JobLineTab = VA143_JobLineTab.Substring(0, 1); } Set_Value("VA143_JobLineTab", VA143_JobLineTab); }/** Get Job Work Line.
@return Job Work Line */
        public String GetVA143_JobLineTab() { return (String)Get_Value("VA143_JobLineTab"); }/** Set VA143_JobWorkInOut_GUID.
@param VA143_JobWorkInOut_GUID VA143_JobWorkInOut_GUID */
        public void SetVA143_JobWorkInOut_GUID(String VA143_JobWorkInOut_GUID) { if (VA143_JobWorkInOut_GUID != null && VA143_JobWorkInOut_GUID.Length > 500) { log.Warning("Length > 500 - truncated"); VA143_JobWorkInOut_GUID = VA143_JobWorkInOut_GUID.Substring(0, 500); } Set_Value("VA143_JobWorkInOut_GUID", VA143_JobWorkInOut_GUID); }/** Get VA143_JobWorkInOut_GUID.
@return VA143_JobWorkInOut_GUID */
        public String GetVA143_JobWorkInOut_GUID() { return (String)Get_Value("VA143_JobWorkInOut_GUID"); }/** Set VA143_JobWorkInOut_ID.
@param VA143_JobWorkInOut_ID VA143_JobWorkInOut_ID */
        public void SetVA143_JobWorkInOut_ID(int VA143_JobWorkInOut_ID) { if (VA143_JobWorkInOut_ID < 1) throw new ArgumentException("VA143_JobWorkInOut_ID is mandatory."); Set_ValueNoCheck("VA143_JobWorkInOut_ID", VA143_JobWorkInOut_ID); }/** Get VA143_JobWorkInOut_ID.
@return VA143_JobWorkInOut_ID */
        public int GetVA143_JobWorkInOut_ID() { Object ii = Get_Value("VA143_JobWorkInOut_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Job Work Order.
@param VA143_JobWorkOrder_ID Job Work Order */
        public void SetVA143_JobWorkOrder_ID(int VA143_JobWorkOrder_ID)
        {
            if (VA143_JobWorkOrder_ID <= 0) Set_Value("VA143_JobWorkOrder_ID", null);
            else
                Set_Value("VA143_JobWorkOrder_ID", VA143_JobWorkOrder_ID);
        }/** Get Job Work Order.
@return Job Work Order */
        public int GetVA143_JobWorkOrder_ID() { Object ii = Get_Value("VA143_JobWorkOrder_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Label.
@param VA143_Label Label */
        public void SetVA143_Label(Object VA143_Label) { Set_Value("VA143_Label", VA143_Label); }/** Get Label.
@return Label */
        public Object GetVA143_Label() { return Get_Value("VA143_Label"); }
    }
}