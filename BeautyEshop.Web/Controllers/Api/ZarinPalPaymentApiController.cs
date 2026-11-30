using System;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Configuration;
using System.Web.Http;
using BeautyEshop.Models.Entities.Payment;

namespace BeautyEshop.Web.Controllers.Api
{
    /// <summary>
    /// درگاه واسط زرین‌پال برای پروژه‌های بیرونی.
    ///
    /// جریان کار:
    /// 1) پروژه‌ی بیرونی به صورت server-to-server به POST api/zarinpal/request درخواست می‌زند
    ///    و paymentUrl می‌گیرد، سپس کاربر را به آن آدرس می‌فرستد.
    /// 2) زرین‌پال بعد از پرداخت کاربر را به GET api/zarinpal/callback برمی‌گرداند؛
    ///    اینجا تراکنش verify می‌شود و نتیجه ذخیره می‌گردد.
    /// 3) کاربر با پارامترهای نتیجه به callbackUrl پروژه‌ی بیرونی ریدایرکت می‌شود.
    /// 4) پروژه‌ی بیرونی می‌تواند برای اطمینان، GET api/zarinpal/status را هم صدا بزند.
    /// </summary>
    [RoutePrefix("api/zarinpal")]
    public class ZarinPalPaymentApiController : BaseApiController
    {
        private const string StatusPending = "Pending";
        private const string StatusSuccess = "Success";
        private const string StatusFailed = "Failed";

        private readonly string _merchantId = WebConfigurationManager.AppSettings["MerchantId"];

        public ZarinPalPaymentApiController(ServiceCollections service) : base(service)
        {
        }

        // ---------------------------------------------------------------------
        // 1) ساخت درخواست پرداخت
        // ---------------------------------------------------------------------
        [HttpPost, Route("request")]
        public IHttpActionResult CreatePaymentRequest(ZarinPalPaymentRequestDto model)
        {
            if (model == null)
                return Ok(ZarinPalCreateResult.Fail("بدنه‌ی درخواست خالی است."));

            if (model.amount <= 0)
                return Ok(ZarinPalCreateResult.Fail("مبلغ نامعتبر است."));

            if (string.IsNullOrWhiteSpace(model.callbackUrl) ||
                !Uri.TryCreate(model.callbackUrl, UriKind.Absolute, out var clientCallback) ||
                (clientCallback.Scheme != Uri.UriSchemeHttp && clientCallback.Scheme != Uri.UriSchemeHttps))
            {
                return Ok(ZarinPalCreateResult.Fail("callbackUrl نامعتبر است."));
            }

            long amountToman = Convert.ToInt64(model.amount);
            string description = string.IsNullOrWhiteSpace(model.description) ? "پرداخت آنلاین" : model.description.Trim();

            var transaction = new ExternalPaymentTransaction
            {
                Amount = amountToman,
                Mobile = model.mobile,
                PaymentDescription = description,
                ClientCallbackUrl = model.callbackUrl.Trim(),
                ClientReference = model.reference,
                Status = StatusPending,
                IsActive = true,
                IsDeleted = false,
                CreationDate = DateTime.Now
            };

            try
            {
                var zarinpal = ZarinPal.ZarinPal.Get();
                zarinpal.DisableSandboxMode();

                var paymentRequest = new ZarinPal.PaymentRequest(_merchantId, amountToman, GetGatewayCallbackUrl(), description)
                {
                    MerchantID = _merchantId,
                    Amount = amountToman,
                    CallbackURL = GetGatewayCallbackUrl(),
                    Description = description,
                    Mobile = model.mobile
                };

                var response = zarinpal.InvokePaymentRequest(paymentRequest);

                if (response == null)
                    return Ok(ZarinPalCreateResult.Fail("پاسخی از زرین‌پال دریافت نشد."));

                if (response.Status != 100)
                {
                    transaction.Status = StatusFailed;
                    transaction.GatewayStatusCode = response.Status;
                    _service._externalPaymentTransaction.Add(transaction);
                    return Ok(ZarinPalCreateResult.Fail($"خطای زرین‌پال. کد وضعیت: {response.Status}"));
                }

                transaction.Authority = response.Authority;
                _service._externalPaymentTransaction.Add(transaction);

                string gatewayUrl = !string.IsNullOrWhiteSpace(response.PaymentURL)
                    ? response.PaymentURL
                    : "https://www.zarinpal.com/pg/StartPay/" + response.Authority;

                // کاربر اول به صفحه‌ی خود سایت (مبلغ + دکمه‌ی «پرداخت آنلاین») می‌رود و از آنجا به درگاه منتقل می‌شود
                string paymentUrl = GetSiteBaseUrl() + "/pay/" + response.Authority;

                return Ok(new ZarinPalCreateResult
                {
                    success = true,
                    authority = response.Authority,
                    paymentUrl = paymentUrl,
                    gatewayUrl = gatewayUrl,
                    transactionId = transaction.Id
                });
            }
            catch (Exception ex)
            {
                return Ok(ZarinPalCreateResult.Fail("خطای سیستمی در ارتباط با زرین‌پال: " + ex.Message));
            }
        }

