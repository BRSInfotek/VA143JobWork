using System;
using System.Data;
using System.Text;
using VAdvantage.DataBase;
using VAdvantage.Logging;
using VAdvantage.Model;
using VAdvantage.ProcessEngine;
using VAdvantage.Utility;
using VA143.Model;
using VA143Svc.Query;   // your DBQuery.cs namespace

namespace VA143.Process
{
    /// <summary>
    /// Process Class:
    /// This process creates a Vendor Invoice from a completed Job Work InOut document.
    /// 
    /// Main Flow:
    /// 1. Validate selected Job Work InOut record
    /// 2. Ensure document is completed
    /// 3. Ensure invoice is not already created
    /// 4. Fetch linked Job Order and required setup data
    /// 5. Create Invoice Header
    /// 6. Create Invoice Lines from Job Work InOut lines
    /// 7. Link created Invoice back to Job Work InOut
    /// </summary>
    public class VA143_CreateInvoiceFromJobWork : SvrProcess
    {
        /// <summary>
        /// Stores selected Job Work InOut record ID from process context.
        /// </summary>
        private int p_VA143JobWorkInOut_ID = 0;

        /// <summary>
        /// Stores Invoice Reference parameter passed from process window.
        /// This value is saved on Invoice Header.
        /// </summary>
        private string invoiceReference = null;

        /// <summary>
        /// Prepare method is called before DoIt().
        /// 
        /// Purpose:
        /// - Reads process parameters
        /// - Stores selected record ID
        /// </summary>
        protected override void Prepare()
        {
            ProcessInfoParameter[] para = GetParameter();
            foreach (ProcessInfoParameter param in para)
            {
                string name = param.GetParameterName();
                if (param.GetParameter() == null)
                    continue;
                else if (name.Equals("InvoiceReference"))
                    invoiceReference = param.GetParameter().ToString();
                else
                    log.Log(Level.SEVERE, "Unknown Parameter: " + name);
            }

            // Get current selected record ID from process context
            p_VA143JobWorkInOut_ID = GetRecord_ID();
        }

