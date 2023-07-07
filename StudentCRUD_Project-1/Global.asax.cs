using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
//using StudentCRUD_Project_1.Utility;

namespace StudentCRUD_Project_1
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }
        //protected void Session_End(object sender, EventArgs e)
        //{
        //    //var context = new HttpContextWrapper(HttpContext.Current);
        //    //var response = new HttpResponseWrapper(context.Response);

        //    //var responseWrapper = new StudentCRUD_Project_1.Utility.HttpResponseWrapper(context.Response, context);
        //    //var yourClass = new YourClass(responseWrapper);
        //    //responseWrapper.RedirectToAction("Index","Home");
        //    Response.RedirectToRoute(new { controller = "Home", action = "Index" });
        //    //var responseWrapper = new StudentCRUD_Project_1.Utility.HttpResponseWrapper(HttpContextWrapper(HttpContext.Current), HttpContextWrapper(HttpContext.Context) );
        //}
    }

}
