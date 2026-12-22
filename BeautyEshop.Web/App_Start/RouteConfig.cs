using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace BeautyEshop.Web
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            // MVC resolves the controller before applying action-level HTTP method selectors.
            routes.MapRoute(
                name: "SnappLegacyCheckoutCallback",
                url: "checkout",
                defaults: new { controller = "PaymentSnapp", action = "LegacyCallBack" },
                constraints: new { httpMethod = new HttpMethodConstraint("POST") },
                namespaces: new[] { "BeautyEshop.Web.Controllers" }
            );
            routes.MapRoute(
                name: "SnappLegacyWooCommerceCallback",
                url: "wc-api/wc_gateway_snapppay",
                defaults: new { controller = "PaymentSnapp", action = "LegacyCallBack" },
                constraints: new { httpMethod = new HttpMethodConstraint("POST") },
                namespaces: new[] { "BeautyEshop.Web.Controllers" }
            );

            routes.MapMvcAttributeRoutes();

            routes.MapRoute(
                name: "Default",
        url: "{controller}/{action}/{id}",
        defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional },
        namespaces: new[] { "BeautyEshop.Web.Controllers" }
            );
        }
    }
}