        /// <summary>
        /// Main process execution method.
        /// 
        /// Steps:
        /// 1. Validate selected Job Work InOut document
        /// 2. Ensure document is completed
        /// 3. Ensure invoice is not already created
        /// 4. Fetch linked Job Order and supporting data
        /// 5. Create Vendor Invoice header
        /// 6. Create Vendor Invoice lines from InOut lines
        /// 7. Update Job Work InOut with created Invoice ID
        /// </summary>
        protected override string DoIt()
        {
            // Load selected Job Work InOut document
            MVA143JobWorkInOut jobWorkIssue = new MVA143JobWorkInOut(GetCtx(), p_VA143JobWorkInOut_ID, Get_TrxName());

            if (jobWorkIssue == null || jobWorkIssue.Get_ID() <= 0)
            {
                throw new Exception("No Job Work (+) document found for ID: " + p_VA143JobWorkInOut_ID);
            }

            // Validate document must be completed
            if (!"CO".Equals(jobWorkIssue.GetDocStatus()))
            {
                throw new Exception("Document is not Completed..");
            }

            // Check if invoice already created for this Job Work InOut
            if (jobWorkIssue.GetC_Invoice_ID() > 0)
            {
                MInvoice existingInvoice = new MInvoice(GetCtx(), jobWorkIssue.GetC_Invoice_ID(), Get_TrxName());
                throw new Exception("Invoice already created: " + existingInvoice.GetDocumentNo());
            }

            // Get linked Job Order ID from Job Work InOut
            int jobOrderId = Util.GetValueOfInt(jobWorkIssue.GetVA143_JobWorkOrder_ID());
            if (jobOrderId <= 0)
            {
                throw new Exception("No Job Order linked with this InOut document.");
            }

            // Fetch Price List from linked Job Order
            int priceListId = Util.GetValueOfInt(DB.ExecuteScalar(DBQuery.GetPriceListFromJobOrder(jobOrderId), null, Get_TrxName()));

            // Fetch Payment Method from Vendor
            int paymentMethod_ID = Util.GetValueOfInt(DB.ExecuteScalar(DBQuery.GetPaymentMethodFromVendor(jobWorkIssue.GetC_BPartner_ID()), null, Get_TrxName()));

            // Fetch default Conversion Type
            string sql = "SELECT MIN(C_ConversionType_ID) FROM C_ConversionType WHERE IsDefault='Y'";
            int C_ConversionType_ID = Util.GetValueOfInt(DB.ExecuteScalar(sql, null, null));

            // Validate Price List must exist
            if (priceListId <= 0)
            {
                throw new Exception("No valid Price List found in Job Order.");
            }

            // Fetch Sales Representative from Job Work InOut
            int salesRepId = jobWorkIssue.GetAD_User_ID();
            if (salesRepId <= 0)
            {
                throw new Exception("No valid Sales Representative found in context.");
            }

            // Fetch Vendor Invoice Document Type
            int vendorInvoiceDocType = GetVendorInvoiceDocType();
            if (vendorInvoiceDocType <= 0)
            {
                throw new Exception("No valid Vendor Invoice Document Type found.");
            }

            // ==========================================================
            // Create Vendor Invoice Header
            // ==========================================================
            MInvoice vendorInvoice = new MInvoice(GetCtx(), 0, Get_TrxName());

            vendorInvoice.SetC_DocTypeTarget_ID(vendorInvoiceDocType);
            vendorInvoice.SetC_BPartner_ID(jobWorkIssue.GetC_BPartner_ID());
            vendorInvoice.SetC_BPartner_Location_ID(jobWorkIssue.GetC_BPartner_Location_ID());
            vendorInvoice.SetDateInvoiced(jobWorkIssue.GetMovementDate());
            vendorInvoice.SetIsSOTrx(false); // Vendor Invoice
            vendorInvoice.SetSalesRep_ID(salesRepId);
            vendorInvoice.SetM_PriceList_ID(priceListId);

            // Store reference back to Job Work InOut
            vendorInvoice.Set_ValueNoCheck("VA143_JobWorkInOut_ID", p_VA143JobWorkInOut_ID);

            // Save process parameter value on invoice
            vendorInvoice.Set_ValueNoCheck("InvoiceReference", invoiceReference);

            // Set Payment Method
            if (paymentMethod_ID > 0)
            {
                vendorInvoice.SetVA009_PaymentMethod_ID(paymentMethod_ID);
            }
            else
            {
                // If vendor payment method not found, assign first available payment method
                paymentMethod_ID = Util.GetValueOfInt(DB.ExecuteScalar("SELECT MIN(VA009_PaymentMethod_ID) AS VA009_PaymentMethod_ID FROM VA009_PaymentMethod"));
                vendorInvoice.SetVA009_PaymentMethod_ID(paymentMethod_ID);
            }

            // Set Conversion Type if found
            if (C_ConversionType_ID > 0)
            {
                vendorInvoice.SetC_ConversionType_ID(C_ConversionType_ID);
            }

            //vendorInvoice.Set_ValueNoCheck("C_JobOrder_ID", jobOrderId);
            //vendorInvoice.Set_ValueNoCheck("M_Inout_ID", p_M_Inout_ID);

            //if (!string.IsNullOrEmpty(documentNo))
            //{
            //    vendorInvoice.Set_ValueNoCheck("VendorInvoiceNo", documentNo);
            //}

            // Set initial document status/action
            vendorInvoice.SetDocStatus("DR");
            vendorInvoice.SetDocAction("CO");

            // Save Invoice Header
            vendorInvoice.Save();

            int vendorInvoiceID = vendorInvoice.Get_ID();

            // Create Invoice Lines from Job Work InOut lines
            CreateInvoiceLines(vendorInvoiceID, jobWorkIssue.Get_ID());

            // Update Job Work InOut with created Invoice ID
            DB.ExecuteQuery(DBQuery.UpdateInvoiceInInOut(vendorInvoiceID, p_VA143JobWorkInOut_ID), null, Get_TrxName());

            return "Vendor Invoice Created: " + vendorInvoice.GetDocumentNo();
        }

