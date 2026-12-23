using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Caching;
using System.Web.Hosting;

namespace BeautyEshop.Web.Helpers
{
    // ریدایرکت آدرس‌های سایت قدیمی وردپرس؛ قوانین توی App_Data/redirects.csv هستن
    public static class LegacyRedirects
    {
        private const string CacheKey = "LegacyRedirects";
        private const string KeywordPrefix = "کلیدواژه:";

        private class Rules
        {
            public readonly Dictionary<string, string> Exact = new Dictionary<string, string>();
            public readonly Dictionary<string, string> Prefix = new Dictionary<string, string>();
            public readonly List<KeyValuePair<string, string>> Keywords = new List<KeyValuePair<string, string>>();
        }

        // آدرس مقصدِ یک درخواست قدیمی؛ اگه قانونی براش نباشه null
        public static string Find(HttpRequest request)
        {
            if (request.HttpMethod != "GET" && request.HttpMethod != "HEAD")
                return null;

            var rules = GetRules();
            var path = Normalize(request.AppRelativeCurrentExecutionFilePath.Substring(1) + request.PathInfo);
            if (path.Length == 0)
                return null;

            string target = null;
            var brand = request.QueryString["filter_brand"];
            if (brand != null)
                rules.Exact.TryGetValue(path + "?filter_brand=" + Normalize(brand), out target);
            if (target == null)
                rules.Exact.TryGetValue(path, out target);

            // طولانی‌ترین قانونِ «آدرس/*» که با مسیر جور باشه
            for (var part = path; target == null && part.Length > 0; part = part.Substring(0, Math.Max(0, part.LastIndexOf('/'))))
                rules.Prefix.TryGetValue(part, out target);

            return target == null ? null : BuildUrl(target, request);
        }

        // برای /product/{slug} قدیمی که نه محصوله و نه دسته‌بندی
        public static string FindByKeyword(HttpRequest request, string slug)
        {
            var value = Normalize(slug ?? "");
            var target = GetRules().Keywords.FirstOrDefault(k => value.Contains(k.Key)).Value;
            return target == null ? null : BuildUrl(target, request);
        }

        private static string BuildUrl(string target, HttpRequest request)
        {
            var url = HttpUtility.UrlPathEncode(VirtualPathUtility.ToAbsolute("~/") + target.TrimStart('/'));

            // پارامترهای وردپرس حذف می‌شن ولی پارامترهای تبلیغاتی حفظ می‌شن
            var tracking = request.QueryString.AllKeys
                .Where(k => k != null && (k.StartsWith("utm_", StringComparison.OrdinalIgnoreCase) || k == "gclid"))
                .Select(k => HttpUtility.UrlEncode(k) + "=" + HttpUtility.UrlEncode(request.QueryString[k]))
                .ToArray();
            return tracking.Length == 0 ? url : url + "?" + string.Join("&", tracking);
        }

        private static string Normalize(string value)
        {
            return value.Trim().Trim('/').ToLowerInvariant()
                .Replace('ي', 'ی').Replace('ك', 'ک').Replace("\u200c", "");
        }

        private static Rules GetRules()
        {
            var cached = HttpRuntime.Cache[CacheKey] as Rules;
            if (cached != null)
                return cached;

            var rules = new Rules();
            var file = HostingEnvironment.MapPath("~/App_Data/redirects.csv");
            if (File.Exists(file))
            {
                foreach (var line in File.ReadAllLines(file))
                {
                    var comma = line.LastIndexOf(',');
                    if (line.StartsWith("#") || comma < 0)
                        continue;

                    var source = line.Substring(0, comma).Trim();
                    var target = line.Substring(comma + 1).Trim();
                    if (source.StartsWith(KeywordPrefix))
                        rules.Keywords.Add(new KeyValuePair<string, string>(Normalize(source.Substring(KeywordPrefix.Length)), target));
                    else if (source.EndsWith("/*"))
                        rules.Prefix[Normalize(source.Substring(0, source.Length - 2))] = target;
                    else
                        rules.Exact[Normalize(source)] = target;
                }
            }

            // با تغییر فایل، کش خودکار باطل می‌شه
            HttpRuntime.Cache.Insert(CacheKey, rules, new CacheDependency(file));
            return rules;
        }
    }
}
