using Newtonsoft.Json;
using System.Web.Mvc;
using VAdvantage.Utility;
using VA143.Models;

namespace VA143.Controllers
{
    /// <summary>
    /// Controller Class:
    /// This controller provides AJAX / JSON endpoints
    /// for Job Work Order related UI interactions.
    ///
    /// Purpose:
    /// - Fetch Job Work Requisition header details
    /// - Fetch Job Work Requisition Line details
    /// - Fetch Document Type details
    /// - Fetch Tax Rate
    /// - Update Component Quantities
    /// - Fetch Charge Tax
    ///
    /// These actions are typically used from front-end callouts / forms / windows.
    /// </summary>
    public class VA143JobWorkOrderController : Controller
    {
        /// <summary>
        /// Default Index Action.
        ///
        /// Used when controller route is opened directly.
        /// </summary>
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Fetch Job Work Requisition header details.
        ///
        /// Input:
        /// - fields = Job Work Requisition ID
        ///
        /// Returns:
        /// - JSON containing requisition header values
        ///
        /// Used when Job Work Requisition is selected in UI.
        /// </summary>
        public JsonResult GetJobWorkRequisition(string fields)
        {
            string retJSON = "";

            // Check if application context exists in session
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;

                // Create model instance
                VA143JobWorkOrderModel obj = new VA143JobWorkOrderModel();

                // Fetch data and serialize into JSON
                retJSON = JsonConvert.SerializeObject(
                    obj.GetJobWorkRequisition(ctx, Util.GetValueOfInt(fields))
                );
            }

            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Fetch Job Work Requisition Line details.
        ///
        /// Input:
        /// - fields = Job Work Requisition Line ID
        ///
        /// Returns:
        /// - JSON containing requisition line values
        ///
        /// Used when requisition line is selected in UI.
        /// </summary>
        public JsonResult GetJobWorkRequisitionLine(string fields)
        {
            string retJSON = "";

            // Check if application context exists in session
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;

                // Create model instance
                VA143JobWorkOrderModel obj = new VA143JobWorkOrderModel();

                // Fetch data and serialize into JSON
                retJSON = JsonConvert.SerializeObject(
                    obj.GetJobWorkRequisitionLine(ctx, Util.GetValueOfInt(fields))
                );
            }

            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Fetch Document Type details.
        ///
        /// Input:
        /// - fields = Document Type ID
        ///
        /// Returns:
        /// - JSON containing document type related values
        ///
        /// Used to identify Job Work related document types.
        /// </summary>
        public JsonResult GetDocumentType(string fields)
        {
            string retJSON = "";

            // Check if application context exists in session
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;

                // Create model instance
                VA143JobWorkOrderModel obj = new VA143JobWorkOrderModel();

                // Fetch data and serialize into JSON
                retJSON = JsonConvert.SerializeObject(
                    obj.GetDocumentType(ctx, Util.GetValueOfInt(fields))
                );
            }

            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Fetch Tax Rate for given Tax ID.
        ///
        /// Input:
        /// - fields = comma separated values
        ///   Example: "C_Tax_ID"
        ///
        /// Returns:
        /// - JSON containing Tax Rate
        ///
        /// Used when tax is selected or recalculated in UI.
        /// </summary>
        public JsonResult GetTaxRate(string fields)
        {
            string retJSON = "";

            // Check if application context exists in session
            if (Session["ctx"] != null)
            {
                // Split incoming parameters
                string[] param = fields.Split(',');

                Ctx ctx = Session["ctx"] as Ctx;

                // Create model instance
                VA143JobWorkOrderModel obj = new VA143JobWorkOrderModel();

                // Fetch data and serialize into JSON
                retJSON = JsonConvert.SerializeObject(
                    obj.GetTaxRate(ctx, Util.GetValueOfInt(param[0]))
                );
            }

            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Update Component Quantities based on converted quantity.
        ///
        /// Input:
        /// - fields = comma separated values
        ///   Example: "JobWorkOrderLineID,ConvertedQty"
        ///
        /// Returns:
        /// - Empty JSON response
        ///
        /// Used when quantity changes and component quantities
        /// need to be recalculated.
        /// </summary>
        public JsonResult UpdateComponentQty(string fields)
        {
            // Check if application context exists in session
            if (Session["ctx"] != null)
            {
                // Split incoming parameters
                string[] param = fields.Split(',');

                Ctx ctx = Session["ctx"] as Ctx;

                // Create model instance
                VA143JobWorkOrderModel obj = new VA143JobWorkOrderModel();

                // Update component converted quantities
                obj.UpdateComponentQuantities(ctx,
                    Util.GetValueOfInt(param[0]),
                    Util.GetValueOfDecimal(param[1]));
            }

            return Json("", JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Fetch Tax linked with selected Charge.
        ///
        /// Input:
        /// - fields = Charge ID
        ///
        /// Returns:
        /// - JSON containing Charge Tax ID
        ///
        /// Used when Charge is selected in Job Work Order line.
        /// </summary>
        public JsonResult GetChargeTax(string fields)
        {
            string retJSON = "";

            // Check if application context exists in session
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;

                // Create model instance
                VA143JobWorkOrderModel obj = new VA143JobWorkOrderModel();

                // Fetch data and serialize into JSON
                retJSON = JsonConvert.SerializeObject(
                    obj.GetChargeTax(ctx, Util.GetValueOfInt(fields))
                );
            }

            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }
    }
}