        /// <summary>
        /// Creates Invoice Lines from Job Work InOut Lines.
        /// 
        /// Logic:
        /// - Reads Job Work InOut lines
        /// - Only creates invoice line if C_Charge_ID exists
        /// - Fetches charge amount from linked Job Order Line
        /// - Sets quantity, charge, price and references
        /// - Saves invoice line
        /// </summary>
        private void CreateInvoiceLines(int vendorInvoiceID, int jobWorkIssueID)
        {
            DataSet ds = DB.ExecuteDataset(DBQuery.GetInOutLines(jobWorkIssueID), null, Get_TrxName());

            if (ds == null || ds.Tables[0].Rows.Count == 0)
                return;

            // Loop through all Job Work InOut lines
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                int chargeID = Util.GetValueOfInt(dr["C_Charge_ID"]);

                // Skip lines where no charge exists
                if (chargeID <= 0)
                    continue;

                int uomId = Util.GetValueOfInt(dr["C_UOM_ID"]);
                int lineNo = Util.GetValueOfInt(dr["Line"]);
                decimal qty = Util.GetValueOfDecimal(dr["MovementQty"]);
                int jobOrderLineId = Util.GetValueOfInt(dr["VA143_JobWorkOrderLine_ID"]);
                int mJobWorkInOutLine_ID = Util.GetValueOfInt(dr["VA143_JobWorkInOutLine_ID"]);

                // Fetch charge amount from linked Job Work Order Line
                decimal chargeAmt = GetChargeAmountFromJobOrderLine(mJobWorkInOutLine_ID);
                if (chargeAmt == 0)
                {
                    throw new Exception("No Charge Amount found for Job Order Line ID: " + mJobWorkInOutLine_ID);
                }

                // Create new Invoice Line
                MInvoiceLine invoiceLine = new MInvoiceLine(GetCtx(), 0, Get_TrxName());

                // Load linked Job Work Order Line (currently not used directly, but available if needed)
                MVA143JobWorkOrderLine jol = new MVA143JobWorkOrderLine(GetCtx(), jobOrderLineId, null);

                // Set invoice line values
                invoiceLine.SetC_Invoice_ID(vendorInvoiceID);
                invoiceLine.SetC_UOM_ID(uomId);
                //invoiceLine.SetM_InOutLine_ID(mJobWorkInOutLine_ID);
                invoiceLine.SetLine(lineNo);
                invoiceLine.SetQtyEntered(qty);
                invoiceLine.SetC_Charge_ID(chargeID);
                invoiceLine.SetPriceActual(chargeAmt);
                invoiceLine.SetPriceEntered(chargeAmt);

                // Link invoice line back to Job Work InOut Line
                invoiceLine.Set_ValueNoCheck("VA143_JobWorkInOutLine_ID", mJobWorkInOutLine_ID);

                //invoiceLine.Set_ValueNoCheck("VA143_JobWorkOrderLine_ID", jobOrderLineId);
                //invoiceLine.SetC_Tax_ID(jol.GetC_Tax_ID());

                // Save Invoice Line
                invoiceLine.Save();
            }
        }

        /// <summary>
        /// Returns Charge Amount for a given Job Work InOut Line.
        /// 
        /// Used while creating invoice lines to fetch billing amount.
        /// </summary>
        private decimal GetChargeAmountFromJobOrderLine(int JobWorkInOutLine_ID)
        {
            object val = DB.ExecuteScalar(DBQuery.GetChargeAmountFromJobOrderLine(JobWorkInOutLine_ID), null, Get_TrxName());
            return Util.GetValueOfDecimal(val);
        }

        /// <summary>
        /// Returns Vendor Invoice Document Type ID for current client.
        /// Used while creating Invoice Header.
        /// </summary>
        private int GetVendorInvoiceDocType()
        {
            object val = DB.ExecuteScalar(DBQuery.GetVendorInvoiceDocType(GetAD_Client_ID()), null, Get_TrxName());
            return Util.GetValueOfInt(val);
        }

        /// <summary>
        /// Checks whether Job Work InOut has any lines with Charges.
        /// 
        /// Returns:
        /// - true  = charges exist
        /// - false = no charges exist
        /// 
        /// Note:
        /// This method is currently not used in DoIt(), but can be useful for future validations.
        /// </summary>
        private bool HasCharges(int inOutId)
        {
            int count = Util.GetValueOfInt(DB.ExecuteScalar(DBQuery.HasCharges(inOutId), null, Get_TrxName()));
            return count > 0;
        }
    }
}