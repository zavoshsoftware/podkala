using System;
using System.Web;

namespace Helpers
{
    // این ماژول در انتهای هر ریکوئست، کوکی‌های خروجی رو Secure=true و SameSite=None می‌کنه
    // تا لاگین/سشن داخل وب‌ویوهای اپ‌های نیتیو (مثل اپ دیجی‌پی) هم کار کنه - چون SameSite=Lax
    // (تنظیم فعلی کوکی احراز هویت در Startup.Auth.cs) روی POST های cross-site و خیلی از
    // وب‌ویوها اصلاً فرستاده نمی‌شه.
    public class SameSiteCookieRewriter : IHttpModule
    {
        public void Init(HttpApplication context)
        {
            context.EndRequest += OnEndRequest;
        }

        private void OnEndRequest(object sender, EventArgs e)
        {
            var app = (HttpApplication)sender;

            // SameSite=None بدون Secure اصلاً توسط مرورگر پذیرفته نمی‌شه (کوکی کلاً نادیده
            // گرفته می‌شه). پس این کار رو فقط روی HTTPS انجام می‌دیم؛ وگرنه تست لوکال روی
            // http:// می‌شکنه (هیچ کوکی‌ای، حتی سشن، ست نمی‌شه)
            if (!app.Context.Request.IsSecureConnection)
                return;

            var cookies = app.Response.Cookies;
            foreach (string key in cookies.AllKeys)
            {
                var cookie = cookies[key];
                if (cookie == null) continue;

                cookie.Secure = true;
                cookie.SameSite = SameSiteMode.None;
                // HttpOnly عمداً دست‌نخورده می‌مونه: کوکی‌های حساس (سشن، توکن آنتی‌فورجری)
                // باید همچنان از دسترسی جاوااسکریپت محافظت بشن
            }
        }

        public void Dispose() { }
    }
}
