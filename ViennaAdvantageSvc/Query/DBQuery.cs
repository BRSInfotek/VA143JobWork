using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VA143Svc.Query
{
    /// <summary>
    /// Utility Query Class:
    /// This class contains reusable SQL query methods
    /// used across VA143 Job Work processes.
    ///
    /// Purpose:
    /// - Centralize SQL statements
    /// - Avoid hardcoding queries inside process classes
    /// - Improve maintainability and reuse
    /// </summary>
    public class DBQuery
    {
        /// <summary>
        /// Returns query to fetch Price List ID
        /// from Job Work Order.
        /// </summary>
        public static string GetPriceListFromJobOrder(int jobOrderId)
        {
            return "SELECT M_PriceList_ID FROM VA143_JobWorkOrder WHERE VA143_JobWorkOrder_ID=" + jobOrderId;
        }

        /// <summary>
        /// Returns query to fetch Vendor Invoice Document Type
        /// for given client.
        ///
        /// DocBaseType = 'API' (AP Invoice)
        /// </summary>
        public static string GetVendorInvoiceDocType(int clientId)
        {
            return "SELECT C_DocType_ID FROM C_DocType WHERE DocBaseType='API' AND AD_Client_ID=" + clientId;
        }

        /// <summary>
        /// Returns query to check whether Job Work InOut lines
        /// contain any valid Charges.
        ///
        /// Used for validation before invoice creation.
        /// </summary>
        public static string HasCharges(int inOutId)
        {
            return "SELECT COUNT(*) FROM VA143_JobWorkInOutLine WHERE VA143_JobWorkInOut_ID=" + inOutId + " AND C_Charge_ID IS NOT NULL AND C_Charge_ID > 0";
        }

        /// <summary>
        /// Returns query to fetch Job Work InOut lines
        /// for given Job Work InOut header.
        ///
        /// Used while creating Vendor Invoice lines.
        /// </summary>
        public static string GetInOutLines(int inOutId)
        {
            return @"SELECT VA143_JobWorkInOutLine_ID, M_Product_ID, C_UOM_ID, Line, MovementQty, C_Charge_ID, VA143_JobWorkOrderLine_ID
                     FROM VA143_JobWorkInOutLine WHERE VA143_JobWorkInOut_ID=" + inOutId;
        }

        /// <summary>
        /// Returns query to fetch Charge Amount / Price
        /// from Job Work InOut Line.
        ///
        /// Used while creating Vendor Invoice line amount.
        /// </summary>
        public static string GetChargeAmountFromJobOrderLine(int JobWorkInOutLine_ID)
        {
            return "SELECT Price FROM VA143_JobWorkInOutLine WHERE VA143_JobWorkInOutLine_ID=" + JobWorkInOutLine_ID;
        }

        /// <summary>
        /// Returns query to update Job Work InOut
        /// with created Invoice ID.
        ///
        /// Used after Vendor Invoice creation.
        /// </summary>
        public static string UpdateInvoiceInInOut(int invoiceId, int inOutId)
        {
            return "UPDATE VA143_JobWorkInOut SET C_Invoice_ID=" + invoiceId + " WHERE VA143_JobWorkInOut_ID=" + inOutId;
        }

        /// <summary>
        /// Returns query to fetch Job Work Requisition header details.
        ///
        /// Used while generating Job Work Order from Requisition.
        /// </summary>
        public static string GetRequisitionHeader(int reqId)
        {
            return "SELECT AD_User_ID, M_Warehouse_ID, VA143_PriorityRule, VA143_JobOrderType, VA143_DocumentDate, VA143_RequiredDate, M_PriceList_ID FROM VA143_JobWorkRequisition WHERE VA143_JobWorkRequisition_ID=" + reqId;
        }

        /// <summary>
        /// Returns query to fetch all Requisition Lines
        /// for given Job Work Requisition.
        ///
        /// Used while generating Job Work Order Lines.
        /// </summary>
        public static string GetRequisitionLines(int reqId)
        {
            return "SELECT * FROM VA143_JobWorkRequisitionLine WHERE VA143_JobWorkRequisition_ID=" + reqId;
        }

        /// <summary>
        /// Returns query to fetch default Conversion Type ID.
        ///
        /// Used in Job Work Order, Job Work InOut, and Invoice creation.
        /// </summary>
        public static string GetDefaultConversionType()
        {
            return "SELECT MIN(C_ConversionType_ID) FROM C_ConversionType WHERE IsDefault='Y'";
        }

        /// <summary>
        /// Returns query to fetch Currency ID
        /// from Price List.
        ///
        /// Used while setting currency on Job Work Order / Invoice.
        /// </summary>
        public static string GetCurrencyFromPriceList(int priceListId)
        {
            return "SELECT C_Currency_ID FROM M_PriceList WHERE M_PriceList_ID=" + priceListId;
        }

        /// <summary>
        /// Returns query to fetch Document Type ID
        /// for Job Work Order.
        ///
        /// DocBaseType = 'JWO'
        /// </summary>
        public static string GetJobWorkOrderDocType()
        {
            return "SELECT C_DocType_ID FROM C_DocType WHERE DocBaseType='JWO'";
        }

        //public static string IsJobOrderAlreadyCreated(int reqId)
        //{
        //    return "SELECT COUNT(*) FROM VA143_JobWorkOrder WHERE VA143_JobWorkRequisition_ID=" + reqId;
        //}

        /// <summary>
        /// Returns query to check whether Job Work Order
        /// is already created for given Requisition.
        ///
        /// Logic:
        /// - Checks Job Work Order Line linked with Requisition Line
        /// - Prevents duplicate Job Work Order generation
        /// </summary>
        public static string IsJobOrderAlreadyCreated(int reqId)
        {
            return "SELECT COUNT(*) FROM VA143_JobWorkOrderLine jol " +
                "JOIN VA143_JobWorkRequisitionLine jrl ON (jol.VA143_JobWorkRequisitionLine_ID=jrl.VA143_JobWorkRequisitionLine_ID) WHERE jrl.VA143_JobWorkRequisition_ID=" + reqId;
        }

        /// <summary>
        /// Returns query for Quantity Conversion.
        ///
        /// Currently placeholder logic:
        /// - Returns same quantity
        /// - No actual UOM conversion logic applied
        ///
        /// Note:
        /// Java logic kept as-is (no change).
        /// </summary>
        public static string ConvertQty(int productId, int uomId, decimal qty)
        {
            return "SELECT " + qty + ""; // Placeholder: same Java logic kept (no change)
        }

        /// <summary>
        /// Returns query to fetch Tax ID
        /// based on Charge ID using database function.
        ///
        /// Used while creating Job Work Order Line tax.
        /// </summary>
        public static string GetTaxBasedOnCharge(int chargeId)
        {
            return "SELECT UtilTax.getTaxIDBasedOnCharge(" + chargeId + ")";
        }

        /// <summary>
        /// Returns query to fetch Tax Rate
        /// for given Tax ID.
        ///
        /// Used while calculating tax amount on lines.
        /// </summary>
        public static string GetTaxRate(int taxId)
        {
            return "SELECT Rate FROM C_Tax WHERE C_Tax_ID=" + taxId;
        }

        /// <summary>
        /// Returns query to fetch Payment Method
        /// from Vendor / Business Partner.
        ///
        /// Used while creating Vendor Invoice.
        /// </summary>
        public static string GetPaymentMethodFromVendor(int bPartnerID)
        {
            return "SELECT VA009_PO_PaymentMethod_ID FROM C_BPartner WHERE C_BPartner_ID=" + bPartnerID;
        }
    }
}