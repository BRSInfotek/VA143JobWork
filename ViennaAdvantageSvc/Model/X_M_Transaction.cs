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
    using System.Data;/** Generated Model for M_Transaction
 *  @author Raghu (Updated) 
 *  @version Vienna Framework 1.1.1 - $Id$ */
    public class X_M_Transaction : PO
    {
        public X_M_Transaction(Context ctx, int M_Transaction_ID, Trx trxName) : base(ctx, M_Transaction_ID, trxName)
        {/** if (M_Transaction_ID == 0){SetM_AttributeSetInstance_ID (0);SetM_Locator_ID (0);SetM_Product_ID (0);SetM_Transaction_ID (0);SetMovementDate (DateTime.Now);SetMovementQty (0.0);SetMovementType (null);} */
        }
        public X_M_Transaction(Ctx ctx, int M_Transaction_ID, Trx trxName) : base(ctx, M_Transaction_ID, trxName)
        {/** if (M_Transaction_ID == 0){SetM_AttributeSetInstance_ID (0);SetM_Locator_ID (0);SetM_Product_ID (0);SetM_Transaction_ID (0);SetMovementDate (DateTime.Now);SetMovementQty (0.0);SetMovementType (null);} */
        }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_M_Transaction(Context ctx, DataRow rs, Trx trxName) : base(ctx, rs, trxName) { }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_M_Transaction(Ctx ctx, DataRow rs, Trx trxName) : base(ctx, rs, trxName) { }/** Load Constructor 
@param ctx context
@param rs result set 
@param trxName transaction
*/
        public X_M_Transaction(Ctx ctx, IDataReader dr, Trx trxName) : base(ctx, dr, trxName) { }/** Static Constructor 
 Set Table ID By Table Name
 added by ->Harwinder */
        static X_M_Transaction() { Table_ID = Get_Table_ID(Table_Name); model = new KeyNamePair(Table_ID, Table_Name); }/** Serial Version No */
        static long serialVersionUID = 28055158343941L;/** Last Updated Timestamp 3/9/2026 10:40:27 AM */
        public static long updatedMS = 1773033027152L;/** AD_Table_ID=329 */
        public static int Table_ID; // =329;
        /** TableName=M_Transaction */
        public static String Table_Name = "M_Transaction";
        protected static KeyNamePair model; protected Decimal accessLevel = new Decimal(1);/** AccessLevel
@return 1 - Org 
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
        public override String ToString() { StringBuilder sb = new StringBuilder("X_M_Transaction[").Append(Get_ID()).Append("]"); return sb.ToString(); }/** Set Invoice Line.
@param C_InvoiceLine_ID Invoice Detail Line */
        public void SetC_InvoiceLine_ID(int C_InvoiceLine_ID)
        {
            if (C_InvoiceLine_ID <= 0) Set_Value("C_InvoiceLine_ID", null);
            else
                Set_Value("C_InvoiceLine_ID", C_InvoiceLine_ID);
        }/** Get Invoice Line.
@return Invoice Detail Line */
        public int GetC_InvoiceLine_ID() { Object ii = Get_Value("C_InvoiceLine_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Project Issue.
@param C_ProjectIssue_ID Project Issues (Material, Labor) */
        public void SetC_ProjectIssue_ID(int C_ProjectIssue_ID)
        {
            if (C_ProjectIssue_ID <= 0) Set_ValueNoCheck("C_ProjectIssue_ID", null);
            else
                Set_ValueNoCheck("C_ProjectIssue_ID", C_ProjectIssue_ID);
        }/** Get Project Issue.
@return Project Issues (Material, Labor) */
        public int GetC_ProjectIssue_ID() { Object ii = Get_Value("C_ProjectIssue_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Container Current Qty.
@param ContainerCurrentQty Container Current Qty */
        public void SetContainerCurrentQty(Decimal? ContainerCurrentQty) { Set_Value("ContainerCurrentQty", (Decimal?)ContainerCurrentQty); }/** Get Container Current Qty.
@return Container Current Qty */
        public Decimal GetContainerCurrentQty() { Object bd = Get_Value("ContainerCurrentQty"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }
        /** CostingLevel AD_Reference_ID=355 */
        public static int COSTINGLEVEL_AD_Reference_ID = 355;/** Org + Batch = A */
        public static String COSTINGLEVEL_OrgPlusBatch = "A";/** Batch/Lot = B */
        public static String COSTINGLEVEL_BatchLot = "B";/** Client = C */
        public static String COSTINGLEVEL_Client = "C";/** Warehouse + Batch = D */
        public static String COSTINGLEVEL_WarehousePlusBatch = "D";/** Organization = O */
        public static String COSTINGLEVEL_Organization = "O";/** Warehouse = W */
        public static String COSTINGLEVEL_Warehouse = "W";/** Is test a valid value.
@param test testvalue
@returns true if valid **/
        public bool IsCostingLevelValid(String test) { return test == null || test.Equals("A") || test.Equals("B") || test.Equals("C") || test.Equals("D") || test.Equals("O") || test.Equals("W"); }/** Set Costing Level.
@param CostingLevel The lowest level to accumulate Costing Information */
        public void SetCostingLevel(String CostingLevel)
        {
            if (!IsCostingLevelValid(CostingLevel))
                throw new ArgumentException("CostingLevel Invalid value - " + CostingLevel + " - Reference_ID=355 - A - B - C - D - O - W"); if (CostingLevel != null && CostingLevel.Length > 1) { log.Warning("Length > 1 - truncated"); CostingLevel = CostingLevel.Substring(0, 1); }
            Set_Value("CostingLevel", CostingLevel);
        }/** Get Costing Level.
@return The lowest level to accumulate Costing Information */
        public String GetCostingLevel() { return (String)Get_Value("CostingLevel"); }/** Set Current Quantity.
@param CurrentQty Current Quantity */
        public void SetCurrentQty(Decimal? CurrentQty) { Set_Value("CurrentQty", (Decimal?)CurrentQty); }/** Get Current Quantity.
@return Current Quantity */
        public Decimal GetCurrentQty() { Object bd = Get_Value("CurrentQty"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set Export.
@param Export_ID Export */
        public void SetExport_ID(String Export_ID) { if (Export_ID != null && Export_ID.Length > 50) { log.Warning("Length > 50 - truncated"); Export_ID = Export_ID.Substring(0, 50); } Set_ValueNoCheck("Export_ID", Export_ID); }/** Get Export.
@return Export */
        public String GetExport_ID() { return (String)Get_Value("Export_ID"); }/** Set Reversed.
@param IsReversed The Reversed checkbox indicates that a document has been Reversed. */
        public void SetIsReversed(Boolean IsReversed) { Set_Value("IsReversed", IsReversed); }/** Get Reversed.
@return The Reversed checkbox indicates that a document has been Reversed. */
        public Boolean IsReversed() { Object oo = Get_Value("IsReversed"); if (oo != null) { if (oo.GetType() == typeof(bool)) return Convert.ToBoolean(oo); return "Y".Equals(oo); } return false; }/** Set Label.
@param Label Label */
        public void SetLabel(Object Label) { Set_Value("Label", Label); }/** Get Label.
@return Label */
        public Object GetLabel() { return Get_Value("Label"); }/** Set Attribute Set Instance.
@param M_AttributeSetInstance_ID Product Attribute Set Instance */
        public void SetM_AttributeSetInstance_ID(int M_AttributeSetInstance_ID) { if (M_AttributeSetInstance_ID < 0) throw new ArgumentException("M_AttributeSetInstance_ID is mandatory."); Set_ValueNoCheck("M_AttributeSetInstance_ID", M_AttributeSetInstance_ID); }/** Get Attribute Set Instance.
@return Product Attribute Set Instance */
        public int GetM_AttributeSetInstance_ID() { Object ii = Get_Value("M_AttributeSetInstance_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Product Cost Element.
@param M_CostElement_ID Product Cost Element */
        public void SetM_CostElement_ID(int M_CostElement_ID)
        {
            if (M_CostElement_ID <= 0) Set_Value("M_CostElement_ID", null);
            else
                Set_Value("M_CostElement_ID", M_CostElement_ID);
        }/** Get Product Cost Element.
@return Product Cost Element */
        public int GetM_CostElement_ID() { Object ii = Get_Value("M_CostElement_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Shipment/Receipt Line.
@param M_InOutLine_ID Line on Shipment or Receipt document */
        public void SetM_InOutLine_ID(int M_InOutLine_ID)
        {
            if (M_InOutLine_ID <= 0) Set_ValueNoCheck("M_InOutLine_ID", null);
            else
                Set_ValueNoCheck("M_InOutLine_ID", M_InOutLine_ID);
        }/** Get Shipment/Receipt Line.
@return Line on Shipment or Receipt document */
        public int GetM_InOutLine_ID() { Object ii = Get_Value("M_InOutLine_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Phys Inventory Line.
@param M_InventoryLine_ID Unique line in an Inventory document */
        public void SetM_InventoryLine_ID(int M_InventoryLine_ID)
        {
            if (M_InventoryLine_ID <= 0) Set_ValueNoCheck("M_InventoryLine_ID", null);
            else
                Set_ValueNoCheck("M_InventoryLine_ID", M_InventoryLine_ID);
        }/** Get Phys Inventory Line.
@return Unique line in an Inventory document */
        public int GetM_InventoryLine_ID() { Object ii = Get_Value("M_InventoryLine_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Locator.
@param M_Locator_ID Warehouse Locator */
        public void SetM_Locator_ID(int M_Locator_ID) { if (M_Locator_ID < 1) throw new ArgumentException("M_Locator_ID is mandatory."); Set_ValueNoCheck("M_Locator_ID", M_Locator_ID); }/** Get Locator.
@return Warehouse Locator */
        public int GetM_Locator_ID() { Object ii = Get_Value("M_Locator_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Move Line.
@param M_MovementLine_ID Inventory Move document Line */
        public void SetM_MovementLine_ID(int M_MovementLine_ID)
        {
            if (M_MovementLine_ID <= 0) Set_ValueNoCheck("M_MovementLine_ID", null);
            else
                Set_ValueNoCheck("M_MovementLine_ID", M_MovementLine_ID);
        }/** Get Move Line.
@return Inventory Move document Line */
        public int GetM_MovementLine_ID() { Object ii = Get_Value("M_MovementLine_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Product.
@param M_Product_ID Product, Service, Item */
        public void SetM_Product_ID(int M_Product_ID) { if (M_Product_ID < 1) throw new ArgumentException("M_Product_ID is mandatory."); Set_ValueNoCheck("M_Product_ID", M_Product_ID); }/** Get Product.
@return Product, Service, Item */
        public int GetM_Product_ID() { Object ii = Get_Value("M_Product_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Product Container.
@param M_ProductContainer_ID Pallet No. / Container Name */
        public void SetM_ProductContainer_ID(int M_ProductContainer_ID)
        {
            if (M_ProductContainer_ID <= 0) Set_Value("M_ProductContainer_ID", null);
            else
                Set_Value("M_ProductContainer_ID", M_ProductContainer_ID);
        }/** Get Product Container.
@return Pallet No. / Container Name */
        public int GetM_ProductContainer_ID() { Object ii = Get_Value("M_ProductContainer_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Production Line.
@param M_ProductionLine_ID Document Line representing a production */
        public void SetM_ProductionLine_ID(int M_ProductionLine_ID)
        {
            if (M_ProductionLine_ID <= 0) Set_ValueNoCheck("M_ProductionLine_ID", null);
            else
                Set_ValueNoCheck("M_ProductionLine_ID", M_ProductionLine_ID);
        }/** Get Production Line.
@return Document Line representing a production */
        public int GetM_ProductionLine_ID() { Object ii = Get_Value("M_ProductionLine_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set M_RevaluationLine_ID.
@param M_RevaluationLine_ID Revaluation Line */
        public void SetM_RevaluationLine_ID(int M_RevaluationLine_ID)
        {
            if (M_RevaluationLine_ID <= 0) Set_Value("M_RevaluationLine_ID", null);
            else
                Set_Value("M_RevaluationLine_ID", M_RevaluationLine_ID);
        }/** Get M_RevaluationLine_ID.
@return Revaluation Line */
        public int GetM_RevaluationLine_ID() { Object ii = Get_Value("M_RevaluationLine_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Inventory Transaction.
@param M_Transaction_ID Inventory Transaction */
        public void SetM_Transaction_ID(int M_Transaction_ID) { if (M_Transaction_ID < 1) throw new ArgumentException("M_Transaction_ID is mandatory."); Set_ValueNoCheck("M_Transaction_ID", M_Transaction_ID); }/** Get Inventory Transaction.
@return Inventory Transaction */
        public int GetM_Transaction_ID() { Object ii = Get_Value("M_Transaction_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Warehouse Task.
@param M_WarehouseTask_ID A Warehouse Task represents a basic warehouse operation such as putaway, picking or replenishment. */
        public void SetM_WarehouseTask_ID(int M_WarehouseTask_ID)
        {
            if (M_WarehouseTask_ID <= 0) Set_ValueNoCheck("M_WarehouseTask_ID", null);
            else
                Set_ValueNoCheck("M_WarehouseTask_ID", M_WarehouseTask_ID);
        }/** Get Warehouse Task.
@return A Warehouse Task represents a basic warehouse operation such as putaway, picking or replenishment. */
        public int GetM_WarehouseTask_ID() { Object ii = Get_Value("M_WarehouseTask_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Movement Date.
@param MovementDate Date a product was moved in or out of inventory */
        public void SetMovementDate(DateTime? MovementDate) { if (MovementDate == null) throw new ArgumentException("MovementDate is mandatory."); Set_ValueNoCheck("MovementDate", (DateTime?)MovementDate); }/** Get Movement Date.
@return Date a product was moved in or out of inventory */
        public DateTime? GetMovementDate() { return (DateTime?)Get_Value("MovementDate"); }/** Get Record ID/ColumnName
@return ID/ColumnName pair */
        public KeyNamePair GetKeyNamePair() { return new KeyNamePair(Get_ID(), GetMovementDate().ToString()); }/** Set Movement Quantity.
@param MovementQty Quantity of a product moved. */
        public void SetMovementQty(Decimal? MovementQty) { if (MovementQty == null) throw new ArgumentException("MovementQty is mandatory."); Set_ValueNoCheck("MovementQty", (Decimal?)MovementQty); }/** Get Movement Quantity.
@return Quantity of a product moved. */
        public Decimal GetMovementQty() { Object bd = Get_Value("MovementQty"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }
        /** MovementType AD_Reference_ID=189 */
        public static int MOVEMENTTYPE_AD_Reference_ID = 189;/** Customer Shipment = C- */
        public static String MOVEMENTTYPE_CustomerShipment = "C-";/** Customer Returns = C+ */
        public static String MOVEMENTTYPE_CustomerReturns = "C+";/** Inventory Out = I- */
        public static String MOVEMENTTYPE_InventoryOut = "I-";/** Inventory In = I+ */
        public static String MOVEMENTTYPE_InventoryIn = "I+";/** Inventory Revaluation = IR */
        public static String MOVEMENTTYPE_InventoryRevaluation = "IR";/** Job Work Out = J- */
        public static String MOVEMENTTYPE_JobWorkOut = "J-";/** Job Work In = J+ */
        public static String MOVEMENTTYPE_JobWorkIn = "J+";/** Movement From = M- */
        public static String MOVEMENTTYPE_MovementFrom = "M-";/** Movement To = M+ */
        public static String MOVEMENTTYPE_MovementTo = "M+";/** Production - = P- */
        public static String MOVEMENTTYPE_Production_ = "P-";/** Production + = P+ */
        public static String MOVEMENTTYPE_ProductionPlus = "P+";/** Vendor Returns = V- */
        public static String MOVEMENTTYPE_VendorReturns = "V-";/** Vendor Receipts = V+ */
        public static String MOVEMENTTYPE_VendorReceipts = "V+";/** Vendor Invoice = VI */
        public static String MOVEMENTTYPE_VendorInvoice = "VI";/** Production Order - = W- */
        public static String MOVEMENTTYPE_ProductionOrder_ = "W-";/** Production Order + = W+ */
        public static String MOVEMENTTYPE_ProductionOrderPlus = "W+";/** Is test a valid value.
@param test testvalue
@returns true if valid **/
        public bool IsMovementTypeValid(String test) { return test.Equals("C-") || test.Equals("C+") || test.Equals("I-") || test.Equals("I+") || test.Equals("IR") || test.Equals("J-") || test.Equals("J+") || test.Equals("M-") || test.Equals("M+") || test.Equals("P-") || test.Equals("P+") || test.Equals("V-") || test.Equals("V+") || test.Equals("VI") || test.Equals("W-") || test.Equals("W+"); }/** Set Movement Type.
@param MovementType Method of moving the inventory */
        public void SetMovementType(String MovementType)
        {
            if (MovementType == null) throw new ArgumentException("MovementType is mandatory"); if (!IsMovementTypeValid(MovementType))
                throw new ArgumentException("MovementType Invalid value - " + MovementType + " - Reference_ID=189 - C- - C+ - I- - I+ - IR - J- - J+ - M- - M+ - P- - P+ - V- - V+ - VI - W- - W+"); if (MovementType.Length > 2) { log.Warning("Length > 2 - truncated"); MovementType = MovementType.Substring(0, 2); }
            Set_ValueNoCheck("MovementType", MovementType);
        }/** Get Movement Type.
@return Method of moving the inventory */
        public String GetMovementType() { return (String)Get_Value("MovementType"); }/** Set Product Approx Cost .
@param ProductApproxCost Product Approx Cost  */
        public void SetProductApproxCost(Decimal? ProductApproxCost) { Set_Value("ProductApproxCost", (Decimal?)ProductApproxCost); }/** Get Product Approx Cost .
@return Product Approx Cost  */
        public Decimal GetProductApproxCost() { Object bd = Get_Value("ProductApproxCost"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set Product Cost.
@param ProductCost Product Cost */
        public void SetProductCost(Decimal? ProductCost) { Set_Value("ProductCost", (Decimal?)ProductCost); }/** Get Product Cost.
@return Product Cost */
        public Decimal GetProductCost() { Object bd = Get_Value("ProductCost"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set Treat As Discount.
@param TreatAsDiscount This checkbox indicates if an invoice is considered as discount invoice while calculating product costing. Also the system will not allow to create return to vendor invoice. */
        public void SetTreatAsDiscount(Boolean TreatAsDiscount) { Set_Value("TreatAsDiscount", TreatAsDiscount); }/** Get Treat As Discount.
@return This checkbox indicates if an invoice is considered as discount invoice while calculating product costing. Also the system will not allow to create return to vendor invoice. */
        public Boolean IsTreatAsDiscount() { Object oo = Get_Value("TreatAsDiscount"); if (oo != null) { if (oo.GetType() == typeof(bool)) return Convert.ToBoolean(oo); return "Y".Equals(oo); } return false; }/** Set Job Work Line.
@param VA143_JobWorkInOutLine_ID Job Work Line */
        public void SetVA143_JobWorkInOutLine_ID(int VA143_JobWorkInOutLine_ID)
        {
            if (VA143_JobWorkInOutLine_ID <= 0) Set_Value("VA143_JobWorkInOutLine_ID", null);
            else
                Set_Value("VA143_JobWorkInOutLine_ID", VA143_JobWorkInOutLine_ID);
        }/** Get Job Work Line.
@return Job Work Line */
        public int GetVA143_JobWorkInOutLine_ID() { Object ii = Get_Value("VA143_JobWorkInOutLine_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Asset Disposal.
@param VAFAM_AssetDisposal_ID Asset Disposal */
        public void SetVAFAM_AssetDisposal_ID(int VAFAM_AssetDisposal_ID)
        {
            if (VAFAM_AssetDisposal_ID <= 0) Set_Value("VAFAM_AssetDisposal_ID", null);
            else
                Set_Value("VAFAM_AssetDisposal_ID", VAFAM_AssetDisposal_ID);
        }/** Get Asset Disposal.
@return Asset Disposal */
        public int GetVAFAM_AssetDisposal_ID() { Object ii = Get_Value("VAFAM_AssetDisposal_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Production Order.
@param VAMFG_M_WorkOrder_ID Production Order */
        public void SetVAMFG_M_WorkOrder_ID(int VAMFG_M_WorkOrder_ID)
        {
            if (VAMFG_M_WorkOrder_ID <= 0) Set_Value("VAMFG_M_WorkOrder_ID", null);
            else
                Set_Value("VAMFG_M_WorkOrder_ID", VAMFG_M_WorkOrder_ID);
        }/** Get Production Order.
@return Production Order */
        public int GetVAMFG_M_WorkOrder_ID() { Object ii = Get_Value("VAMFG_M_WorkOrder_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Production Execution.
@param VAMFG_M_WrkOdrTransaction_ID Production Execution */
        public void SetVAMFG_M_WrkOdrTransaction_ID(int VAMFG_M_WrkOdrTransaction_ID)
        {
            if (VAMFG_M_WrkOdrTransaction_ID <= 0) Set_Value("VAMFG_M_WrkOdrTransaction_ID", null);
            else
                Set_Value("VAMFG_M_WrkOdrTransaction_ID", VAMFG_M_WrkOdrTransaction_ID);
        }/** Get Production Execution.
@return Production Execution */
        public int GetVAMFG_M_WrkOdrTransaction_ID() { Object ii = Get_Value("VAMFG_M_WrkOdrTransaction_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Production Execution Line.
@param VAMFG_M_WrkOdrTrnsctionLine_ID Production Execution Line */
        public void SetVAMFG_M_WrkOdrTrnsctionLine_ID(int VAMFG_M_WrkOdrTrnsctionLine_ID)
        {
            if (VAMFG_M_WrkOdrTrnsctionLine_ID <= 0) Set_Value("VAMFG_M_WrkOdrTrnsctionLine_ID", null);
            else
                Set_Value("VAMFG_M_WrkOdrTrnsctionLine_ID", VAMFG_M_WrkOdrTrnsctionLine_ID);
        }/** Get Production Execution Line.
@return Production Execution Line */
        public int GetVAMFG_M_WrkOdrTrnsctionLine_ID() { Object ii = Get_Value("VAMFG_M_WrkOdrTrnsctionLine_ID"); if (ii == null) return 0; return Convert.ToInt32(ii); }/** Set Credit Note.
@param VAS_IsCreditNote Credit Note */
        public void SetVAS_IsCreditNote(Boolean VAS_IsCreditNote) { Set_Value("VAS_IsCreditNote", VAS_IsCreditNote); }/** Get Credit Note.
@return Credit Note */
        public Boolean IsVAS_IsCreditNote() { Object oo = Get_Value("VAS_IsCreditNote"); if (oo != null) { if (oo.GetType() == typeof(bool)) return Convert.ToBoolean(oo); return "Y".Equals(oo); } return false; }/** Set Landed Cost.
@param VAS_IsLandedCost Landed Cost */
        public void SetVAS_IsLandedCost(Boolean VAS_IsLandedCost) { Set_Value("VAS_IsLandedCost", VAS_IsLandedCost); }/** Get Landed Cost.
@return Landed Cost */
        public Boolean IsVAS_IsLandedCost() { Object oo = Get_Value("VAS_IsLandedCost"); if (oo != null) { if (oo.GetType() == typeof(bool)) return Convert.ToBoolean(oo); return "Y".Equals(oo); } return false; }/** Set Other Product Cost.
@param VAS_LandedCost Other Product Cost */
        public void SetVAS_LandedCost(Decimal? VAS_LandedCost) { Set_Value("VAS_LandedCost", (Decimal?)VAS_LandedCost); }/** Get Other Product Cost.
@return Other Product Cost */
        public Decimal GetVAS_LandedCost() { Object bd = Get_Value("VAS_LandedCost"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }/** Set Posting Cost.
@param VAS_PostingCost Posting Cost */
        public void SetVAS_PostingCost(Decimal? VAS_PostingCost) { Set_Value("VAS_PostingCost", (Decimal?)VAS_PostingCost); }/** Get Posting Cost.
@return Posting Cost */
        public Decimal GetVAS_PostingCost() { Object bd = Get_Value("VAS_PostingCost"); if (bd == null) return Env.ZERO; return Convert.ToDecimal(bd); }
    }
}