        // ---------------------------------------------------------------------
        // 2) بازگشت از درگاه زرین‌پال
        // ---------------------------------------------------------------------
        [HttpGet, Route("callback")]
        public IHttpActionResult GatewayCallback(string Authority = null, string Status = null)
        {
            if (string.IsNullOrWhiteSpace(Authority))
                return PlainText("پارامتر Authority ارسال نشده است.");

            var transaction = _service._externalPaymentTransaction
                .FirstOrDefault(t => t.Authority == Authority);

            if (transaction == null)
                return PlainText("تراکنشی با این Authority یافت نشد.");

            // اگر قبلاً پردازش شده باشد (کال‌بک تکراری)، همان نتیجه‌ی قبلی را برمی‌گردانیم
            if (transaction.VerifiedDate.HasValue)
                return RedirectToClient(transaction);

            bool gatewayOk = string.Equals(Status, "OK", StringComparison.OrdinalIgnoreCase);

            if (!gatewayOk)
            {
                MarkFailed(transaction, null);
                return RedirectToClient(transaction);
            }

            try
            {
                var zarinpal = ZarinPal.ZarinPal.Get();
                zarinpal.DisableSandboxMode();

                var verification = new ZarinPal.PaymentVerification(_merchantId, transaction.Amount, Authority);
                var verifyResponse = zarinpal.InvokePaymentVerification(verification);

                if (verifyResponse != null && (verifyResponse.Status == 100 || verifyResponse.Status == 101))
                {
                    transaction.Status = StatusSuccess;
                    transaction.RefId = verifyResponse.RefID;
                    transaction.GatewayStatusCode = verifyResponse.Status;
                    transaction.VerifiedDate = DateTime.Now;
                    transaction.LastModifiedDate = DateTime.Now;
                    _service._externalPaymentTransaction.Update(transaction);
                }
                else
                {
                    MarkFailed(transaction, verifyResponse?.Status);
                }
            }
            catch (Exception)
            {
                MarkFailed(transaction, null);
            }

            return RedirectToClient(transaction);
        }

        // ---------------------------------------------------------------------
        // 3) استعلام وضعیت تراکنش (server-to-server)
        // ---------------------------------------------------------------------
        [HttpGet, Route("status")]
        public IHttpActionResult GetStatus(string authority = null, long? transactionId = null)
        {
            ExternalPaymentTransaction transaction = null;

            if (!string.IsNullOrWhiteSpace(authority))
                transaction = _service._externalPaymentTransaction.FirstOrDefault(t => t.Authority == authority);
            else if (transactionId.HasValue)
                transaction = _service._externalPaymentTransaction.FirstOrDefault(t => t.Id == transactionId.Value);

            if (transaction == null)
                return Ok(new { success = false, message = "تراکنش یافت نشد." });

            return Ok(new
            {
                success = transaction.Status == StatusSuccess,
                status = transaction.Status,
                authority = transaction.Authority,
                refId = transaction.RefId,
                amount = transaction.Amount,
                reference = transaction.ClientReference,
                transactionId = transaction.Id,
                gatewayStatusCode = transaction.GatewayStatusCode,
                verifiedDate = transaction.VerifiedDate
            });
        }

