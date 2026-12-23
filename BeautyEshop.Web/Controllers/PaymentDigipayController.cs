using BeautyEshop.Models.Entities.Digipay;
using BeautyEshop.Models.Entities.Order;
using BeautyEshop.Models.Entities.Product;
using BeautyEshop.Models;
using BeautyEshop.Web.Helpers;
using Helpers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Mvc;
using ZarinPal;
using Core.Enums;
using BeautyEshop.Web.ViewModels.Order;
using Newtonsoft.Json.Linq;
using System.Web.Configuration;
using System.Net;
using BeautyEshop.Models.Entities.Cost;
using BeautyEshop.Models.Entities.User;

namespace BeautyEshop.Web.Controllers
{
    public class PaymentDigipayController : BaseController
    {
        public PaymentDigipayController(ServiceCollections service) : base(service)
        {
        }
        // GET: PaymentDigipay
        private readonly string digipayUserName = WebConfigurationManager.AppSettings["digipayUserName"];
        private readonly string digipayPassword = WebConfigurationManager.AppSettings["digipayPassword"];
        private readonly string digipayClientId = WebConfigurationManager.AppSettings["digipayClientId"];
        private readonly string digipayClientSecret = WebConfigurationManager.AppSettings["digipayClientSecret"];

        public ActionResult Index(long? id)
        {
            ViewBag.OrderId = id;
            return View();
        }
        [HttpPost]
        public JsonResult Pay(long orderId)
        {
            try
            {
                var order = _service._order.GetById(orderId);
                var basketDetailsDto = new
                {
                    items = order.OrderDetails.Where(od => od.IsDeleted == false && od.IsActive).Select(od => new
                    {
                        sellerId = "55",
                        supplierId = "55",
                        productCode = od.Product.Barcode,
                        brand = "",
                        productType = 1,
                        count = od.Quantity,
                        categoryId = od.Product.ProductGroup?.Id
                    }).ToArray(),
                    basketId = $"{order.Id}"
                };
                var payload = new
                {
                    cellNumber = order.User.PhoneNumber,
                    amount = order.TotalAmount * 10,
                    providerId = order.Id.ToString(),
                    callbackUrl = Url.Action("CallBack", "PaymentDigipay", new { orderCode = order.Id }, Request.Url.Scheme),
                    basketDetailsDto = basketDetailsDto
                };
                var json = JsonConvert.SerializeObject(payload);
                var request = new HttpRequestMessage(HttpMethod.Post, "https://api.mydigipay.com/digipay/api/tickets/business?type=11");
                var token = GetToken();
                request.Headers.Add("Agent", "WEB");
                request.Headers.Add("Digipay-Version", "2022-02-02");
                request.Headers.Add("Authorization", $"Bearer {token}");
                request.Headers.Add("Cookie", "TS016dc5c0=01faf121e31c818635f83c95ff1caeec02d4fb08e9470a3553c8d1acc532b72a67d72ed3c107c07684f0459c369c2dbfcc82dbadf2; TS016dc5c0=01faf121e33e8f1ed2a1b91cb077d3a6c3fb83a0f7a04ea032cb6faf799c0a4add59f34bbe3f59adb22b8bc33443d5318984a8c7b6");
                var contentString = json;
                request.Content = new StringContent(contentString, Encoding.UTF8, "application/json");
                var client = new HttpClient();
                var response = client.SendAsync(request).Result;
                if(response.StatusCode == (HttpStatusCode)422)
                {
                    TempData["emptyDigipay"] = true;
                    return Json(new {error = "emptyWallet"});
                }
                response.EnsureSuccessStatusCode();
                var responseString = response.Content.ReadAsStringAsync().Result;
                var jsonObj = JObject.Parse(responseString);
                var redirectUrl = jsonObj["redirectUrl"]?.ToString();
                return Json(redirectUrl);
            }
            catch(Exception ex)
            {
                return Json(new {error = ex.Message});
            }
        }
        public string GetToken()
        {
            var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Post, "https://api.mydigipay.com/digipay/api/oauth/token");
            request.Headers.Add("Authorization", "Basic bmljb2xhc2xlYXRoZXItY2xpZW50LWlkOlhWY3godSk5MFFzMlNXMg");
            request.Headers.Add("Cookie", "TS016dc5c0=01faf121e3f27e32ef9b84b4e766a1c9b94b2d8ea0e9b330e34d4da082ac07188ae43136c9bdf8d7e3a9ab92489dda16ed5805ff63");
            var content = new MultipartFormDataContent();
            content.Add(new StringContent(digipayUserName), "username");
            content.Add(new StringContent(digipayPassword), "password");
            content.Add(new StringContent("password"), "grant_type");
            request.Content = content;
            var response = client.SendAsync(request).Result;
            response.EnsureSuccessStatusCode();
            var responseString = response.Content.ReadAsStringAsync().Result;
            var jsonObj = JObject.Parse(responseString);
            var accessToken = jsonObj["access_token"]?.ToString();
            return accessToken;
        }
        //[HttpPost]
        [Route("PaymentDigipay/CallBack/{orderCode}")]
        public ActionResult     CallBack(int orderCode, int type, string rrn,
            string psp, long amount, long providerId, string trackingCode, string result)
        {
            var request = HttpContext.Request;
            CallBackViewModel callBack = new CallBackViewModel();
            try
            {
                var order = _service._order.FirstOrDefault(o =>o.IsActive && o.Id == orderCode);
                PaymentDigipayLog paymentDigipayLog = new PaymentDigipayLog();
                paymentDigipayLog.OrderId = order.Id;
                paymentDigipayLog.Status = result;
                paymentDigipayLog.amount = amount;
                paymentDigipayLog.CreationDate = DateTime.Now;
                paymentDigipayLog.IsActive = true;
                paymentDigipayLog.IsDeleted = false;
                paymentDigipayLog.trackingCode = trackingCode;
                paymentDigipayLog.providerId = providerId.ToString();
                paymentDigipayLog.Type = type;
                _service._paymentDigipayLog.Add(paymentDigipayLog);
                if (result == "SUCCESS")
                {
                    DigipayCallBackVerify(trackingCode , type , providerId);
                    if (!order.IsPaid)
                    {
                        UpdateOrder(order.Id, trackingCode);
                        NotifyAdminsOfPurchase(order.Id.ToString());

                        callBack.Order = order;
                        callBack.IsSuccess = true;
                        callBack.OrderCode = order.Id.ToString();
                        callBack.RefrenceId = trackingCode;

                        callBack.OrderDetails = _service._orderDetail.GetActiveEntites(c => c.OrderId == order.Id && c.IsDeleted == false).ToList();


                        foreach (OrderDetail orderDetail in callBack.OrderDetails)
                        {
                            Product product = orderDetail.Product;
                            product.Quantity = orderDetail.Product.Quantity - orderDetail.Quantity;

                            if (product.Quantity <= 0)
                            {
                                product.IsAvailable = false;
                            }

                            _service._product.Update(product);

                            product.Parent.Quantity = product.Parent.Quantity - orderDetail.Quantity;

                            if (product.Parent.Quantity <= 0)
                            {
                                product.Parent.IsAvailable = false;
                            }

                            _service._product.Update(product.Parent);
                        }

                        RemoveCookie("basket-podkala");
                        RemoveCookie("discount");

             

                        //add digipayCost
                        Cost cost = new Cost()
                        {
                            Amount = (decimal)order.TotalAmount * (decimal)0.06m,
                            CreationDate = DateTime.Now,
                            CostDate = DateTime.Now,
                            CostTypeId = 2,
                            IsActive = true,
                            IsDeleted = false,
                            Title = "کارمزد دیجی پی",
                            OrderId = order.Id
                        };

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
                    }
                    else
                    {
                        return Redirect("/");
                    }
                }
                else
                {
                    callBack.IsSuccess = false;
                    callBack.RefrenceId = trackingCode;
                }
            }
            catch (Exception ex)
            {
                callBack.IsSuccess = false;
                callBack.RefrenceId = "خطا سیستمی. لطفا با پشتیبانی سایت تماس بگیرید";
            }
            return View(callBack);
        }
        //old code
        //public string DigipayCallBackVerify(string trackingCode, int type)
        //{
        //    HttpClient client = new HttpClient();
        //    HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, $"https://api.mydigipay.com/digipay/api/purchases/verify/{trackingCode}?type={type}");
        //    string token = GetToken();
        //    request.Headers.Add("Authorization", $"Bearer {token}");
        //    request.Content = new StringContent("");
        //    request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        //    HttpResponseMessage response = client.SendAsync(request).Result;
        //    response.EnsureSuccessStatusCode();
        //    string responseBody = response.Content.ReadAsStringAsync().Result;
        //    return responseBody;
        //}

