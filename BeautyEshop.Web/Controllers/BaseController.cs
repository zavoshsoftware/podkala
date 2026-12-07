using BeautyEshop.Models.Entities.User;
using Service.IService;
using System.Linq;
using System.Web.Mvc;
using System.Web.Services.Description;
using System.Web.UI.WebControls;
using System;
using System.Web;


/* -------------------------------------------------------------------------------
 * BaseController:
 * - The BaseController is designed to include only common dependencies shared across all derived controllers.
 * - This approach simplifies the constructor of the BaseController and ensures that it only contains services that are universally applicable.
 * 
 * Derived Controllers (e.g., ProfileController):
 * - Specific services required by individual controllers are injected directly into these controllers.
 * - This design allows for more tailored and clear dependency Admin for each controller, avoiding the overload of the BaseController with too many services.
  
  */

public class BaseController : Controller
{
    private const string DigipayReferralCookieName = "zheen-digipay-referral";

    public readonly ServiceCollections _service;
    // Other aggregated services...

    public BaseController(ServiceCollections service)
    {
        _service = service;
        // Initialize other aggregated services...
    }

    // Helper methods for conversion
    public long? ConvertToNullableLong(string value)
    {
        return long.TryParse(value, out var result) ? (long?)result : null;
    }

    public int? ConvertToNullableInt(string value)
    {
        return int.TryParse(value, out var result) ? (int?)result : null;
    }

    public bool? ConvertToBool(string value)
    {
        return bool.TryParse(value, out var result) && result;
    }

    public User GetAuthorizedUser()
    {
        if (!long.TryParse(User.Identity.Name, out long userId))
            return null;


        var user = _service._user.GetAll(ur => ur.Id == userId).FirstOrDefault();

        return user;

    }



    protected override void OnActionExecuting(ActionExecutingContext filterContext)
    {
        if (Session["Referrer"] == null)
        {
            var referrer = filterContext.HttpContext.Request.UrlReferrer;
            if (referrer != null)
            {
                // فقط اگه کاربر از سایت دیگه‌ای اومده (نه از صفحات داخلی سایت خودت)
                if (!referrer.Host.Contains(Request.Url.Host))
                {
                    Session["Referrer"] = referrer.ToString();
                }
            }
        }

        // لینک‌های دیجی‌پی (چه از اپ چه از وب) یه پارامتر dp-source روی URL می‌ذارن
        // (مثلاً ?dp-source=DP&dp-medium=search-result&dp-type=product). برخلاف Referer،
        // این پارامتر مستقل از نوع باز شدن لینکه (اپ نیتیو/وب‌ویو/مرورگر) و همیشه می‌رسه.
        // همین که یه بار دیده بشه، تا آخر همین سشن (کل مسیر خرید) نگهش می‌داریم.
        if (!string.IsNullOrEmpty(Request.QueryString["dp-source"]))
        {
            Session["IsDigipayReferral"] = true;
        }

        // این Cookie فقط توسط لینک پیامکی /dp ساخته می‌شود؛ در سشن جدید نیز attribution را sms نگه دار.
        if (Request.Cookies[DigipayReferralCookieName]?.Value == "1")
        {
            Session["IsDigipayReferral"] = true;
            Session["DigipayReferralSource"] = "sms";
            Session["Referrer"] = "sms";
        }

        base.OnActionExecuting(filterContext);
    }

    protected override void OnResultExecuting(ResultExecutingContext filterContext)
    {
        if (filterContext.Result is ViewResult && filterContext.RouteData.DataTokens["area"] == null)
        {
            if (ViewBag.HomeBrands == null)
                ViewBag.HomeBrands = _service._brand.GetActiveEntites(b => b.IsInHome).OrderBy(b => b.Id).Take(8).ToList();

            ViewBag.MenuBanners = _service._textItem.GetActiveEntites(item =>
                    item.Name == "products-menu-banner" || item.Name == "brands-menu-banner")
                .OrderBy(item => item.Priority).ThenBy(item => item.Id).ToList();
        }
        base.OnResultExecuting(filterContext);
    }

    protected bool IsInstallmentEnabled()
    {
        return _service._paymentGateway.GetActiveEntites(g => g.Summary == "snapp").Any();
    }

    protected void MarkAsDigipayReferral()
    {
        Session["IsDigipayReferral"] = true;
        Session["Referrer"] = "sms";
        Session["DigipayReferralSource"] = "sms";

        var cookie = new HttpCookie(DigipayReferralCookieName, "1")
        {
            HttpOnly = true,
            Secure = Request.IsSecureConnection,
            Expires = DateTime.UtcNow.AddDays(30),
            SameSite = SameSiteMode.Lax
        };
        Response.Cookies.Add(cookie);
    }

}


