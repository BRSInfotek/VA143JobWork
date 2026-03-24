using Newtonsoft.Json;
using System.Web.Mvc;
using VAdvantage.Utility;
using VA143.Models;

namespace VA143.Controllers
{
    public class VA143JobWorkOrderController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public JsonResult GetJobWorkRequisition(string fields)
        {
            string retJSON = "";
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;
                VA143JobWorkOrderModel obj = new VA143JobWorkOrderModel();
                retJSON = JsonConvert.SerializeObject(
                    obj.GetJobWorkRequisition(ctx, Util.GetValueOfInt(fields))
                );
            }
            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetJobWorkRequisitionLine(string fields)
        {
            string retJSON = "";
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;
                VA143JobWorkOrderModel obj = new VA143JobWorkOrderModel();
                retJSON = JsonConvert.SerializeObject(
                    obj.GetJobWorkRequisitionLine(ctx, Util.GetValueOfInt(fields))
                );
            }
            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDocumentType(string fields)
        {
            string retJSON = "";
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;
                VA143JobWorkOrderModel obj = new VA143JobWorkOrderModel();
                retJSON = JsonConvert.SerializeObject(
                    obj.GetDocumentType(ctx, Util.GetValueOfInt(fields))
                );
            }
            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetTaxRate(string fields)
        {
            string retJSON = "";
            if (Session["ctx"] != null)
            {
                string[] param = fields.Split(',');
                Ctx ctx = Session["ctx"] as Ctx;
                VA143JobWorkOrderModel obj = new VA143JobWorkOrderModel();
                retJSON = JsonConvert.SerializeObject(
                    obj.GetTaxRate(ctx, Util.GetValueOfInt(param[0]))
                );
            }
            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdateComponentQty(string fields)
        {
            if (Session["ctx"] != null)
            {
                string[] param = fields.Split(',');
                Ctx ctx = Session["ctx"] as Ctx;
                VA143JobWorkOrderModel obj = new VA143JobWorkOrderModel();
                obj.UpdateComponentQuantities(ctx,
                    Util.GetValueOfInt(param[0]),
                    Util.GetValueOfDecimal(param[1]));
            }
            return Json("", JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetChargeTax(string fields)
        {
            string retJSON = "";
            if (Session["ctx"] != null)
            {
                Ctx ctx = Session["ctx"] as Ctx;
                VA143JobWorkOrderModel obj = new VA143JobWorkOrderModel();
                retJSON = JsonConvert.SerializeObject(
                    obj.GetChargeTax(ctx, Util.GetValueOfInt(fields))
                );
            }
            return Json(retJSON, JsonRequestBehavior.AllowGet);
        }
    }
}