        public string DigipayCallBackVerify(string trackingCode, int type, long providerId)
        {
            HttpClient client = new HttpClient();

            HttpRequestMessage request = new HttpRequestMessage(
                HttpMethod.Post,
                $"https://api.mydigipay.com/digipay/api/purchases/verify?type={type}"
            );

            string token = GetToken();
            request.Headers.Add("Authorization", $"Bearer {token}");

            var bodyObject = new
            {
                trackingCode = trackingCode,
                providerId = providerId.ToString()
            };

            string jsonBody = Newtonsoft.Json.JsonConvert.SerializeObject(bodyObject);

            request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            HttpResponseMessage response = client.SendAsync(request).Result;
            response.EnsureSuccessStatusCode();

            string responseBody = response.Content.ReadAsStringAsync().Result;
            return responseBody;
        }

        public void RemoveCookie(string name)
        {
            if (Request.Cookies[name] != null)
            {
                var cookie = new HttpCookie(name)
                {
                    Expires = DateTime.Now.AddDays(-1)
                };
                Response.Cookies.Add(cookie);
                Request.Cookies.Remove(name);
            }
        }
        private void NotifyAdminsOfPurchase(string orderCode)
        {
            try
            {
                foreach (var log in SendSms.SendSuccessPurchaseToAdmin(orderCode))
                    _service._smslog.Add(log);
            }
            catch (Exception exception)
            {
                System.Diagnostics.Trace.TraceError("Admin purchase SMS log for order {0}: {1}", orderCode, exception.GetType().Name);
            }
        }

        public void UpdateOrder(long orderId, string refId)
        {
            Order order = _service._order.GetById(orderId);

            order.IsPaid = true;
            order.PaymentDate = DateTime.Now;
            order.SaleReferenceId = refId;
            order.OrderStatus = OrderStatus.InProgress;
            order.LastModifiedDate = DateTime.Now;
            order.PaymentAmount = order.TotalAmount;

            _service._order.Update(order);
        }
    }


}
