using Newtonsoft.Json;
using System.Web.Mvc;
using VAdvantage.Utility;
using VA143.Models;

namespace VA143.Controllers
{
    /// <summary>
    /// Controller Class:
    /// This controller provides AJAX / JSON endpoints
    /// for Job Work Requisition related UI interactions.
    ///
    /// Purpose:
    /// - Fetch Job Order Type
    /// - Fetch UOM Precision
    /// - Fetch Product related values
    ///
    /// These methods are generally used in front-end callouts / forms / windows.
    /// </summary>
    public class VA143JobWorkRequisitionController : Controller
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
        /// Fetch Job Order Type from Job Work Requisition.
        ///
        /// Input:
        /// - fields = Job Work Requisition ID
        ///
        /// Returns:
        /// - JSON containing Job Order Type
        ///
        /// Used in UI when Job Work Requisition is selected.
        /// </summary>
        public JsonResult GetJobOrderType(string fields)
        {
            string retJSON = "";

            // Check if application context exists in session
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;

                // Create model instance
                VA143JobWorkRequisitionModel obj = new VA143JobWorkRequisitionModel();

                // Fetch data and serialize into JSON
                retJSON = JsonConvert.SerializeObject(
                    obj.GetJobOrderType(ctx, Util.GetValueOfInt(fields))
                );
            }

            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Fetch Standard Precision for selected UOM.
        ///
        /// Input:
        /// - fields = C_UOM_ID
        ///
        /// Returns:
        /// - JSON containing UOM Precision
        ///
        /// Used for quantity rounding / decimal precision handling in UI.
        /// </summary>
        public JsonResult GetUOMPrecision(string fields)
        {
            string retJSON = "";

            // Check if application context exists in session
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;

                // Create model instance
                VA143JobWorkRequisitionModel obj = new VA143JobWorkRequisitionModel();

                // Fetch data and serialize into JSON
                retJSON = JsonConvert.SerializeObject(
                    obj.GetUOMPrecision(ctx, Util.GetValueOfInt(fields))
                );
            }

            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Fetch Product related values.
        ///
        /// Input:
        /// - fields = M_Product_ID
        ///
        /// Returns:
        /// - JSON containing:
        ///   - C_UOM_ID
        ///   - M_BOM_ID
        ///
        /// Used when Product is selected in Job Work Requisition Line.
        /// </summary>
        public JsonResult GetFromProduct(string fields)
        {
            string retJSON = "";

            // Check if application context exists in session
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;

                // Create model instance
                VA143JobWorkRequisitionModel obj = new VA143JobWorkRequisitionModel();

                // Fetch data and serialize into JSON
                retJSON = JsonConvert.SerializeObject(
                    obj.GetFromProduct(ctx, Util.GetValueOfInt(fields))
                );
            }

            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }
    }
}