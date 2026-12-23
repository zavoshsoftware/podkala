using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BeautyEshop.Web.Helpers
{
    // آدرس کنونیکال و وضعیت ایندکس صفحه‌های عمومی سایت
    public static class SeoHelper
    {
        private const string SiteUrl = "https://podkala.com";

        // پارامترهایی که همون لیست رو فیلتر یا مرتب می‌کنن و صفحه‌ی جدیدی برای گوگل نمی‌سازن
        private static readonly string[] FilterParams = { "query", "category", "price", "available", "installment", "sort" };

        private static readonly string[] PrivateControllers = { "Accounts", "Orders", "PaymentDigipay", "PaymentSnapp" };

        // null یعنی صفحه نباید ایندکس بشه
        public static string GetCanonical(ViewContext context)
        {
            var request = context.HttpContext.Request;
            var controller = context.RouteData.Values["controller"] as string;
            var action = context.RouteData.Values["action"] as string;

            if (context.HttpContext.Response.StatusCode >= 400
                || PrivateControllers.Contains(controller, StringComparer.OrdinalIgnoreCase)
                || string.Equals(action, "ListBySearch", StringComparison.OrdinalIgnoreCase)
                || !string.IsNullOrWhiteSpace(request.QueryString["q"]))
                return null;

            var path = context.Controller.ViewBag.Canonical as string;
            if (string.IsNullOrEmpty(path))
            {
                var isHome = string.Equals(controller, "Home", StringComparison.OrdinalIgnoreCase)
                    && string.Equals(action, "Index", StringComparison.OrdinalIgnoreCase);
                path = isHome ? "/" : request.Path.ToLowerInvariant();
            }

            Uri absolute;
            if (path.StartsWith("http", StringComparison.OrdinalIgnoreCase) && Uri.TryCreate(path, UriKind.Absolute, out absolute))
                path = absolute.AbsolutePath;

            var url = SiteUrl + "/" + HttpUtility.UrlPathEncode(path.Trim('/'));

            // صفحه‌های بعدی لیست‌ها کنونیکال خودشون رو دارن؛ لیست فیلترشده به صفحه‌ی اصلی لیست اشاره می‌کنه
            var page = context.Controller.ViewBag.CanonicalPage as int?;
            if (page > 1 && !FilterParams.Any(p => !string.IsNullOrEmpty(request.QueryString[p])))
                url += "?pageId=" + page;

            return url;
        }
    }
}
