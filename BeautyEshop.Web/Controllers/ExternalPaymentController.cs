using System;
using System.Web.Mvc;

namespace BeautyEshop.Web.Controllers
{
    /// <summary>
    /// صفحه‌ی واسط پرداخت برای تراکنش‌های ساخته‌شده با api/zarinpal/request:
    /// کاربر مبلغ را می‌بیند و با دکمه‌ی «پرداخت آنلاین» به درگاه زرین‌پال منتقل می‌شود.
    /// </summary>
    public class ExternalPaymentController : BaseController
    {
        private const string StatusPending = "Pending";
        private const string StartPayUrl = "https://www.zarinpal.com/pg/StartPay/";

        public ExternalPaymentController(ServiceCollections service) : base(service)
        {
        }

        // GET: /pay/{authority}
        [HttpGet, Route("pay/{authority}")]
        public ActionResult Index(string authority)
        {
            var transaction = Find(authority);
            if (transaction == null)
                return View("Invalid");

            if (transaction.Status != StatusPending)
                return View("Invalid");

            ViewBag.Authority = transaction.Authority;
            ViewBag.Amount = transaction.Amount.ToString("n0");
            return View();
        }

        // POST: /pay/{authority}
        [HttpPost, Route("pay/{authority}"), ValidateAntiForgeryToken]
        public ActionResult Go(string authority)
        {
            var transaction = Find(authority);
            if (transaction == null || transaction.Status != StatusPending)
                return View("Invalid");

            return Redirect(StartPayUrl + transaction.Authority);
        }

        private BeautyEshop.Models.Entities.Payment.ExternalPaymentTransaction Find(string authority)
        {
            if (string.IsNullOrWhiteSpace(authority))
                return null;

            return _service._externalPaymentTransaction.FirstOrDefault(t => t.Authority == authority && t.IsActive);
        }
    }
}
