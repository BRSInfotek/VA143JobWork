using Newtonsoft.Json;
using System.Web.Mvc;
using VAdvantage.Utility;
using VA143.Models;

namespace VA143.Controllers
{
    public class VA143JobWorkRequisitionController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult GetJobOrderType(string fields)
        {
            string retJSON = "";
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;
                VA143JobWorkRequisitionModel obj = new VA143JobWorkRequisitionModel();
                retJSON = JsonConvert.SerializeObject(
                    obj.GetJobOrderType(ctx, Util.GetValueOfInt(fields))
                );
            }
            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetUOMPrecision(string fields)
        {
            string retJSON = "";
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;
                VA143JobWorkRequisitionModel obj = new VA143JobWorkRequisitionModel();
                retJSON = JsonConvert.SerializeObject(
                    obj.GetUOMPrecision(ctx, Util.GetValueOfInt(fields))
                );
            }
            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFromProduct(string fields)
        {
            string retJSON = "";
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;
                VA143JobWorkRequisitionModel obj = new VA143JobWorkRequisitionModel();
                retJSON = JsonConvert.SerializeObject(
                    obj.GetFromProduct(ctx, Util.GetValueOfInt(fields))
                );
            }
            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }
    }
}
