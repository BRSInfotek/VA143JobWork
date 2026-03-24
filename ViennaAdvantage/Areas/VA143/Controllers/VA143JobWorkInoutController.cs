using CoreLibrary.DataBase;
using Newtonsoft.Json;
using System;
using System.Web.Mvc;
using VA143.Models;
using VAdvantage.Utility;

namespace VA143.Controllers
{
    public class VA143JobWorkInoutController : Controller
    {
        // GET: VA143/VA143JobWorkInout
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult GetFromJobWorkOrder(string fields)
        {
            string retJSON = "";
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;
                VA143JobWorkInoutModel obj = new VA143JobWorkInoutModel();
                retJSON = JsonConvert.SerializeObject(
                    obj.GetFromJobWorkOrder(ctx, Convert.ToInt32(fields))
                );
            }
            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFromJobWorkOrderLine(string fields)
        {
            string retJSON = "";
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;
                VA143JobWorkInoutModel obj = new VA143JobWorkInoutModel();
                retJSON = JsonConvert.SerializeObject(
                    obj.GetFromJobWorkOrderLine(ctx, Convert.ToInt32(fields))
                );
            }
            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFromComponentLine(string fields)
        {
            string retJSON = "";
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;
                VA143JobWorkInoutModel obj = new VA143JobWorkInoutModel();
                retJSON = JsonConvert.SerializeObject(
                    obj.GetFromComponentLine(ctx, Convert.ToInt32(fields))
                );
            }
            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }

        // Fetch Job Work Order Line Details
        public JsonResult GetJobWorkOrderLine(string fields)
        {
            string retJSON = "";
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;               
                VA143JobWorkInoutModel obj = new VA143JobWorkInoutModel();
                retJSON = JsonConvert.SerializeObject(
                    obj.GetJobWorkOrderLine(ctx, Convert.ToInt32(fields))
                );
            }
            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFromBPartner(string fields)
        {
            string retJSON = "";
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;
                VA143JobWorkInoutModel obj = new VA143JobWorkInoutModel();
                retJSON = JsonConvert.SerializeObject(
                    obj.GetFromBPartner(ctx, Convert.ToInt32(fields))
                );
            }
            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }
    }
}
