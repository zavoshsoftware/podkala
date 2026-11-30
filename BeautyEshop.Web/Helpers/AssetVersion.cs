using System.IO;
using System.Web;
using System.Web.Caching;

namespace BeautyEshop.Web.Helpers
{
    /// <summary>
    /// به مسیر فایل‌های استاتیک (css/js) یک query string ورژن بر اساس زمان آخرین تغییر
    /// خودِ فایل اضافه می‌کند؛ در نتیجه با هر تغییر یک فایل، URL آن به‌صورت خودکار عوض
    /// می‌شود و مرورگر مجبور به گرفتن نسخه‌ی جدید می‌شود - بدون نیاز به Ctrl+F5 توسط کاربر
    /// و بدون نیاز به دستی زیاد کردن شماره ورژن توسط توسعه‌دهنده.
    ///
    /// نحوه استفاده در Razor:
    ///   <link rel="stylesheet" href="@AssetVersion.Url("~/assets/Site/css/main.css")">
    ///   <script src="@AssetVersion.Url("~/assets/Site/js/script.js")"></script>
    /// </summary>
    public static class AssetVersion
    {
        public static string Url(string virtualPath)
        {
            string resolvedPath = VirtualPathUtility.ToAbsolute(virtualPath);
            string version = GetVersion(virtualPath);

            if (string.IsNullOrEmpty(version))
                return resolvedPath;

            string separator = resolvedPath.IndexOf('?') >= 0 ? "&" : "?";
            return resolvedPath + separator + "v=" + version;
        }

        private static string GetVersion(string virtualPath)
        {
            var context = HttpContext.Current;
            if (context == null)
                return null;

            string cacheKey = "AssetVersion_" + virtualPath;
            var cached = context.Cache[cacheKey] as string;
            if (cached != null)
                return cached;

            string physicalPath;
            try
            {
                physicalPath = context.Server.MapPath(virtualPath);
            }
            catch
            {
                return null;
            }

            if (!File.Exists(physicalPath))
                return null;

            string version = File.GetLastWriteTimeUtc(physicalPath).Ticks.ToString();

            // با CacheDependency روی خودِ فایل، به‌محض تغییر فایل (مثلاً بعد از دیپلوی یه
            // نسخه‌ی جدید css/js) این مقدارِ کش‌شده خودکار باطل می‌شه و دفعه‌ی بعد از نو
            // محاسبه می‌شه - نه نیاز به ری‌استارت اپ هست، نه دست‌کاری دستی شماره ورژن
            context.Cache.Insert(cacheKey, version, new CacheDependency(physicalPath));
            return version;
        }
    }
}
