using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VA143Svc.Query
{
    public class DBQuery
    {
        public static string GetPriceListFromJobOrder(int jobOrderId)
        {
            return "SELECT M_PriceList_ID FROM VA143_JobWorkOrder WHERE VA143_JobWorkOrder_ID=" + jobOrderId;
        }

        public static string GetVendorInvoiceDocType(int clientId)
        {
            return "SELECT C_DocType_ID FROM C_DocType WHERE DocBaseType='API' AND AD_Client_ID=" + clientId;
        }

        public static string HasCharges(int inOutId)
        {
            return "SELECT COUNT(*) FROM VA143_JobWorkInOutLine WHERE VA143_JobWorkInOut_ID=" + inOutId + " AND C_Charge_ID IS NOT NULL AND C_Charge_ID > 0";
        }

        public static string GetInOutLines(int inOutId)
        {
            return @"SELECT VA143_JobWorkInOutLine_ID, M_Product_ID, C_UOM_ID, Line, MovementQty, C_Charge_ID, VA143_JobWorkOrderLine_ID
                     FROM VA143_JobWorkInOutLine WHERE VA143_JobWorkInOut_ID=" + inOutId;
        }

        public static string GetChargeAmountFromJobOrderLine(int JobWorkInOutLine_ID)
        {
            return "SELECT Price FROM VA143_JobWorkInOutLine WHERE VA143_JobWorkInOutLine_ID=" + JobWorkInOutLine_ID;
        }

        public static string UpdateInvoiceInInOut(int invoiceId, int inOutId)
        {
            return "UPDATE VA143_JobWorkInOut SET C_Invoice_ID=" + invoiceId + " WHERE VA143_JobWorkInOut_ID=" + inOutId;
        }

        public static string GetRequisitionHeader(int reqId)
        {
            return "SELECT AD_User_ID, M_Warehouse_ID, VA143_PriorityRule, VA143_JobOrderType, VA143_DocumentDate, VA143_RequiredDate, M_PriceList_ID FROM VA143_JobWorkRequisition WHERE VA143_JobWorkRequisition_ID=" + reqId;
        }

        public static string GetRequisitionLines(int reqId)
        {
            return "SELECT * FROM VA143_JobWorkRequisitionLine WHERE VA143_JobWorkRequisition_ID=" + reqId;
        }

        public static string GetDefaultConversionType()
        {
            return "SELECT MIN(C_ConversionType_ID) FROM C_ConversionType WHERE IsDefault='Y'";
        }

        public static string GetCurrencyFromPriceList(int priceListId)
        {
            return "SELECT C_Currency_ID FROM M_PriceList WHERE M_PriceList_ID=" + priceListId;
        }

        public static string GetJobWorkOrderDocType()
        {
            return "SELECT C_DocType_ID FROM C_DocType WHERE DocBaseType='JWO'";
        }

        //public static string IsJobOrderAlreadyCreated(int reqId)
        //{
        //    return "SELECT COUNT(*) FROM VA143_JobWorkOrder WHERE VA143_JobWorkRequisition_ID=" + reqId;
        //}

        public static string IsJobOrderAlreadyCreated(int reqId)
        {
            return "SELECT COUNT(*) FROM VA143_JobWorkOrderLine jol " +
                "JOIN VA143_JobWorkRequisitionLine jrl ON (jol.VA143_JobWorkRequisitionLine_ID=jrl.VA143_JobWorkRequisitionLine_ID) WHERE jrl.VA143_JobWorkRequisition_ID=" + reqId;
        }

        public static string ConvertQty(int productId, int uomId, decimal qty)
        {
            return "SELECT " + qty + ""; // Placeholder: same Java logic kept (no change)
        }

        public static string GetTaxBasedOnCharge(int chargeId)
        {
            return "SELECT UtilTax.getTaxIDBasedOnCharge(" + chargeId + ")";
        }

        public static string GetTaxRate(int taxId)
        {
            return "SELECT Rate FROM C_Tax WHERE C_Tax_ID=" + taxId;
        }
        public static string GetPaymentTermFromVendor(int bPartnerID)
        {
            return "SELECT VA009_PO_PaymentMethod_ID FROM C_BPartner WHERE C_BPartner_ID=" + bPartnerID;
        }
    }
}
