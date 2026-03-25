using CoreLibrary.DataBase;
using Newtonsoft.Json;
using System;
using System.Web.Mvc;
using VA143.Models;
using VAdvantage.Utility;

namespace VA143.Controllers
{
    /// <summary>
    /// Controller Class:
    /// This controller provides AJAX / JSON endpoints
    /// for Job Work InOut related UI interactions.
    ///
    /// Purpose:
    /// - Fetch Job Work Order details
    /// - Fetch Job Work Order Line details
    /// - Fetch Component Line details
    /// - Fetch Business Partner related values
    ///
    /// These methods are generally called from front-end callouts / forms / windows.
    /// </summary>
    public class VA143JobWorkInoutController : Controller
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
        /// Fetch details from Job Work Order.
        ///
        /// Input:
        /// - fields = Job Work Order ID
        ///
        /// Returns:
        /// - JSON containing Job Work Order related values
        ///
        /// Used in UI when Job Work Order is selected.
        /// </summary>
        public JsonResult GetFromJobWorkOrder(string fields)
        {
            string retJSON = "";

            // Check if application context exists in session
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;

                // Create model instance
                VA143JobWorkInoutModel obj = new VA143JobWorkInoutModel();

                // Fetch data and serialize into JSON
                retJSON = JsonConvert.SerializeObject(
                    obj.GetFromJobWorkOrder(ctx, Convert.ToInt32(fields))
                );
            }

            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Fetch details from Job Work Order Line.
        ///
        /// Input:
        /// - fields = Job Work Order Line ID
        ///
        /// Returns:
        /// - JSON containing Job Work Order Line values
        ///
        /// Used when Job Work Order Line is selected in UI.
        /// </summary>
        public JsonResult GetFromJobWorkOrderLine(string fields)
        {
            string retJSON = "";

            // Check if application context exists in session
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;

                // Create model instance
                VA143JobWorkInoutModel obj = new VA143JobWorkInoutModel();

                // Fetch data and serialize into JSON
                retJSON = JsonConvert.SerializeObject(
                    obj.GetFromJobWorkOrderLine(ctx, Convert.ToInt32(fields))
                );
            }

            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Fetch details from Component Line.
        ///
        /// Input:
        /// - fields = Component Line ID
        ///
        /// Returns:
        /// - JSON containing Component Line related values
        ///
        /// Used when component line is selected in Job Work InOut.
        /// </summary>
        public JsonResult GetFromComponentLine(string fields)
        {
            string retJSON = "";

            // Check if application context exists in session
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;

                // Create model instance
                VA143JobWorkInoutModel obj = new VA143JobWorkInoutModel();

                // Fetch data and serialize into JSON
                retJSON = JsonConvert.SerializeObject(
                    obj.GetFromComponentLine(ctx, Convert.ToInt32(fields))
                );
            }

            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Fetch Job Work Order Line Details.
        ///
        /// Input:
        /// - fields = Job Work Order Line ID
        ///
        /// Returns:
        /// - JSON containing Job Work Order Line details
        ///
        /// Used in UI for populating line-level data.
        /// </summary>
        public JsonResult GetJobWorkOrderLine(string fields)
        {
            string retJSON = "";

            // Check if application context exists in session
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;

                // Create model instance
                VA143JobWorkInoutModel obj = new VA143JobWorkInoutModel();

                // Fetch data and serialize into JSON
                retJSON = JsonConvert.SerializeObject(
                    obj.GetJobWorkOrderLine(ctx, Convert.ToInt32(fields))
                );
            }

            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Fetch details from Business Partner.
        ///
        /// Input:
        /// - fields = Business Partner ID
        ///
        /// Returns:
        /// - JSON containing Business Partner related values
        ///
        /// Used when vendor / BP is selected in Job Work InOut.
        /// </summary>
        public JsonResult GetFromBPartner(string fields)
        {
            string retJSON = "";

            // Check if application context exists in session
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;

                // Create model instance
                VA143JobWorkInoutModel obj = new VA143JobWorkInoutModel();

                // Fetch data and serialize into JSON
                retJSON = JsonConvert.SerializeObject(
                    obj.GetFromBPartner(ctx, Convert.ToInt32(fields))
                );
            }

            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }
    }
}