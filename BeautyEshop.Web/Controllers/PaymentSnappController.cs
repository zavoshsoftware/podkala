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
            ViewBag.OrderId = id;
            return View();
        }
        public ActionResult Pay(long orderId)
        {
            // این کل اکشن قبلاً هیچ try/catch نداشت، پس هر exception (شماره موبایل خالی،
            // ShipmentAmount/DiscountAmount تهی، رد شدن درخواست توسط اسنپ و...) باعث یه
            // خطای خام 500 می‌شد که سمت کاربر (customErrors=RemoteOnly پیش‌فرض) هیچ جزئیاتی
            // نشون نمی‌داد. الان هر مرحله validate می‌شه و پیام خطای مشخص برمی‌گرده.
            try
            {
                var order = _service._order.GetById(orderId);
                if (order == null)
                {
                    Response.StatusCode = 400;
                    return Content("سفارش مورد نظر پیدا نشد.");
                }

                var uniqueCode = _service._paymentUniqueCodes.GetAll().OrderByDescending(o => o.OrderId).FirstOrDefault();
                long uniqueCodeId = 10000;
                if (uniqueCode != null)
                    uniqueCodeId = uniqueCode.Id;
                var orderdetails = _service._orderDetail.GetActiveEntites().Where(o => o.OrderId == order.Id).ToList();
                PaymentUniqueCodes paymentUniqeCode = new PaymentUniqueCodes();
                paymentUniqeCode.OrderId = orderId;
                paymentUniqeCode.Id = uniqueCodeId + 1;
                paymentUniqeCode.IsActive = true;
                _service._paymentUniqueCodes.Add(paymentUniqeCode);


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

                PaymentSnappViewModel paymentSnappViewModel = new PaymentSnappViewModel()
                {
                    amount = (long)order.TotalAmount * 10,
                    mobile = cellNum,
                    discountAmount = (long)(order.DiscountAmount ?? 0) * 10,
                    externalSourceAmount = 0,
                    returnURL = Url.Action("CallBack", "PaymentSnapp", new { orderId = order.Id }, Request.Url.Scheme),
                    transactionId = (int)paymentUniqeCode.Id,
                    paymentMethodTypeDto = "INSTALLMENT",
                    cartList = cartList,
                };
                var client = new RestClient($"{snappBaseUrl}/api/online/payment/v1/token");
                client.Timeout = -1;
                var token = "Bearer " + GetToken();
                var request = new RestRequest(Method.POST);
                request.AddHeader("Authorization", token);
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Cookie", "ffebcfa09c3ba2a82f8f6eca94a194aa=cfbabaa1bfec30ae3a85ec8c63991f83");


                var body = JsonConvert.SerializeObject(paymentSnappViewModel);
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                if (!response.IsSuccessful || string.IsNullOrEmpty(response.Content))
                {
                    Response.StatusCode = 502;
                    return Content("درگاه اسنپ در حال حاضر پاسخ‌گو نیست. لطفاً چند لحظه دیگر دوباره تلاش کنید یا از درگاه دیگری استفاده کنید.");
                }

                PaymentSnappResultViewModel paymentResponse;
                try
                {
                    paymentResponse = JsonConvert.DeserializeObject<PaymentSnappResultViewModel>(response.Content);
                }
                catch (JsonException)
                {
                    paymentResponse = null;
                }

                // successful=false یا نبودِ paymentToken یعنی اسنپ درخواست رو رد کرده
                // (مثلاً سقف اعتبار کافی نیست یا حساب کاربر تأیید نشده) - این حالت برای
                // «بعضی از کاربرا» طبیعیه، نه یه باگ سرور
                if (paymentResponse == null || !paymentResponse.successful ||
                    paymentResponse.response == null || string.IsNullOrEmpty(paymentResponse.response.paymentToken))
                {
                    Response.StatusCode = 502;
                    return Content("درگاه اسنپ درخواست پرداخت شما را نپذیرفت. ممکن است سقف اعتبار شما کافی نباشد یا حساب شما نزد اسنپ تأیید نشده باشد. لطفاً از درگاه دیگری استفاده کنید.");
                }

                PaymentSnappLog paymentSnappLog = new PaymentSnappLog();
                paymentSnappLog.OrderId = orderId;
                paymentSnappLog.UniqeOrderId = (int)paymentUniqeCode.Id;
                paymentSnappLog.Status = "verify";
                paymentSnappLog.PaymentToken = paymentResponse.response.paymentToken;
                paymentSnappLog.CreationDate = DateTime.Now;
                paymentSnappLog.IsActive = true;
                paymentSnappLog.IsDeleted = false;
                paymentSnappLog.JwtToken = token;
                _service._paymentSnappLog.Add(paymentSnappLog);
                return Json(response.Content, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Content("خطایی در برقراری ارتباط با درگاه اسنپ رخ داد: " + ex.Message);
            }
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
            request.AddHeader("venture", "zheen-beauty");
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
            request.AddHeader("venture", "zheen-beauty");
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
            string result = "";
            string numericString = total.Replace(",", "").Replace(" تومان", "").Trim();
            decimal amount = Convert.ToDecimal(numericString);
            var client = new RestClient($"{snappBaseUrl}/api/online/offer/v1/eligible?amount=" + amount * 10);
            client.Timeout = -1;
            var token = "Bearer " + GetToken();
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", token);
            request.AddHeader("Cookie", "ffebcfa09c3ba2a82f8f6eca94a194aa=a29ec40d9e0256fcdbea59fd9db3b4c8");
            IRestResponse response = client.Execute(request);
            result = response.Content;
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public string GetToken()
        {
            var client_id = "zheen-beauty";
            var client_secret = "zkc0sHywc~6tWhVZ";
            byte[] toEncodeAsBytes = System.Text.ASCIIEncoding.ASCII.GetBytes(client_id + ":" + client_secret);
            var authorize = System.Convert.ToBase64String(toEncodeAsBytes);
            var client = new RestClient($"{snappBaseUrl}/api/online/v1/oauth/token");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            request.AddHeader("Authorization", $"Basic {authorize}");
            request.AddHeader("Cookie", "782cc0df5bbe0cb9f23ffc58d5fc0f4a=13434e10170453f69735f796e6eed22d");
            request.AddParameter("grant_type", "password");
            request.AddParameter("scope", "online-merchant");
            request.AddParameter("username", "zheen-beauty-purchase");
            request.AddParameter("password", "YX*G~Wx8dQTOVOsb");
            IRestResponse response = client.Execute(request);
            SnappAuthenticateViewModel snappPayViewModel = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<SnappAuthenticateViewModel>(response.Content);
            return snappPayViewModel.access_token;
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