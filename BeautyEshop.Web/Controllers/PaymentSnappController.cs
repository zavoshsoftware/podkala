using BeautyEshop.Models.Entities.Order;
using BeautyEshop.Models.Entities.Payment;
using BeautyEshop.Models.Entities.Snapp;
using BeautyEshop.Web.ViewModels.Order;
using BeautyEshop.Web.ViewModels.Report;
using BeautyEshop.Web.ViewModels.Snapp;
using Core.Enums;
using DocumentFormat.OpenXml.Bibliography;
using Helpers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using BeautyEshop.Models.Entities.Cost;
using BeautyEshop.Models.Entities.User;

namespace BeautyEshop.Web.Controllers
{
    public class PaymentSnappController : BaseController
    {
        public PaymentSnappController(ServiceCollections service) : base(service)
        {
        }
        private const int SnappRequestTimeoutMilliseconds = 15000;
        private static readonly object SnappCallbackLock = new object();
        private readonly string snappBaseUrl = WebConfigurationManager.AppSettings["snappBaseUrl"];

        // همون مکانیزم لاگین جایگزینِ کوکی سفارشی که OrdersController/HomeController
        // دارن (مقدارش در واقع Id کاربره، اسم کوکی گمراه‌کننده‌ست)
        public string GetUserCookie()
        {
            if (Request.Cookies["userPhone"] != null)
            {
                return Request.Cookies["userPhone"].Value;
            }
            return null;
        }

