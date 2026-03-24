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
    public class VA143_CreateInvoiceFromJobWork : SvrProcess
    {
        //private string documentNo = null;
        private int p_VA143JobWorkInOut_ID = 0;
        private string invoiceReference = null;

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
            p_VA143JobWorkInOut_ID = GetRecord_ID();
        }

        protected override string DoIt()
        {

           
            MVA143JobWorkInOut jobWorkIssue = new MVA143JobWorkInOut(GetCtx(), p_VA143JobWorkInOut_ID, Get_TrxName());
            if (jobWorkIssue == null || jobWorkIssue.Get_ID() <= 0)
            {
                throw new Exception("No Job Work (+) document found for ID: " + p_VA143JobWorkInOut_ID);
            }

            
            if (!"CO".Equals(jobWorkIssue.GetDocStatus()))
            {
                throw new Exception("Document is not Completed..");
            }

            // Check if invoice already created
            if (jobWorkIssue.GetC_Invoice_ID() > 0)
            {
                MInvoice existingInvoice = new MInvoice(GetCtx(), jobWorkIssue.GetC_Invoice_ID(), Get_TrxName());
                throw new Exception("Invoice already created: " + existingInvoice.GetDocumentNo());
            }

            // Get linked Job Order ID
            int jobOrderId = Util.GetValueOfInt(jobWorkIssue.GetVA143_JobWorkOrder_ID());
            if (jobOrderId <= 0)
            {
                throw new Exception("No Job Order linked with this InOut document.");
            }

            // Get Price List from Job Order
            int priceListId = Util.GetValueOfInt(DB.ExecuteScalar(DBQuery.GetPriceListFromJobOrder(jobOrderId), null, Get_TrxName()));
            int paymentMethod_ID = Util.GetValueOfInt(DB.ExecuteScalar(DBQuery.GetPaymentMethodFromVendor(jobWorkIssue.GetC_BPartner_ID()), null, Get_TrxName()));
            string sql = "SELECT MIN(C_ConversionType_ID) FROM C_ConversionType WHERE IsDefault='Y'";

            int C_ConversionType_ID = Util.GetValueOfInt(DB.ExecuteScalar(sql, null, null));

            if (priceListId <= 0)
            {
                throw new Exception("No valid Price List found in Job Order.");
            }

            int salesRepId = jobWorkIssue.GetAD_User_ID(); // Env.GetAD_User_ID(GetCtx());
            if (salesRepId <= 0)
            {
                throw new Exception("No valid Sales Representative found in context.");
            }

            int vendorInvoiceDocType = GetVendorInvoiceDocType();
            if (vendorInvoiceDocType <= 0)
            {
                throw new Exception("No valid Vendor Invoice Document Type found.");
            }

            // Create Invoice Header
            MInvoice vendorInvoice = new MInvoice(GetCtx(), 0, Get_TrxName());
            vendorInvoice.SetC_DocTypeTarget_ID(vendorInvoiceDocType);
            vendorInvoice.SetC_BPartner_ID(jobWorkIssue.GetC_BPartner_ID());
            vendorInvoice.SetC_BPartner_Location_ID(jobWorkIssue.GetC_BPartner_Location_ID());
            vendorInvoice.SetDateInvoiced(jobWorkIssue.GetMovementDate());
            vendorInvoice.SetIsSOTrx(false);
            vendorInvoice.SetSalesRep_ID(salesRepId);
            vendorInvoice.SetM_PriceList_ID(priceListId);
            vendorInvoice.Set_ValueNoCheck("VA143_JobWorkInOut_ID", p_VA143JobWorkInOut_ID);
            vendorInvoice.Set_ValueNoCheck("InvoiceReference", invoiceReference);
            if (paymentMethod_ID > 0)
            {
                vendorInvoice.SetVA009_PaymentMethod_ID(paymentMethod_ID);
            }
            else {
                paymentMethod_ID = Util.GetValueOfInt(DB.ExecuteScalar("SELECT MIN(VA009_PaymentMethod_ID) AS VA009_PaymentMethod_ID FROM VA009_PaymentMethod"));
                vendorInvoice.SetVA009_PaymentMethod_ID(paymentMethod_ID);
            }
            if(C_ConversionType_ID > 0)
            {
                vendorInvoice.SetC_ConversionType_ID(C_ConversionType_ID);
            }
            
            //vendorInvoice.Set_ValueNoCheck("C_JobOrder_ID", jobOrderId);
            //vendorInvoice.Set_ValueNoCheck("M_Inout_ID", p_M_Inout_ID);

            //if (!string.IsNullOrEmpty(documentNo))
            //{
            //    vendorInvoice.Set_ValueNoCheck("VendorInvoiceNo", documentNo);
            //}

            vendorInvoice.SetDocStatus("DR");
            vendorInvoice.SetDocAction("CO");
            vendorInvoice.Save();
            //vendorInvoice.SaveEx();

            int vendorInvoiceID = vendorInvoice.Get_ID();

            CreateInvoiceLines(vendorInvoiceID, jobWorkIssue.Get_ID());

            // Link invoice to InOut
            DB.ExecuteQuery(DBQuery.UpdateInvoiceInInOut(vendorInvoiceID, p_VA143JobWorkInOut_ID), null, Get_TrxName());

            return "Vendor Invoice Created: " + vendorInvoice.GetDocumentNo();
        }

        private void CreateInvoiceLines(int vendorInvoiceID, int jobWorkIssueID)
        {
            DataSet ds = DB.ExecuteDataset(DBQuery.GetInOutLines(jobWorkIssueID), null, Get_TrxName());
            if (ds == null || ds.Tables[0].Rows.Count == 0)
                return;

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                int chargeID = Util.GetValueOfInt(dr["C_Charge_ID"]);
                if (chargeID <= 0)
                    continue;

                int uomId = Util.GetValueOfInt(dr["C_UOM_ID"]);
                int lineNo = Util.GetValueOfInt(dr["Line"]);
                decimal qty = Util.GetValueOfDecimal(dr["MovementQty"]);
                int jobOrderLineId = Util.GetValueOfInt(dr["VA143_JobWorkOrderLine_ID"]);
                int mJobWorkInOutLine_ID = Util.GetValueOfInt(dr["VA143_JobWorkInOutLine_ID"]);

                decimal chargeAmt = GetChargeAmountFromJobOrderLine(mJobWorkInOutLine_ID);
                if (chargeAmt == 0)
                {
                    throw new Exception("No Charge Amount found for Job Order Line ID: " + mJobWorkInOutLine_ID);
                }

                MInvoiceLine invoiceLine = new MInvoiceLine(GetCtx(), 0, Get_TrxName());
                MVA143JobWorkOrderLine jol = new MVA143JobWorkOrderLine(GetCtx(), jobOrderLineId, null);

                invoiceLine.SetC_Invoice_ID(vendorInvoiceID);
                invoiceLine.SetC_UOM_ID(uomId);
                //invoiceLine.SetM_InOutLine_ID(mJobWorkInOutLine_ID);
                invoiceLine.SetLine(lineNo);
                invoiceLine.SetQtyEntered(qty);
                invoiceLine.SetC_Charge_ID(chargeID);
                invoiceLine.SetPriceActual(chargeAmt);
                invoiceLine.SetPriceEntered(chargeAmt);
                invoiceLine.Set_ValueNoCheck("VA143_JobWorkInOutLine_ID", mJobWorkInOutLine_ID);
                //invoiceLine.Set_ValueNoCheck("VA143_JobWorkOrderLine_ID", jobOrderLineId);
               // invoiceLine.SetC_Tax_ID(jol.GetC_Tax_ID());
                //invoiceLine.SaveEx();
                invoiceLine.Save();
            }
        }

        private decimal GetChargeAmountFromJobOrderLine(int JobWorkInOutLine_ID)
        {
            object val = DB.ExecuteScalar(DBQuery.GetChargeAmountFromJobOrderLine(JobWorkInOutLine_ID), null, Get_TrxName());
            return Util.GetValueOfDecimal(val);
        }

        private int GetVendorInvoiceDocType()
        {
            object val = DB.ExecuteScalar(DBQuery.GetVendorInvoiceDocType(GetAD_Client_ID()), null, Get_TrxName());
            return Util.GetValueOfInt(val);
        }

        private bool HasCharges(int inOutId)
        {
            int count = Util.GetValueOfInt(DB.ExecuteScalar(DBQuery.HasCharges(inOutId), null, Get_TrxName()));
            return count > 0;
        }
    }
}
