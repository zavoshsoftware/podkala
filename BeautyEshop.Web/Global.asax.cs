using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Routing;
using BeautyEshop.Web.Helpers;

namespace BeautyEshop.Web
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_BeginRequest()
        {
            var target = LegacyRedirects.Find(Request);
            if (target == null)
                return;

            Response.RedirectPermanent(target, false);
            CompleteRequest();
        }

        protected void Application_Start()
        {

            AreaRegistration.RegisterAllAreas();

            GlobalConfiguration.Configure(WebApiConfig.Register);

            RouteConfig.RegisterRoutes(RouteTable.Routes);

            AutofacWebapiConfig.Initialize(GlobalConfiguration.Configuration);

        }
        //protected void Application_Error()
        //{
        //    var httpContext = ((MvcHandler)HttpContext.Current.Handler).RequestContext.HttpContext;
        //    var exception = Server.GetLastError();

        //    if (exception is HttpException httpException && httpException.GetHttpCode() == 404)
        //    {
        //        Response.Clear();
        //        Server.ClearError();
        //        Response.Redirect("/Home/PageNotFound");
        //    }

        //}
    }
}
