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
using System.Linq;
using System.Threading.Tasks;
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
                    paymentUniqeCode.Id <= 0 || paymentUniqeCode.Id > int.MaxValue)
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
                    returnURL = GetSnappReturnUrl(order.Id),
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
            var requestUrl = Request.Url;
            var demoReturnUrl = WebConfigurationManager.AppSettings["snappDemoReturnUrl"];
            if (string.Equals(requestUrl.Host, "demo.podkala.com", StringComparison.OrdinalIgnoreCase) &&
                Uri.TryCreate(demoReturnUrl, UriKind.Absolute, out var callbackUri) &&
                callbackUri.Scheme == Uri.UriSchemeHttps)
            {
                return callbackUri.OriginalString;
            }

            return Url.Action("CallBack", "PaymentSnapp", new { orderId }, requestUrl.Scheme);
        }

        [Route("callback/snapp")]
        public ActionResult CallBack(long orderId)
        {
            var order = _service._order.GetById(orderId);
            CallBackViewModel callBack = new CallBackViewModel();
            try
            {
                string statusData = SnappResultStatus(orderId);
                if (string.IsNullOrEmpty(statusData))
                {
                    Task.Delay(30000);
                    CallBack(orderId);
                }
                var statusResult = JObject.Parse(statusData);
                int refrenceId = 0;


                long transactionId = 0;
                PaymentSnappLog paymentSnappLog = _service._paymentSnappLog.GetAll().OrderByDescending(d => d.CreationDate)
                    .FirstOrDefault(d => d.OrderId == orderId);

                if ((bool)statusResult["successful"] == true)
                {

                    string verifyData = SnappCallBackVerify(orderId);
                    var verifyResult = JObject.Parse(verifyData);
                    string settleData = SnappCallBackSettle(orderId);
                    var settleResult = JObject.Parse(settleData);
                    refrenceId = Int32.Parse(settleResult["response"]["transactionId"].ToString());
                    transactionId = Convert.ToInt64(refrenceId);
                    ViewBag.Message = "پرداخت با موفقیت انجام شد.";
                    RemoveCookie("basket-Zhean");
                    RemoveCookie("discount");
                    if (!order.IsPaid)
                    {
                        order.IsPaid = true;

                        order.SaleReferenceId = transactionId.ToString();
                        order.PaymentDate = DateTime.Now;
                        order.OrderStatus = OrderStatus.InProgress;
                        order.LastModifiedDate = DateTime.Now;
                        order.PaymentAmount = order.TotalAmount;
                        _service._order.Update(order);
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
                        paymentSnappLog.Status = "settle";
                        paymentSnappLog.LastModifiedDate = DateTime.Now;
                        _service._paymentSnappLog.Update(paymentSnappLog);
                        ViewBag.SaleReferenceId = refrenceId.ToString();


                        SendSms.SendCommonSms("09124806404", "یک سفارش در سایت ژین ثبت گردید. - اسنپ پی");
                        SendSms.SendCommonSms("09113673608", "یک سفارش در سایت ژین ثبت گردید.- اسنپ پی");

                        //add snappCost
                        Cost cost = new Cost()
                        {
                            Amount = order.TotalAmount * 0.11m,
                            CreationDate = DateTime.Now,
                            CostDate = DateTime.Now,
                            CostTypeId = 2,
                            IsActive = true,
                            IsDeleted = false,
                            Title = "کارمزد اسنپ",
                            OrderId = order.Id
                        };

                        _service._cost.Add(cost);

                        var user = _service._user.GetById(order.UserId);
                        if (user != null)
                        {
                            _service._smslog.Add(SendSms.SendThanksSmsV2(user.PhoneNumber, order.Id.ToString()));
                            if (order.UsedWalletAmount.HasValue && order.UsedWalletAmount > 0)
                            {
                                user.WalletAmount = user.WalletAmount - order.UsedWalletAmount.Value;
                                _service._user.Update(user);
                                UserWalletHistory userWalletHistory = new UserWalletHistory();
                                userWalletHistory.IsActive = true;
                                userWalletHistory.Status = "کاهش";
                                userWalletHistory.Amount = order.UsedWalletAmount.Value;
                                userWalletHistory.OrderId = orderId;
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
                    else
                        return Redirect("/");


                }
                else
                {
                    var paymentlog = _service._paymentSnappLog.GetAll().OrderByDescending(x => x.CreationDate).FirstOrDefault();
                    refrenceId = paymentlog.UniqeOrderId;
                    transactionId = Convert.ToInt64(refrenceId);
                    ViewBag.Message = "پرداخت ناموفق است.";
                    paymentSnappLog.Status = "revert";
                    paymentSnappLog.LastModifiedDate = DateTime.Now;
                    _service._paymentSnappLog.Update(paymentSnappLog);
                    ViewBag.SaleReferenceId = "**************";
                    callBack.IsSuccess = false;
                    callBack.RefrenceId = "414";
                    if (order != null)
                    {
                        callBack.Order = order;
                        callBack.OrderDetails = _service._orderDetail.GetActiveEntites(c => c.OrderId == order.Id && c.IsDeleted == false).ToList();
                    }
                    callBack.IsSuccess = false;
                    callBack.RefrenceId = "**************";
                }
            }
            catch (Exception)
            {
                callBack.IsSuccess = false;
                callBack.RefrenceId = "خطا سیستمی. لطفا با پشتیبانی سایت تماس بگیرید";
            }
            return View(callBack);
        }
        public string SnappCallBackSettle(long orderId)
        {

            string result = "";
            //var snappBaseUrl = "https://fms-gateway-staging.apps.public.okd4.teh-1.snappcloud.io";
            var paymentLog = _service._paymentSnappLog.GetAll().OrderByDescending(p => p.CreationDate).FirstOrDefault(p => p.OrderId == orderId);

            var client = new RestClient($"{snappBaseUrl}/api/online/payment/v1/settle");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("venture", "pod-kala");
            request.AddHeader("Authorization", paymentLog.JwtToken);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Cookie", "77371c91c7d0d296fbc24713530abdd5=c1f07daf998c1d2256a24e529823a476; 77371c91c7d0d296fbc24713530abdd5=68c40e1038b2fb4131984c4b3e56fc91");
            var body = @"{" + "\n" +
                       @"  ""paymentToken"": " + '"' + paymentLog.PaymentToken + '"' + "\n" +
                       @"}";
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            result = response.Content;
            return result;
        }
        public string SnappCallBackVerify(long orderId)
        {

            string result = "";
            var paymentLog = _service._paymentSnappLog.GetAll().OrderByDescending(p => p.CreationDate).FirstOrDefault(p => p.OrderId == orderId);

            var client = new RestClient($"{snappBaseUrl}/api/online/payment/v1/verify");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("venture", "pod-kala");
            request.AddHeader("Authorization", paymentLog.JwtToken);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Cookie", "77371c91c7d0d296fbc24713530abdd5=c1f07daf998c1d2256a24e529823a476; 77371c91c7d0d296fbc24713530abdd5=68c40e1038b2fb4131984c4b3e56fc91");
            var body = @"{" + "\n" +
                                  @"  ""paymentToken"": " + '"' + paymentLog.PaymentToken + '"' + "\n" +
                                  @"}";
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            result = response.Content;
            return result;
        }
        public string SnappResultStatus(long orderId)
        {

            string SnappResultStatus = "";
            var paymentLog = _service._paymentSnappLog.GetAll().OrderByDescending(p => p.CreationDate).FirstOrDefault(p => p.OrderId == orderId);
            var client = new RestClient($"{snappBaseUrl}/api/online/payment/v1/status?paymentToken=" + paymentLog.PaymentToken);
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            paymentLog.JwtToken = paymentLog.JwtToken;
            request.AddHeader("Authorization", paymentLog.JwtToken);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Cookie", "77371c91c7d0d296fbc24713530abdd5=c1f07daf998c1d2256a24e529823a476; 77371c91c7d0d296fbc24713530abdd5=68c40e1038b2fb4131984c4b3e56fc91; 782cc0df5bbe0cb9f23ffc58d5fc0f4a=13434e10170453f69735f796e6eed22d");
            var body = @"";
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            SnappResultStatus = response.Content;
            return SnappResultStatus;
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