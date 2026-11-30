using Core.Enums;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json.Linq;
using System.Web.Configuration;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class PaymentDigipayController : BaseAdminController
    {
        public PaymentDigipayController(ServiceCollections service) : base(service)
        {
        }
        private readonly string digipayUserName = WebConfigurationManager.AppSettings["digipayUserName"];
        private readonly string digipayPassword = WebConfigurationManager.AppSettings["digipayPassword"];
        private readonly string digipayClientId = WebConfigurationManager.AppSettings["digipayClientId"];
        private readonly string digipayClientSecret = WebConfigurationManager.AppSettings["digipayClientSecret"];
        // GET: Admin/PaymentDigipay
        public ActionResult Refund(long id)
        {
            var order = _service._order.GetById(id);
            var digipayLog = _service._paymentDigipayLog.GetActiveEntites(o => o.Status == "SUCCESS").OrderByDescending(o => o.CreationDate)
                .FirstOrDefault();
            if (digipayLog != null)
            {
                HttpClient client = new HttpClient();
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, $"https://api.mydigipay.com/digipay/api/refunds?type={digipayLog.Type}");
                string token = GetToken();
                request.Headers.Add("Authorization", $"Bearer {token}");
                var requestBody = new
                {
                    providerId = digipayLog.providerId,
                    amount = (long)digipayLog.amount,
                    saleTrackingCode = digipayLog.trackingCode,
                    product = "product-5"
                };
                string json = JsonConvert.SerializeObject(requestBody);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
                request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                HttpResponseMessage response = client.SendAsync(request).Result;
                response.EnsureSuccessStatusCode();
                string responseBody = response.Content.ReadAsStringAsync().Result;
                order.CancelDate = DateTime.Now;
                order.OrderStatus = OrderStatus.Canceled;
                _service._order.Update(order);

                var orderDetails = order.OrderDetails.Where(od => od.IsDeleted == false).ToList();
                if (orderDetails != null)
                {
                    foreach(var detail in orderDetails)
                    {
                        detail.Product.Quantity = detail.Product.Quantity + detail.Quantity;
                        if (detail.Product.Quantity > 0)
                            detail.Product.IsAvailable = true;
                        _service._product.Update(detail.Product);
                        if (detail.Product.Parent != null)
                        {
                            detail.Product.Parent.Quantity = detail.Product.Parent.Quantity + detail.Quantity;
                            if (detail.Product.Parent.Quantity > 0)
                                detail.Product.Parent.IsAvailable = true;
                            _service._product.Update(detail.Product.Parent);
                        }
                    }
                }
            }
            return Redirect("/admin/orders");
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
    }
}