        // ---------------------------------------------------------------------
        // helpers
        // ---------------------------------------------------------------------
        private void MarkFailed(ExternalPaymentTransaction transaction, int? gatewayStatusCode)
        {
            transaction.Status = StatusFailed;
            transaction.GatewayStatusCode = gatewayStatusCode;
            transaction.VerifiedDate = DateTime.Now;
            transaction.LastModifiedDate = DateTime.Now;
            _service._externalPaymentTransaction.Update(transaction);
        }

        /// <summary>
        /// آدرس کال‌بکی که به زرین‌پال داده می‌شود؛ همیشه به همین کنترلر برمی‌گردد.
        /// اگر کلید zarinPalApiCallbackUrl در web.config ست شده باشد از آن استفاده می‌شود،
        /// در غیر این صورت از روی آدرس درخواست جاری ساخته می‌شود.
        /// </summary>
        private string GetGatewayCallbackUrl()
        {
            string configured = WebConfigurationManager.AppSettings["zarinPalApiCallbackUrl"];
            if (!string.IsNullOrWhiteSpace(configured))
                return configured.Trim();

            var baseUri = Request?.RequestUri;
            if (baseUri != null)
                return new Uri(baseUri, "/api/zarinpal/callback").ToString();

            return "https://zheenbeauty.com/api/zarinpal/callback";
        }

        private string GetSiteBaseUrl()
        {
            string configured = WebConfigurationManager.AppSettings["baseUrl"];
            if (!string.IsNullOrWhiteSpace(configured))
                return configured.Trim().TrimEnd('/');

            var uri = Request?.RequestUri;
            return uri != null ? uri.GetLeftPart(UriPartial.Authority) : "https://www.zheenbeauty.com";
        }

        private IHttpActionResult RedirectToClient(ExternalPaymentTransaction transaction)
        {
            string target = BuildClientRedirectUrl(transaction);
            var response = Request.CreateResponse(HttpStatusCode.Redirect);
            response.Headers.Location = new Uri(target);
            return ResponseMessage(response);
        }

        private static string BuildClientRedirectUrl(ExternalPaymentTransaction transaction)
        {
            var builder = new UriBuilder(transaction.ClientCallbackUrl);
            var query = HttpUtility.ParseQueryString(builder.Query);

            query["status"] = transaction.Status == StatusSuccess ? "success" : "failed";
            query["authority"] = transaction.Authority ?? string.Empty;
            query["ref_id"] = transaction.RefId ?? string.Empty;
            query["reference"] = transaction.ClientReference ?? string.Empty;
            query["transaction_id"] = transaction.Id.ToString();

            builder.Query = query.ToString();
            return builder.Uri.ToString();
        }

        private IHttpActionResult PlainText(string message)
        {
            var response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(message, System.Text.Encoding.UTF8, "text/plain");
            return ResponseMessage(response);
        }
    }

    public class ZarinPalPaymentRequestDto
    {
        /// <summary>مبلغ به تومان.</summary>
        public decimal amount { get; set; }

        /// <summary>شماره موبایل پرداخت‌کننده (اختیاری).</summary>
        public string mobile { get; set; }

        /// <summary>توضیح تراکنش (اختیاری).</summary>
        public string description { get; set; }

        /// <summary>آدرس بازگشت در پروژه‌ی فراخواننده (اجباری، absolute).</summary>
        public string callbackUrl { get; set; }

        /// <summary>شناسه‌ی سفارش/تراکنش در سمت پروژه‌ی فراخواننده (اختیاری).</summary>
        public string reference { get; set; }
    }

    public class ZarinPalCreateResult
    {
        public bool success { get; set; }
        public string authority { get; set; }
        /// <summary>صفحه‌ی پرداخت همین سایت؛ کاربر باید به این آدرس ریدایرکت شود.</summary>
        public string paymentUrl { get; set; }
        /// <summary>آدرس مستقیم درگاه زرین‌پال (اطلاعاتی؛ کاربر باید از paymentUrl عبور کند).</summary>
        public string gatewayUrl { get; set; }
        public long transactionId { get; set; }
        public string message { get; set; }

        public static ZarinPalCreateResult Fail(string message)
        {
            return new ZarinPalCreateResult { success = false, message = message };
        }
    }
}