        // GET: PaymentSnapp
        public ActionResult Index(long? id)
        {
            if (!id.HasValue || id.Value <= 0)
            {
                return RedirectToAction("Checkout", "Orders");
            }

            return View(id.Value);
        }

        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        public ActionResult Pay(long? orderId)
        {
            if (!orderId.HasValue || orderId.Value <= 0)
            {
                Response.StatusCode = 400;
                return Content("شناسه سفارش معتبر نیست. لطفاً از صفحه تکمیل سفارش دوباره اقدام کنید.");
            }

            if (string.Equals(Request.HttpMethod, "GET", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Index", new { id = orderId.Value });
            }

            try
            {
                var order = _service._order.GetById(orderId.Value);
                if (order == null)
                {
                    Response.StatusCode = 400;
                    return Content("سفارش مورد نظر پیدا نشد.");
                }

                // کاربر ممکنه از دو مسیر جدا لاگین کرده باشه: کوکی استاندارد
                // ClaimsIdentity، یا کوکی سفارشی "userPhone" (همون‌طور که Checkout توی
                // OrdersController هر دو رو چک می‌کنه). قبلاً اینجا فقط مسیر اول چک می‌شد،
                // پس کاربرهایی که فقط با کوکی سفارشی لاگین بودن (که از Checkout رد می‌شدن
                // بدون مشکل) اینجا به اشتباه "شناسایی نشد" می‌گرفتن.
                var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                var nameClaim = identity.FindFirst(System.Security.Claims.ClaimTypes.Name);
                long userId;
                if (nameClaim != null)
                {
                    userId = Int64.Parse(nameClaim.Value);
                }
                else if (GetUserCookie() != null)
                {
                    userId = Convert.ToInt64(GetUserCookie());
                }
                else
                {
                    Response.StatusCode = 400;
                    return Content("کاربر شناسایی نشد. لطفاً دوباره وارد حساب کاربری خود شوید.");
                }
                var user = _service._user.GetById(userId);
                if (user == null || string.IsNullOrEmpty(user.PhoneNumber) || user.PhoneNumber.Length < 2)
                {
                    Response.StatusCode = 400;
                    return Content("شماره موبایل حساب کاربری شما ثبت یا معتبر نیست. برای پرداخت با اسنپ، لطفاً ابتدا شماره موبایل خود را در پروفایل تکمیل کنید.");
                }
                string cellNum = "+98" + user.PhoneNumber.Substring(1);

                var accessToken = GetToken(out var authResponse);
                if (string.IsNullOrWhiteSpace(accessToken))
                {
                    return SnappGatewayError("AUTH", authResponse, order.Id);
                }

                var paymentUniqeCode = new PaymentUniqueCodes
                {
                    OrderId = order.Id,
                    IsActive = true
                };
                if (!_service._paymentUniqueCodes.Add(paymentUniqeCode).Success ||
                    paymentUniqeCode.Id < 10000 || paymentUniqeCode.Id > int.MaxValue)
                {
                    Trace.TraceError("SnappPay could not allocate a transaction for order {0}.", order.Id);
                    Response.StatusCode = 500;
                    return Content("ثبت تراکنش اسنپ‌پی انجام نشد. لطفاً دوباره تلاش کنید.", "text/plain");
                }

                var orderdetails = _service._orderDetail.GetActiveEntites().Where(o => o.OrderId == order.Id).ToList();


                var carts = new List<cartItem>();
                foreach (var item in orderdetails)
                {
                    string categoryTitle = "کتگوری";
                    var product = _service._product.FirstOrDefault(c => c.Id == item.ProductId);
                    if (product != null)
                    {
                        var productCategory = _service._productGroup.FirstOrDefault(p => p.Id == product.ProductGroupId);
                        if (productCategory != null)
                        {
                            categoryTitle = productCategory.Title;
                        }
                    }
                    carts.Add(
                        new cartItem()
                        {
                            id = (int)paymentUniqeCode.Id,
                            amount = (long)item.Amount * 10,
                            category = categoryTitle,
                            count = item.Quantity,
                            name = product != null ? product.Title : item.AdditionalInfo,
                            commissionType = 100
                        });
                }

                var shipmentAmount = order.ShipmentAmount ?? 0;
                var cartList = new List<CartList>();
                cartList.Add(new CartList()
                {
                    cartId = (int)paymentUniqeCode.Id,
                    isShipmentIncluded = true,
                    isTaxIncluded = true,
                    shippingAmount = (long)shipmentAmount * 10,
                    taxAmount = 0,
                    totalAmount = (long)GetCartListAmount(carts, shipmentAmount * 10),
                    cartItems = carts,

                });

                PaymentSnappViewModel paymentSnappViewModel = new PaymentSnappViewModel()
                {
                    amount = (long)order.TotalAmount * 10,
                    mobile = cellNum,
                    discountAmount = (long)(order.DiscountAmount ?? 0) * 10,
                    externalSourceAmount = 0,
                    returnURL = "https://podkala.com/callback/snapp",//GetSnappReturnUrl(order.Id),
                    transactionId = (int)paymentUniqeCode.Id,
                    paymentMethodTypeDto = "INSTALLMENT",
                    cartList = cartList,
                };
                var client = new RestClient($"{snappBaseUrl}/api/online/payment/v1/token");
                client.Timeout = SnappRequestTimeoutMilliseconds;
                var token = "Bearer " + accessToken;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Authorization", token);
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Cookie", "ffebcfa09c3ba2a82f8f6eca94a194aa=cfbabaa1bfec30ae3a85ec8c63991f83");


                var body = JsonConvert.SerializeObject(paymentSnappViewModel);
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                var paymentResponse = ReadSnappResponse<PaymentSnappResultViewModel>(response);
                if (paymentResponse?.successful != true ||
                    string.IsNullOrWhiteSpace(paymentResponse.response?.paymentToken) ||
                    string.IsNullOrWhiteSpace(paymentResponse.response?.paymentPageUrl))
                {
                    return SnappGatewayError("PAY", response, order.Id);
                }

                PaymentSnappLog paymentSnappLog = new PaymentSnappLog();
                paymentSnappLog.OrderId = order.Id;
                paymentSnappLog.UniqeOrderId = (int)paymentUniqeCode.Id;
                paymentSnappLog.Status = "verify";
                paymentSnappLog.PaymentToken = paymentResponse.response.paymentToken;
                paymentSnappLog.CreationDate = DateTime.Now;
                paymentSnappLog.IsActive = true;
                paymentSnappLog.IsDeleted = false;
                paymentSnappLog.JwtToken = token;
                if (!_service._paymentSnappLog.Add(paymentSnappLog).Success)
                {
                    Trace.TraceError("SnappPay could not save the payment for order {0}.", order.Id);
                    Response.StatusCode = 500;
                    return Content("ثبت پرداخت اسنپ‌پی انجام نشد. لطفاً دوباره تلاش کنید.", "text/plain");
                }

                return Json(response.Content);
            }
            catch (Exception ex)
            {
                Trace.TraceError("SnappPay start failed for order {0}: {1}.", orderId, ex.GetType().Name);
                Response.StatusCode = 500;
                return Content("خطایی در شروع پرداخت با اسنپ‌پی رخ داد. لطفاً دوباره تلاش کنید.", "text/plain");
            }
        }
        private string GetSnappReturnUrl(long orderId)
        {
            var oldCallback = ReadSnappCallbackUrl("snappLegacyReturnUrl");
            var newCallback = ReadSnappCallbackUrl("snappLegacyCallbackTarget");
            if (!Request.IsLocal && oldCallback != null && newCallback != null)
            {
                return oldCallback.OriginalString;
            }

            return Url.Action("CallBack", "PaymentSnapp", new { orderId }, Request.Url.Scheme);
        }

        [HttpPost]
        public ActionResult LegacyCallBack()
        {
            var oldCallback = ReadSnappCallbackUrl("snappLegacyReturnUrl");
            var newCallback = ReadSnappCallbackUrl("snappLegacyCallbackTarget");
            var requestUrl = Request.Url;
            if (oldCallback == null || newCallback == null ||
                !string.Equals(requestUrl.Host, oldCallback.Host, StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(requestUrl.AbsolutePath.TrimEnd('/'), oldCallback.AbsolutePath.TrimEnd('/'), StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(requestUrl.Query, oldCallback.Query, StringComparison.Ordinal))
            {
                return HttpNotFound();
            }

            if (!TryReadSnappTransactionId(out _) || string.IsNullOrWhiteSpace(Request.Form["state"]))
            {
                return new HttpStatusCodeResult(400);
            }

            Response.Cache.SetNoStore();
            Response.RedirectLocation = newCallback.AbsoluteUri;
            return new HttpStatusCodeResult(307);
        }

        private static Uri ReadSnappCallbackUrl(string key)
        {
            var setting = WebConfigurationManager.AppSettings[key];
            return Uri.TryCreate(setting, UriKind.Absolute, out var url) && url.Scheme == Uri.UriSchemeHttps
                ? url
                : null;
        }

        private bool TryReadSnappTransactionId(out int transactionId)
        {
            return int.TryParse(Request.Form["transactionId"], NumberStyles.None, CultureInfo.InvariantCulture, out transactionId)
                && transactionId > 0;
        }

        [HttpPost]
        [Route("callback/snapp")]
        public ActionResult CallBack(long? orderId)
        {
            if (!TryReadSnappTransactionId(out var transactionId))
            {
                return new HttpStatusCodeResult(400);
            }

            lock (SnappCallbackLock)
            {
                return CompleteSnappCallback(orderId, transactionId);
            }
        }

        private ActionResult CompleteSnappCallback(long? orderId, int transactionId)
        {
            var callBack = new CallBackViewModel { RefrenceId = "تأیید پرداخت اسنپ‌پی انجام نشد." };
            try
            {
                var attempts = _service._paymentSnappLog
                    .GetAll(log => log.UniqeOrderId == transactionId && log.IsActive && !log.IsDeleted)
                    .Take(2)
                    .ToList();
                if (attempts.Count != 1 || (orderId.HasValue && orderId.Value != attempts[0].OrderId))
                {
                    return HttpNotFound();
                }

                var paymentLog = attempts[0];
                var order = _service._order.GetById(paymentLog.OrderId);
                if (order == null || order.IsDeleted)
                {
                    return HttpNotFound();
                }

                if (order.IsPaid)
                {
                    return RedirectToAction("Index", "Home");
                }

                if (!string.Equals(Request.Form["state"], "OK", StringComparison.OrdinalIgnoreCase))
                {
                    ViewBag.Message = "پرداخت ناموفق است.";
                    return View(callBack);
                }

                if (!long.TryParse(Request.Form["amount"], NumberStyles.None, CultureInfo.InvariantCulture, out var amount) ||
                    amount <= 0 || amount != (long)order.TotalAmount * 10)
                {
                    return new HttpStatusCodeResult(400);
                }

                if (paymentLog.Status != "settle")
                {
                    if (paymentLog.Status != "verified" &&
                        (!ConfirmSnappPayment("verify", paymentLog, amount) || !SaveSnappPaymentStatus(paymentLog, "verified")))
                    {
                        return View(callBack);
                    }

                    if (!ConfirmSnappPayment("settle", paymentLog, amount) || !SaveSnappPaymentStatus(paymentLog, "settle"))
                    {
                        return View(callBack);
                    }
                }

                order.IsPaid = true;
                order.SaleReferenceId = transactionId.ToString(CultureInfo.InvariantCulture);
                order.PaymentDate = DateTime.Now;
                order.OrderStatus = OrderStatus.InProgress;
                order.LastModifiedDate = DateTime.Now;
                order.PaymentAmount = order.TotalAmount;
                if (!_service._order.Update(order).Success)
                {
                    return View(callBack);
                }

                ViewBag.Message = "پرداخت با موفقیت انجام شد.";
                ViewBag.SaleReferenceId = order.SaleReferenceId;
                RemoveCookie("basket-podkala");
                RemoveCookie("discount");

                try
                {
                    foreach (var log in SendSms.SendSuccessPurchaseToAdmin(order.Id.ToString()))
                        _service._smslog.Add(log);
                }
                catch (Exception exception)
                {
                    Trace.TraceError("Admin purchase SMS log for order {0}: {1}", order.Id, exception.GetType().Name);
                }

                // Update products stock
                var orderDetails = _service._orderDetail.GetAll(o => o.OrderId == order.Id).ToList();
                foreach (var orderDetail in orderDetails)
                {
                    var product = _service._product.FirstOrDefault(p => p.Id == orderDetail.ProductId);
                    if (product != null)
                    {
                        product.Quantity -= orderDetail.Quantity;
                        product.IsAvailable = product.Quantity > 0;
                        _service._product.Update(product);

                        if (product.ParentId != null)
                        {
                            var parentProduct = _service._product.FirstOrDefault(p => p.Id == product.ParentId);
                            parentProduct.Quantity -= orderDetail.Quantity;
                            parentProduct.IsAvailable = parentProduct.Quantity > 0;
                            _service._product.Update(parentProduct);
                        }
                    }
                }
                if (order.DiscountCodeId != null)
                {
                    var discount = _service._discountcode.GetById((long)order.DiscountCodeId);
                    if (discount != null && discount.IsMultiUsing == false)
                    {
                        discount.IsUsed = true;
                        _service._discountcode.Update(discount);
                    }
                }
     

                var cost = Cost.CreateSnappCommission(order.TotalAmount, DateTime.Now);
                cost.OrderId = order.Id;
                _service._cost.Add(cost);

                var user = _service._user.GetById(order.UserId);
                if (user != null)
                {
                    try
                    {
                        _service._smslog.Add(SendSms.SendThanksSmsV2(user.PhoneNumber, user.FullName, order.Id.ToString()));
                    }
                    catch (Exception exception)
                    {
                        System.Diagnostics.Trace.TraceError("Purchase SMS log for order {0}: {1}", order.Id, exception.GetType().Name);
                    }
                    if (order.UsedWalletAmount.HasValue && order.UsedWalletAmount > 0)
                    {
                        user.WalletAmount = user.WalletAmount - order.UsedWalletAmount.Value;
                        _service._user.Update(user);
                        UserWalletHistory userWalletHistory = new UserWalletHistory();
                        userWalletHistory.IsActive = true;
                        userWalletHistory.Status = "کاهش";
                        userWalletHistory.Amount = order.UsedWalletAmount.Value;
                        userWalletHistory.OrderId = order.Id;
                        userWalletHistory.UserId = order.UserId;
                        _service._userWalletHistory.Add(userWalletHistory);
                    }
                }

                callBack.Order = order;
                callBack.IsSuccess = true;
                callBack.OrderCode = order.Id.ToString();
                callBack.RefrenceId = order.SaleReferenceId;

                callBack.OrderDetails = orderDetails;
            }
            catch (Exception ex)
            {
                Trace.TraceError("SnappPay callback for transaction {0} failed: {1}.", transactionId, ex.GetType().Name);
                callBack.IsSuccess = false;
                callBack.RefrenceId = "خطای سیستمی. لطفاً با پشتیبانی سایت تماس بگیرید.";
            }
            return View(callBack);
        }

        private bool SaveSnappPaymentStatus(PaymentSnappLog paymentLog, string status)
        {
            paymentLog.Status = status;
            paymentLog.LastModifiedDate = DateTime.Now;
            return _service._paymentSnappLog.Update(paymentLog).Success;
        }

        private bool ConfirmSnappPayment(string operation, PaymentSnappLog paymentLog, long amount)
        {
            var verifying = operation == "verify";
            for (var attempt = 0; attempt < 2; attempt++)
            {
                var client = new RestClient($"{snappBaseUrl}/api/online/payment/v1/{operation}");
                client.Timeout = verifying ? 30000 : SnappRequestTimeoutMilliseconds;
                var request = new RestRequest(Method.POST);
                request.AddHeader("venture", "pod-kala");
                request.AddHeader("Authorization", paymentLog.JwtToken);
                var body = JsonConvert.SerializeObject(new { paymentToken = paymentLog.PaymentToken });
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                var response = client.Execute(request);
                var result = ReadSnappResponse<JObject>(response);
                if (result?.Value<bool?>("successful") == true)
                    return result["response"] is JObject details && MatchesSnappTransaction(details, paymentLog);

                // A definitive Verify rejection is final. A missing response needs reconciliation.
                if (verifying && response?.ResponseStatus == ResponseStatus.Completed &&
                    !string.IsNullOrWhiteSpace(response.Content))
                    return false;

                var status = SnappResultStatus(paymentLog, amount);
                if (status == (verifying ? "VERIFY" : "SETTLE"))
                    return true;
                if (status != (verifying ? "PENDING" : "VERIFY"))
                    return false;
            }
            return false;
        }

        private string SnappResultStatus(PaymentSnappLog paymentLog, long amount)
        {
            var client = new RestClient($"{snappBaseUrl}/api/online/payment/v1/status");
            client.Timeout = SnappRequestTimeoutMilliseconds;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", paymentLog.JwtToken);
            request.AddQueryParameter("paymentToken", paymentLog.PaymentToken);
            var result = ReadSnappResponse<JObject>(client.Execute(request));
            var details = result?["response"] as JObject;
            if (result?.Value<bool?>("successful") != true || details == null ||
                !MatchesSnappTransaction(details, paymentLog) || details.Value<long?>("amount") != amount)
                return null;

            return details.Value<string>("status");
        }

        private static bool MatchesSnappTransaction(JObject details, PaymentSnappLog paymentLog)
        {
            return details.Value<string>("transactionId") == paymentLog.UniqeOrderId.ToString(CultureInfo.InvariantCulture);
        }

        public decimal GetCartListAmount(List<cartItem> carts, decimal shippmentAmount)
        {
            decimal amount = 0;
            foreach (var item in carts)
            {
                amount = amount + (item.amount * item.count);
            }
            amount = amount + shippmentAmount;
            return amount;

        }
        public ActionResult GetSnappPayDescription(string total)
        {
            string numericString = total.Replace(",", "").Replace(" تومان", "").Trim();
            decimal amount = Convert.ToDecimal(numericString);
            var accessToken = GetToken(out var authResponse);
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                return SnappGatewayError("AUTH", authResponse);
            }

            var client = new RestClient($"{snappBaseUrl}/api/online/offer/v1/eligible?amount=" + amount * 10);
            client.Timeout = SnappRequestTimeoutMilliseconds;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", "Bearer " + accessToken);
            request.AddHeader("Cookie", "ffebcfa09c3ba2a82f8f6eca94a194aa=a29ec40d9e0256fcdbea59fd9db3b4c8");
            var response = client.Execute(request);
            if (response?.IsSuccessful != true || string.IsNullOrWhiteSpace(response.Content))
            {
                return SnappGatewayError("ELIGIBLE", response);
            }

            return Json(response.Content, JsonRequestBehavior.AllowGet);
        }

        private string GetToken(out IRestResponse response)
        {
            var client_id = "pod-kala";
            var client_secret = "889v55wGCP5Uh83V";
            //var client_secret = "FcQn3JQPSZx2v1lr";
            byte[] toEncodeAsBytes = System.Text.ASCIIEncoding.ASCII.GetBytes(client_id + ":" + client_secret);
            var authorize = System.Convert.ToBase64String(toEncodeAsBytes);
            var client = new RestClient($"{snappBaseUrl}/api/online/v1/oauth/token");
            client.Timeout = SnappRequestTimeoutMilliseconds;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            request.AddHeader("Authorization", $"Basic {authorize}");
            request.AddHeader("Cookie", "782cc0df5bbe0cb9f23ffc58d5fc0f4a=13434e10170453f69735f796e6eed22d");
            request.AddParameter("grant_type", "password");
            request.AddParameter("scope", "online-merchant");
            request.AddParameter("username", "pod-kala-purchase");
            request.AddParameter("password", "IjXhsRd4sVV0w9NH");
            //request.AddParameter("password", "MyAMrlK38nH6z7Lu");
            response = client.Execute(request);
            return ReadSnappResponse<SnappAuthenticateViewModel>(response)?.access_token?.Trim();
        }

        private static T ReadSnappResponse<T>(IRestResponse response) where T : class
        {
            if (response?.IsSuccessful != true || string.IsNullOrWhiteSpace(response.Content))
            {
                return null;
            }

            try
            {
                return JsonConvert.DeserializeObject<T>(response.Content);
            }
            catch (JsonException)
            {
                return null;
            }
        }

        private static string ReadSnappErrorMessage(IRestResponse response)
        {
            if (string.IsNullOrWhiteSpace(response?.Content))
            {
                return null;
            }

            try
            {
                var errorData = JObject.Parse(response.Content)["errorData"] as JObject;
                var messageToken = errorData?["message"];
                if (messageToken?.Type != JTokenType.String)
                {
                    return null;
                }

                var message = ((string)messageToken).Trim();
                return message.Length > 0 && message.Length <= 1000 ? message : null;
            }
            catch (JsonException)
            {
                return null;
            }
        }

        private ContentResult SnappGatewayError(string stage, IRestResponse response, long? orderId = null)
        {
            int statusCode = response == null ? 0 : (int)response.StatusCode;
            var status = statusCode == 0 ? (response?.ResponseStatus.ToString() ?? "NoResponse") : statusCode.ToString();
            var code = $"SNAPP-{stage}-{status}";
            Trace.TraceWarning("SnappPay order {0}: {1}.", orderId, code);

            Response.StatusCode = 502;
            Response.TrySkipIisCustomErrors = true;
            Response.AppendToLog("&snapp=" + code);
            var message = ReadSnappErrorMessage(response)
                ?? "درگاه اسنپ‌پی نتوانست درخواست را تکمیل کند. لطفاً دوباره تلاش کنید یا از درگاه دیگری استفاده کنید.";
            return Content($"{message}\nکد خطا: {code}", "text/plain");
        }

        public void RemoveCookie(string name)
        {
            if (Request.Cookies[name] != null)
            {
                var cookie = new System.Web.HttpCookie(name)
                {
                    Expires = DateTime.Now.AddDays(-1)
                };
                Response.Cookies.Add(cookie);
            }
        }
    }
}
