using System.Web.Mvc;
using System.Web.Optimization;



//NOTE:--    Please replace VA143 with prefix of your module..



namespace VA143 //  Please replace namespace with prefix of your module..
{
    public class VA143AreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "VA143";   //Please replace "VA143" with prefix of your module.......
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "VA143_default",
                "VA143/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
                , new[] { "VA143.Controllers" }
            );    // Please replace VA143 with prefix of your module...


            StyleBundle style = new StyleBundle("~/Areas/VA143/Contents/VA143Style");

            /* ==>  Here include all css files in style bundle......see example below....  */

            //style.Include("~/Areas/VA143/Contents/VA143Style..all.min{version}.css");
          





            ScriptBundle script = new ScriptBundle("~/Areas/VA143/Scripts/VA143Js");

            /*-------------------------------------------------------
                    Here include all js files in style bundle......see example below....
             --------------------------------------------------------*/


            //script.Include("~/Areas/VA143/Scripts/VA143reactjs.min{version}.js",
            //                "~/Areas/VA143/Scripts/model/calloutsJobWorkInout.js",
            //                "~/Areas/VA143/Scripts/model/calloutsJobWorkRequisition.js",
            //                "~/Areas/VA143/Scripts/model/calloutsJobWorkOrder.js"
            ////               "~/Areas/VA143/Scripts/example2.js"
            //              );
            script.Include("~/Areas/VA143/Scripts/model/calloutsJobWorkInout.js",
                            "~/Areas/VA143/Scripts/model/calloutsJobWorkRequisition.js",
                            "~/Areas/VA143/Scripts/model/calloutsJobWorkOrder.js"
            //"~/Areas/VA143/Scripts/example2.js"
            );

            //style.Include("~/Areas/VA143/Contents/VA143.all.min.css");
            //script.Include("~/Areas/VA143/Scripts/VA143.all.min.js");

            /*-------------------------------------------------------
              Please replace "VA143" with prefix of your module..
             * 
             * 1. first parameter is script/style bundle...
             * 
             * 2. Second parameter is module prefix...
             * 
             * 3. Third parameter is order of loading... (dafault is 10 )
             * 
             --------------------------------------------------------*/

            VAdvantage.ModuleBundles.RegisterScriptBundle(script, "VA143", 10);
            VAdvantage.ModuleBundles.RegisterStyleBundle(style, "VA143", 10);
        }
    }
}