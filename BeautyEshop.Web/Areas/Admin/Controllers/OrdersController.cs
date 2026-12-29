using System;
using Helpers;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using Service.IService;
using BeautyEshop.Models;
using System.Net;
using System.Web;
using System.Web.Mvc;
using BeautyEshop.Models;
using BeautyEshop.Models.Entities.Order;
using Core.Enums;
using Services.Dto;
using BeautyEshop.Web.ViewModels.Order;
using BeautyEshop.Models.Entities.User;
using System.Data.Entity.Validation;
using System.Diagnostics;
using System.CodeDom.Compiler;
using BeautyEshop.Models.Entities.Product;
using BeautyEshop.Models.Entities.Inventory;
using BeautyEshop.Web.Areas.Admin.Data.DataImport;
using BeautyEshop.Web.Helpers;
using BeautyEshop.Web.ViewModels.Report;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using BeautyEshop.Models.Entities.Snapp;
using Newtonsoft.Json.Linq;
using RestSharp;
using System.Web.Configuration;
using BeautyEshop.Models.Entities.Cost;
using BeautyEshop.Web.ViewModels.Snapp;
using BeautyEshop.Web.ViewModels.Admin;
using ViewModels.Order;
using DocumentFormat.OpenXml.Office2010.Excel;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using DocumentFormat.OpenXml.Bibliography;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class OrdersController : BaseAdminController
    {

        public OrdersController(ServiceCollections service) : base(service)
        {
        }
        private readonly string digipayUserName = WebConfigurationManager.AppSettings["digipayUserName"];
        private readonly string digipayPassword = WebConfigurationManager.AppSettings["digipayPassword"];
        private readonly string digipayClientId = WebConfigurationManager.AppSettings["digipayClientId"];
        private readonly string digipayClientSecret = WebConfigurationManager.AppSettings["digipayClientSecret"];
        private readonly string snappBaseUrl = WebConfigurationManager.AppSettings["snappBaseUrl"];
        // GET: Admin/Orders
        public ActionResult Index(long? id, long? userId, string fromDateText = null, string toDateText = null)
        {
            if (HttpContext.User.Identity.IsAuthenticated)
            {
                var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                // string role = identity.FindFirst(System.Security.Claims.ClaimTypes.Role).Value;
                //if (identity.Name == "5")
                //{
                //    return Redirect("/accounts/LogOff");
                //}
            }
            List<Order> orders = new List<Order>();
            orders = _service._order.GetAll().OrderByDescending(o => o.CreationDate).ToList();
            if (userId != null)
                orders = orders.Where(o => o.IsPaid == true && o.UserId == userId).OrderByDescending(o => o.CreationDate).ToList();
            if (id != null)
                orders = orders.Where(x => x.OrderStatus == (OrderStatus)id).OrderByDescending(o => o.CreationDate).ToList();

            DateTime? fromDate = null;
            DateTime? toDateExclusive = null;
            try
            {
                if (!String.IsNullOrWhiteSpace(fromDateText))
                    fromDate = DateConvertor.ToGregorianDate(fromDateText.Trim()).Date;

                if (!String.IsNullOrWhiteSpace(toDateText))
                    toDateExclusive = DateConvertor.ToGregorianDate(toDateText.Trim()).Date.AddDays(1);

                if (fromDate.HasValue && toDateExclusive.HasValue && fromDate.Value >= toDateExclusive.Value)
                    throw new ArgumentException("تاریخ شروع نباید بعد از تاریخ پایان باشد.");

                if (fromDate.HasValue)
                    orders = orders.Where(o => o.CreationDate >= fromDate.Value).ToList();

                if (toDateExclusive.HasValue)
                    orders = orders.Where(o => o.CreationDate < toDateExclusive.Value).ToList();
            }
            catch (Exception ex) when (ex is ArgumentException || ex is ArgumentOutOfRangeException)
            {
                ViewBag.DateFilterError = ex.Message == "تاریخ شروع نباید بعد از تاریخ پایان باشد."
                    ? ex.Message
                    : "تاریخ واردشده معتبر نیست. تاریخ را از تقویم انتخاب کنید.";
            }

            ViewBag.FromDateText = fromDateText;
            ViewBag.ToDateText = toDateText;
            ViewBag.StatusId = id;
            ViewBag.UserId = userId;
            ViewBag.FilteredOrdersCount = orders.Count;
            ViewBag.FilteredOrdersTotalAmount = orders.Sum(o => o.TotalAmount);
            return View(orders.ToList());
        }

        // GET: Admin/Orders/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Order order = _service._order.GetById(id.Value);
            if (order == null)
            {
                return HttpNotFound();
            }
            List<OrderDetail> orderDetails = _service._orderDetail.GetAll(x => x.OrderId == order.Id).ToList();
            OrderDetailDto orderDetailViewModel = new OrderDetailDto()
            {
                Order = order,
                OrderDetails = orderDetails,
                UserOtherOrders = _service._order.GetAll(o => o.IsPaid && o.UserId == order.UserId && o.Id != id).ToList()
            };

            ViewBag.ShipmentTypeId = new SelectList(_service._shipmenttype.GetAll(), "Id", "Title", order.ShipmentTypeId);
            ViewBag.PackId = new SelectList(_service._pack.GetAll(), "Id", "Title", order.PackId);
            decimal costs = _service._cost.GetActiveEntites(c => c.OrderId == id).Sum(c => c.Amount);
            ViewBag.TotalCost = costs.ToString("n0");


            var shipmentCostType = _service._costType.FirstOrDefault(sct => sct.Title == "هزینه ارسال");
            if (shipmentCostType != null)
            {
                var shipmentCost = _service._cost.FirstOrDefault(c => c.CostTypeId == shipmentCostType.Id &&
                c.OrderId == id);
                if (shipmentCost != null)
                    ViewBag.ShipmentCostAmount = shipmentCost.Amount;
            }
            return View(orderDetailViewModel);

        }

        // GET: Admin/Orders/Create
        public ActionResult Create()
        {

            ViewBag.DiscountCodeId = new SelectList(_service._discountcode.GetAll(), "Id", "Code");


            ViewBag.PaymentGatewayId = new SelectList(_service._paymentGateway.GetAll(), "Id", "Title");


            ViewBag.ShipmentTypeId = new SelectList(_service._shipmenttype.GetAll(), "Id", "Title");


            ViewBag.UserId = new SelectList(_service._user.GetAll(), "Id", "PhoneNumber");

            return View();
        }

        // POST: Admin/Orders/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Order order)
        {
            if (ModelState.IsValid)
            {


                _service._order.Add(order);

                return RedirectToAction("Index");
            }


            ViewBag.DiscountCodeId = new SelectList(_service._discountcode.GetAll(), "Id", "Code");



            ViewBag.PaymentGatewayId = new SelectList(_service._paymentGateway.GetAll(), "Id", "Title");



            ViewBag.ShipmentTypeId = new SelectList(_service._shipmenttype.GetAll(), "Id", "Title");



            ViewBag.UserId = new SelectList(_service._user.GetAll(), "Id", "PhoneNumber");


            return View(order);
        }

        // GET: Admin/Orders/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Order order = _service._order.GetById(id.Value);
            if (order == null)
            {
                return HttpNotFound();
            }
            ViewBag.DiscountCodeId = new SelectList(_service._discountcode.GetAll(), "Id", "Code", order.DiscountCodeId);
            ViewBag.PaymentGatewayId = new SelectList(_service._paymentGateway.GetAll(), "Id", "Title", order.PaymentGatewayId);
            ViewBag.ShipmentTypeId = new SelectList(_service._shipmenttype.GetAll(), "Id", "Title", order.ShipmentTypeId);
            ViewBag.UserId = new SelectList(_service._user.GetAll(), "Id", "PhoneNumber", order.UserId);
            return View(order);
        }

        // POST: Admin/Orders/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,UserId,ReferenceId,Address,PostalCode,OrderStatus,PhoneNumber,PaymentGatewayId,IsPaid,DiscountCodeId,ShipmentTypeId,SentDate,SendRefrenceCode,CancelDate,SubAmount,ShipmentAmount,DiscountAmount,UsedWalletAmount,PaymentAmount,TotalAmount,UserWallet,IsActive,CreationDate,CreatorUserId,LastModifierUserId,LastModifiedDate,IsDeleted,DeletionDate,Description")] Order order)
        {
            if (ModelState.IsValid)
            {
                _service._order.Update(order);

                return RedirectToAction("Index");
            }
            ViewBag.DiscountCodeId = new SelectList(_service._discountcode.GetAll(), "Id", "Code", order.DiscountCodeId);
            ViewBag.PaymentGatewayId = new SelectList(_service._paymentGateway.GetAll(), "Id", "Title", order.PaymentGatewayId);
            ViewBag.ShipmentTypeId = new SelectList(_service._shipmenttype.GetAll(), "Id", "Title", order.ShipmentTypeId);
            ViewBag.UserId = new SelectList(_service._user.GetAll(), "Id", "PhoneNumber", order.UserId);
            return View(order);
        }

        // GET: Admin/Orders/Delete/5
        public ActionResult Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Order order = _service._order.GetById(id.Value);
            if (order == null)
            {
                return HttpNotFound();
            }
            return View(order);
        }

        // POST: Admin/Orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
            Order order = _service._order.GetById(id.Value);
            _service._order.Delete(order);
            if (order.IsPaid)
            {
                var orderDetails = _service._orderDetail.GetActiveEntites(od => od.OrderId == id).ToList();
                foreach (var detail in orderDetails)
                {
                    var product = _service._product.GetById(detail.ProductId);
                    if (product != null)
                    {
                        product.Quantity = product.Quantity + detail.Quantity;
                        if (product.Quantity > 0 && product.IsAvailable == false)
                            product.IsAvailable = true;
                        _service._product.Update(product);
                        if (product.ParentId != null)
                        {
                            var parent = _service._product.GetById((long)product.ParentId);
                            if (parent != null)
                            {
                                parent.Quantity = parent.Quantity + detail.Quantity;
                                if (parent.Quantity > 0 && parent.IsAvailable == false)
                                    parent.IsAvailable = true;
                                _service._product.Update(parent);
                            }
                        }
                    }
                }
            }

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _service._order.Dispose();
            }
            base.Dispose(disposing);
        }

        [AllowAnonymous]
        public ActionResult ChangeOrderPaymentStatus(string code, string statusId, string paymentDesc)
        {

            bool isPay = Convert.ToBoolean(statusId);
            int orderCode = Convert.ToInt32(code);
            Order order = _service._order.FirstOrDefault(c => c.Id == orderCode);

            if (order != null)
            {
                order.IsPaid = isPay;
                order.LastModifiedDate = DateTime.Now;
                _service._order.Update(order);

            }
            return Json("true", JsonRequestBehavior.AllowGet);
        }
        public ActionResult ChangeOrderStatus(string code, string statusId)
        {

            //Guid id = new Guid(statusId);
            int orderCode = Convert.ToInt32(code);
            Order order = _service._order.FirstOrDefault(c => c.Id == orderCode);

            if (order != null)
            {


                order.OrderStatus = (OrderStatus)Enum.Parse(typeof(OrderStatus), statusId);
                order.LastModifiedDate = DateTime.Now;

                _service._order.Update(order);

                if (order.OrderStatus == OrderStatus.Sent)
                {
                    var orderDetails = _service._orderDetail.GetAll(c => c.OrderId == order.Id).ToList();
                    foreach (var orderDetail in orderDetails)
                    {
                        UpdateInventory(orderDetail.ProductId,
                            orderDetail.Quantity,
                            order.Id,
                            order.User.FullName,
                            order.CreationDateStr);
                    }

                    if (order.PaymentGateway?.Summary == "digipay")
                    {
                        var digipayLog = _service._paymentDigipayLog.GetActiveEntites(o => o.Status == "SUCCESS" && o.OrderId == order.Id)
                            .OrderByDescending(o => o.CreationDate)
                    .FirstOrDefault();
                        if (digipayLog != null)
                        {
                            HttpClient client = new HttpClient();
                            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, $"https://api.mydigipay.com/digipay/api/purchases/deliver?type={digipayLog.Type}");
                            string token = GetDigiPayToken();
                            request.Headers.Add("Authorization", $"Bearer {token}");
                            var products = order.OrderDetails
    .Where(od => od.IsDeleted == false && od.IsActive)
    .Select(od => od.Product.Title)
    .ToList();
                            var requestBody = new
                            {
                                deliveryDate = new DateTimeOffset(DateTime.Now).ToUnixTimeMilliseconds(),
                                invoiceNumber = digipayLog.providerId,
                                trackingCode = digipayLog.trackingCode,
                                products = products
                            };
                            string json = JsonConvert.SerializeObject(requestBody);
                            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
                            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                            HttpResponseMessage response = client.SendAsync(request).Result;
                            response.EnsureSuccessStatusCode();
                            string responseBody = response.Content.ReadAsStringAsync().Result;
                        }
                    }
                }
                if (order.OrderStatus == OrderStatus.Canceled)
                {
                    if (order.PaymentGateway?.Summary == "snapp")
                    {
                        var paymentUniqeCode = _service._paymentUniqueCodes.GetAll().OrderByDescending(c => c.Id)
                            .FirstOrDefault(c => c.OrderId == order.Id);
                        PaymentSnappLog paymentSnappLog = new PaymentSnappLog();
                        if (paymentUniqeCode != null)
                        {
                            paymentSnappLog =
                                _service._paymentSnappLog.FirstOrDefault(c => c.UniqeOrderId == paymentUniqeCode.Id && c.Status == "settle");
                            if (paymentSnappLog != null)
                            {
                                //if (paymentSnappLog.Status == "settle")
                                //{
                                string cancelData = CancelSnappPay(paymentSnappLog.PaymentToken);
                                var cancelResult = JObject.Parse(cancelData);
                                if ((bool)cancelResult["successful"] == true)
                                {
                                    paymentSnappLog.Status = "cancel";
                                    var removedOrderDetails = _service._orderDetail.GetAll
                                        (c => c.OrderId == order.Id).ToList();
                                    foreach (var detail in removedOrderDetails)
                                    {
                                        var product = _service._product.FirstOrDefault(x => x.Id == detail.ProductId);
                                        product.Quantity += detail.Quantity;

                                        //detail.IsDeleted = true;
                                        //detail.DeletionDate = DateTime.Now;
                                        _service._product.Update(product);
                                        if (product.Parent != null)
                                        {
                                            product.Parent.Quantity += detail.Quantity;
                                            _service._product.Update(product.Parent);
                                        }
                                    }
                                    _service._paymentSnappLog.Update(paymentSnappLog);
                                }
                                else
                                {
                                    return Json($"{cancelResult["errorData"]}", JsonRequestBehavior.AllowGet);
                                }
                            }
                        }
                    }
                    else if (order.PaymentGateway?.Summary == "digipay")
                    {
                        var digipayLog = _service._paymentDigipayLog.GetActiveEntites(o => o.Status == "SUCCESS" && o.OrderId == order.Id).OrderByDescending(o => o.CreationDate)
                .FirstOrDefault();
                        if (digipayLog != null)
                        {
                            try
                            {

                                HttpClient client = new HttpClient();
                                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, $"https://api.mydigipay.com/digipay/api/refunds?type={digipayLog.Type}");
                                string token = GetDigiPayToken();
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
                                string responseBody = response.Content.ReadAsStringAsync().Result;
                                if (!response.IsSuccessStatusCode)
                                {
                                    // اینجا خطای دقیق DigiPay رو می‌بینی
                                    throw new Exception($"DigiPay Error: {response.StatusCode} - {responseBody}");
                                }
                                response.EnsureSuccessStatusCode();
                                string responseBody1 = response.Content.ReadAsStringAsync().Result;
                                order.CancelDate = DateTime.Now;
                                order.OrderStatus = OrderStatus.Canceled;
                                digipayLog.Status = "cancel";
                                digipayLog.LastModifiedDate = DateTime.Now;
                                _service._order.Update(order);

                                var orderDetails = order.OrderDetails.Where(od => od.IsDeleted == false).ToList();
                                foreach (var detail in orderDetails)
                                {
                                    var product = _service._product.FirstOrDefault(x => x.Id == detail.ProductId);
                                    product.Quantity += detail.Quantity;
                                    if (product.Parent != null)
                                    {
                                        product.Parent.Quantity += detail.Quantity;
                                        _service._product.Update(product.Parent);
                                    }
                                    _service._product.Update(product);
                                }

                                _service._paymentDigipayLog.Update(digipayLog);

                            }
                            catch (Exception e)
                            {

                                throw e;
                            }
                        }
                    }
                    else
                    {
                        var orderDetails = order.OrderDetails.Where(od => od.IsDeleted == false).ToList();
                        foreach (var detail in orderDetails)
                        {
                            var product = _service._product.FirstOrDefault(x => x.Id == detail.ProductId);
                            product.Quantity += detail.Quantity;
                            if (product.Parent != null)
                            {
                                product.Parent.Quantity += detail.Quantity;
                                _service._product.Update(product.Parent);
                            }
                            _service._product.Update(product);
                        }
                    }
                }

            }
            return Json("true", JsonRequestBehavior.AllowGet);
        }


        public ActionResult ManualOrder()
        {
            return View(GetManualOrderForm());
        }

        private ManualOrderViewModel GetManualOrderForm()
        {
            return new ManualOrderViewModel
            {
                OrderDateText = DateConvertor.ToPersianDate(DateTime.Today),
                PaymentGateways = new SelectList(_service._paymentGateway.GetAll()
                    .OrderBy(g => g.Order).ThenBy(g => g.Id), "Id", "Title"),
                OrderTypes = GetOrderTypes(),
                Products = new SelectList(_service._product.GetAll(p => p.ParentId != null)
                    .Select(p => new { p.Id, Title = p.Title + " " + (p.Color != null ? p.Color.Title : "بی‌رنگ") }), "Id", "Title"),
                Cities = new SelectList(_service._city.GetActiveEntites()
                    .Select(p => new { p.Id, Title = p.Title + "  استان:" + p.Province.Title }), "Id", "Title"),
                DiscountCodes = new SelectList(_service._discountcode.GetAll(), "Id", "Code")
            };
        }

        public HashSet<string> GetUsersCode()
        {
            var users = _service._user.GetAll().Select(c => c.Code);

            HashSet<string> result = new HashSet<string>();
            foreach (var user in users)
            {
                result.Add(user);
            }

            return result;
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ManualOrder(ManualOrderViewModel input)
        {
            var result = GetManualOrderForm();
            result.OrderDateText = input.OrderDateText;
            DateTime orderDate;
            try
            {
                var dateText = input.OrderDateText ?? "";
                for (int digit = 0; digit < 10; digit++)
                    dateText = dateText.Replace((char)('۰' + digit), (char)('0' + digit))
                        .Replace((char)('٠' + digit), (char)('0' + digit));
                orderDate = DateConvertor.ToGregorianDate(dateText.Trim()).Add(DateTime.Now.TimeOfDay);
                if (orderDate.Year < 1753) throw new ArgumentOutOfRangeException();
            }
            catch (ArgumentException)
            {
                ModelState.AddModelError("OrderDateText", "تاریخ سفارش را از تقویم انتخاب کنید.");
                return View(result);
            }

            var gateway = _service._paymentGateway.FirstOrDefault(g => g.Id == input.PaymentGatewayId);
            if (gateway == null)
            {
                ModelState.AddModelError("PaymentGatewayId", "درگاه پرداخت معتبر انتخاب کنید.");
                return View(result);
            }
            var isSnapp = gateway.Summary == "snapp";
            if (isSnapp && !_service._costType.Any(t => t.Id == 2))
            {
                ViewBag.SuccessSave = false;
                ViewBag.ErrorMessage = "نوع هزینهٔ کارمزد اسنپ با شناسهٔ ۲ تعریف نشده است.";
                return View(result);
            }

            if (input.IsTapsi == true)
            { 
                input.PhoneNumber = "09360998526";
                //input.FirstName = "تپسی";
                //input.LastName = "شاپ";
                //input.DiscountCodeId = 16;
                input.ShipmentAmount = 0;
                //input.OrderType = OrderType.TapsiShop;
                var city = _service._city.FirstOrDefault(c => c.IsActive && c.Title == "تهران");
                if (city != null)
                    input.CityId = city.Id;
            }
            input.PhoneNumber = input.PhoneNumber?.Trim();

            if (string.IsNullOrEmpty(input.PhoneNumber))
            {
                ViewBag.SuccessSave = false;
                ViewBag.ErrorMessage = "لطفا شماره موبایل مشتری را وارد کنید";
                return View(result);
            }

            if (input.SelectedProducts == null || input.SelectedProducts.Count == 0)
            {
                ViewBag.SuccessSave = false;
                ViewBag.ErrorMessage = "لطفا محصول یا محصولات مورد نظر خود را انتخاب کنید";
                return View(result);
            }

            User user = _service._user.FirstOrDefault(c =>
                c.IsDeleted == false && c.PhoneNumber == input.PhoneNumber && c.SecurityRole == SecurityRole.Customer);

            if (user == null)
            {
                user = new User()
                {
                    IsDeleted = false,
                    IsActive = true,
                    CreationDate = DateTime.Now,
                    PhoneNumber = input.PhoneNumber,
                    FirstName = input.FirstName,
                    LastName = input.LastName,
                    SecurityRole = SecurityRole.Customer,
                    Password = "123456",
                    Code = UserCodeGenerator.GenerateUniqueCode(GetUsersCode())
                };

                _service._user.Add(user);
            }
            else
            {
                if (user.IsActive == false)
                {
                    user.IsActive = true;
                    user.Description = "active user by manual order";

                    _service._user.Update(user);
                }
            }

            //ManualOrderReturn orders = CreateOrder(GetProductInBasket(input.SelectedProduct));
            ManualOrderReturn orders = CreateOrder(input.SelectedProducts, orderDate);
            try
            {
                orders.Order.Address = input.Address;
                if (input.CityId != null)
                {
                    if (input.Address != null)
                        orders.Order.UserAddressId = CreateNewAddress(input, user.Id);
                    else
                    {
                        ViewBag.SuccessSave = false;
                        ViewBag.ErrorMessage = "لطفا در صورت وارد کردن شهر ، آدرس خود را هم وارد کنید";

                        return View(result);
                    }

                }
                orders.Order.PostalCode = input.PostalCode;

                orders.Order.FirstName = input.FirstName;
                orders.Order.LastName = input.LastName;
                //orders.Order.IsPaid = true;
                if (input.OrderType == OrderType.TapsiShop || input.OrderType == OrderType.SnapShop)
                {
                    orders.Order.OrderStatus = OrderStatus.Sent;
                }
                else
                {
                    orders.Order.OrderStatus = OrderStatus.InProgress;
                }
                orders.Order.SaleReferenceId = "manual";
                orders.Order.UserId = user.Id;
                orders.Order.DiscountAmount = 0;
                if (input.DiscountCodeId != null)
                {
                    orders.Order.DiscountCodeId = input.DiscountCodeId;
                    decimal discountAmount = SetManualOrderDiscount(input.DiscountCodeId, orders.Order.SubAmount);
                    orders.Order.DiscountAmount = discountAmount;
                }
                orders.Order.ShipmentAmount = input.ShipmentAmount;
                decimal totalAmount = (decimal)((orders.Order.SubAmount + orders.Order.ShipmentAmount) - orders.Order.DiscountAmount);
                orders.Order.TotalAmount = totalAmount;
                orders.Order.PaymentAmount = totalAmount;

                orders.Order.OrderType = input.OrderType;

                orders.Order.PaymentGatewayId = gateway.Id;
                orders.Order.PaymentDate = orderDate;
                if (isSnapp)
                    orders.Order.Costs.Add(Cost.CreateSnappCommission(totalAmount, orderDate));

                orders.Order.OrderDetails = orders.OrderDetails;
                if (!_service._order.Add(orders.Order, orderDate).Success)
                {
                    // قبل از کم کردن موجودی و ثبت هزینه متوقف می‌شویم
                    ViewBag.SuccessSave = false;
                    ViewBag.ErrorMessage = "ثبت سفارش در دیتابیس ناموفق بود";
                    return View(result);
                }

                if (input.OrderType == OrderType.TapsiShop || input.OrderType == OrderType.SnapShop)
                {
                    string costTitle = "کارمزد تپسی شاپ";
                    if (input.OrderType == OrderType.SnapShop)
                        costTitle = "کارمزد اسنپ شاپ";


                    Cost cost = new Cost()
                    {
                        Amount = (decimal)orders.Order.TotalAmount * (decimal)0.12,
                        CreationDate = DateTime.Now,
                        CostDate = DateTime.Now,
                        CostTypeId = 2,
                        IsActive = true,
                        IsDeleted = false,
                        Title = costTitle,
                        OrderId = orders.Order.Id
                    };

                    _service._cost.Add(cost);

                    cost = new Cost()
                    {
                        Amount = 70000,
                        CreationDate = DateTime.Now,
                        CostDate = DateTime.Now,
                        CostTypeId = 1,
                        IsActive = true,
                        IsDeleted = false,
                        Title = "هزینه ارسال سفارش " + orders.Order.Id,
                        OrderId = orders.Order.Id
                    };

                    _service._cost.Add(cost);
                }

                var orderUser = _service._user.GetById(orders.Order.UserId);
                foreach (var orderDetail in orders.OrderDetails)
                {
                    if (input.IsTapsi == true)
                    {
                        UpdateInventory(orderDetail.ProductId,
                            orderDetail.Quantity,
                    orders.Order.Id,
                    orderUser.FullName,
                            orders.Order.CreationDateStr);
                    }

                    var product = _service._product.GetById(orderDetail.ProductId);
                    if (product != null)
                    {
                        product.Quantity = product.Quantity - orderDetail.Quantity;
                        if (product.Quantity <= 0)
                            product.IsAvailable = false;
                        _service._product.Update(product);

                        if (product.ParentId != null)
                        {
                            product.Parent.Quantity = product.Parent.Quantity - orderDetail.Quantity;
                            if (product.Parent.Quantity <= 0)
                                product.Parent.IsAvailable = false;

                            _service._product.Update(product.Parent);
                        }
                    }
                }

            }
            catch (DbEntityValidationException ex)
            {
                string errorMessage = "";
                // Loop through the validation errors
                foreach (var validationErrors in ex.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        // Log or handle the validation error details here
                        Debug.WriteLine($"Property: {validationError.PropertyName} Error: {validationError.ErrorMessage}");
                        errorMessage += validationError.ErrorMessage;
                    }
                }

                //// Optionally, you can re-throw the exception if you want the application to handle it further up
                //throw;
                ViewBag.SuccessSave = false;
                ViewBag.ErrorMessage = errorMessage;

                return View(result);
            }

            ModelState.Clear();
            result.OrderDateText = DateConvertor.ToPersianDate(DateTime.Today);
            ViewBag.SuccessSave = true;
            return View(result);
        }


        private ManualOrderReturn CreateOrder(List<ManualOrderProduct> productsInCart, DateTime orderDate)
        {
            ManualOrderReturn manualOrderReturn = new ManualOrderReturn();
            Order order = new Order();
            order.IsDeleted = false;
            order.IsActive = true;
            order.IsDeleted = false;
            order.IsPaid = true;
            order.CreationDate = orderDate;
            order.OrderStatus = OrderStatus.InProgress;
            order.IsManual = true;
            order.SubAmount = GetManualOrderAmount(productsInCart);

            List<OrderDetail> orderDetails = new List<OrderDetail>();
            foreach (var product in productsInCart)
            {
                OrderDetail orderDetail = new OrderDetail();
                orderDetail.ProductId = product.ProductId;
                orderDetail.IsActive = true;
                orderDetail.IsDeleted = false;
                orderDetail.CreationDate = orderDate;
                orderDetail.Quantity = product.Quantity;
                orderDetail.Amount = product.Price;
                orderDetail.RowAmount = orderDetail.Amount * orderDetail.Quantity;

                orderDetails.Add(orderDetail);
            }
            manualOrderReturn.Order = order;
            manualOrderReturn.OrderDetails = orderDetails;
            return manualOrderReturn;
        }

        public decimal GetManualOrderAmount(List<ManualOrderProduct> productsInCart)
        {
            decimal amount = 0;
            foreach (var product in productsInCart)
            {
                amount += product.Price * product.Quantity;

            }
            return amount;
        }


        public List<ProductInCart> GetProductInBasket(string inputProducts)
        {
            List<ProductInCart> productInCarts = new List<ProductInCart>();

            string[] basketItems = inputProducts.Split('-');


            for (int i = 0; i < basketItems.Length; i++)
            {
                if (!string.IsNullOrEmpty(basketItems[i]))
                {
                    if (basketItems[i] != "0")
                    {
                        int productCode = Convert.ToInt32(basketItems[i]);

                        Product product =
                            _service._product.FirstOrDefault(current => current.Id == productCode);
                        if (product != null)
                        {
                            var currentProduct = productInCarts.FirstOrDefault(c => c.Product.Id == product.Id);

                            if (currentProduct != null)
                            {
                                currentProduct.Quantity = currentProduct.Quantity + 1;
                            }
                            else
                            {
                                productInCarts.Add(new ProductInCart()
                                {
                                    Product = product,
                                    Quantity = 1,

                                });
                            }

                        }
                    }

                }

            }


            return productInCarts;
        }
        public decimal SetManualOrderDiscount(long? discountCodeId, decimal? subTotal)
        {
            decimal discountAmount = 0;
            var discount = _service._discountcode.GetById((long)discountCodeId);
            if (discount == null)
                return discountAmount;
            if (discount.MaxAmount > subTotal)
                discountAmount = (decimal)(subTotal * discount.Amount / 100);
            else
                discountAmount = discount.MaxAmount * discount.Amount / 100;

            if (discountAmount % 1000 != 0)
            {
                discountAmount = Math.Ceiling(discountAmount / 1000) * 1000;
            }
            return discountAmount;
        }
        public void UpdateInventory(long productId, int orderDetailQty, long orderId, string orderFullName, string orderDate)
        {
            var inventory = _service._inventory.FirstOrDefault(c => c.ProductId == productId);
            if (inventory != null)
            {
                inventory.Stock -= orderDetailQty;
                _service._inventory.Update(inventory);
                InventoryDetail inventoryDetail = new InventoryDetail()
                {
                    InventoryId = inventory.Id,
                    InventoryDetailType = InventoryDetailType.Sale,
                    IsActive = true,
                    RefrenceId = orderId,
                    Stock = -orderDetailQty,
                    TransactionDate = DateTime.Now,
                    Description = "سفارش " + orderFullName + " در تاریخ: " +
                                  orderDate + " با شماره: " + orderId
                };
                _service._inventoryDetail.Add(inventoryDetail);

            }
        }

        public ActionResult EditOrderAmount(long orderId)
        {
            var order = _service._order.GetById(orderId);
            EditOrderAmountViewModel result = new EditOrderAmountViewModel()
            {
                ShipmentAmount = order.ShipmentAmount,
                TotalAmount = order.TotalAmount,
                SubAmount = order.SubAmount,
                PaymentAmount = order.PaymentAmount,
                DiscountAmount = order.DiscountAmount,
                Description = order.Description,
                OrderId = order.Id,
                PaymentDate = order.PaymentDate,
                IsPaid = order.IsPaid
            };
            if (order.PaymentDate != null)
                ViewBag.paymentDate = DateConvertor.ToPersianDate(order.PaymentDate.Value);
            return View(result);
        }
        [HttpPost]
        public ActionResult EditOrderAmount(EditOrderAmountViewModel input, string PaymentDateText)
        {

            try
            {
                Order order = _service._order.GetById(input.OrderId);

                if (order != null)
                {
                    order.DiscountAmount = input.DiscountAmount;
                    order.PaymentAmount = input.PaymentAmount;
                    order.PaymentDate = input.PaymentDate;
                    order.ShipmentAmount = input.ShipmentAmount;
                    order.Description = input.Description;
                    order.IsPaid = input.IsPaid;
                    order.TotalAmount = input.SubAmount.Value + input.ShipmentAmount.Value - input.DiscountAmount.Value;

                    if (!string.IsNullOrEmpty(PaymentDateText))
                        order.PaymentDate = DateConvertor.ToGregorianDate(PaymentDateText);
                    else
                        order.PaymentDate = null;

                    _service._order.Update(order);
                }
            }
            catch (DbEntityValidationException ex)
            {

            }

            ViewBag.SuccessSave = true;
            return View(input);
        }

        public List<OrderType> GetOrderTypes()
        {
            return Enum.GetValues(typeof(OrderType))
                       .Cast<OrderType>()
                       .ToList();
        }

        public decimal GetProductPrice(long productId)
        {
            var product = _service._product.GetById(productId);
            if (product != null)
            {
                if (product.IsInPromotion == true)
                    return (decimal)product.DiscountAmount;
                else
                    return (decimal)product.Amount;
            }
            else
            {
                return 0;
            }
        }








        public ActionResult SubmitOrderDesc(string code, string desc)
        {
            int orderCode = Convert.ToInt32(code);
            Order order = _service._order.FirstOrDefault(c => c.Id == orderCode);

            if (order != null)
            {
                order.Description = desc;
                _service._order.Update(order);
            }
            return Json("true", JsonRequestBehavior.AllowGet);
        }
        public ActionResult SubmitOrderShipmentType(long orderId, long shipmentTypeId, string reference, long? packId)
        {
            Pack pack = null;
            if (packId != null)
                pack = _service._pack.GetById(packId.Value);
            Order order = _service._order.GetById(orderId);
            if (order != null)
            {
                order.ShipmentTypeId = shipmentTypeId;
                order.ReferenceId = reference;
                order.PackId = packId;
                OperationResponse response = _service._order.Update(order);
                if (_service._costType.Any(ct => ct.Title.Contains("بسته بندی")) && pack != null)
                {
                    var existCost = _service._cost.FirstOrDefault(c => c.CostType != null && c.CostType.Title.Contains("بسته بندی") && c.OrderId == orderId);
                    if (existCost != null)
                    {
                        existCost.Amount = pack.Amount;
                        _service._cost.Update(existCost);
                    }
                    else
                    {
                        Cost newCost = new Cost();
                        newCost.Amount = pack.Amount;
                        newCost.CostTypeId = _service._costType.FirstOrDefault(ct => ct.Title.Contains("بسته بندی")).Id;
                        newCost.CostDate = DateTime.Now;
                        newCost.OrderId = orderId;
                        newCost.IsActive = true;
                        newCost.Title = $"هزینه بسته بندی سفارش {orderId}";
                        _service._cost.Add(newCost);
                    }
                }
                if (response.Success == true)
                    return Json("true", JsonRequestBehavior.AllowGet);
                else
                    return Json("false", JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult SendCustomerSms(long orderId)
        {
            Order order = _service._order.GetById(orderId);
            if (order != null)
            {
                if (order.ShipmentType != null)
                {
                    _service._smslog.Add(SendSms.SendOrderSms(order));
                    order.IsSmsSent = true;
                    order.OrderSmsDate = DateTime.Now;
                    _service._order.Update(order);
                }
            }
            return RedirectToAction("details", new { id = orderId });
        }

        public long CreateNewAddress(ManualOrderViewModel input, long userId)
        {
            UserAddress userAddress = new UserAddress();
            userAddress.Address = input.Address;
            userAddress.UserId = userId;
            userAddress.CityId = (long)input.CityId;
            userAddress.PostalCode = input.PostalCode;
            userAddress.PhoneNumber = input.PhoneNumber;
            userAddress.IsActive = true;
            _service._userAddress.Add(userAddress);
            return userAddress.Id;
        }

        public string CancelSnappPay(string paymentToken)
        {
            string result = "";
            var client = new RestClient($"{snappBaseUrl}/api/online/payment/v1/cancel");
            client.Timeout = -1;
            var token = "Bearer " + GetToken();
            var request = new RestRequest(Method.POST);
            request.AddHeader("venture", "pod-kala");
            request.AddHeader("Authorization", token);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Cookie", "77371c91c7d0d296fbc24713530abdd5=c1f07daf998c1d2256a24e529823a476; 77371c91c7d0d296fbc24713530abdd5=68c40e1038b2fb4131984c4b3e56fc91; 782cc0df5bbe0cb9f23ffc58d5fc0f4a=13434e10170453f69735f796e6eed22d");
            var body = @"{" + "\n" +
                       @"  ""paymentToken"": " + '"' + paymentToken + '"' + "\n" +
                       @"}";
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            result = response.Content;
            return result;
        }

        public string GetToken()
        {
            var client_id = "pod-kala";
            //var client_secret = "889v55wGCP5Uh83V";
            var client_secret = "FcQn3JQPSZx2v1lr";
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
            request.AddParameter("username", "pod-kala-purchase");
            //request.AddParameter("password", "IjXhsRd4sVV0w9NH");
            request.AddParameter("password", "MyAMrlK38nH6z7Lu");
            IRestResponse response = client.Execute(request);
            SnappAuthenticateViewModel snappPayViewModel = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<SnappAuthenticateViewModel>(response.Content);
            return snappPayViewModel.access_token;
        }

        public ActionResult OrdersByProduct(long productId)
        {
            if (HttpContext.User.Identity.IsAuthenticated)
            {
                var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                //if (identity.Name == "5")
                //{
                //    return Redirect("/accounts/LogOff");
                //}
            }
            var childProductIds = _service._product
                .GetAll(p => p.ParentId == productId)
                .Select(p => p.Id)
                .ToList();

            var orders = _service._order
                .GetAll(o => o.IsPaid && o.OrderDetails.Any(od => childProductIds.Contains(od.ProductId)))
                .ToList();
            var result = orders
                .SelectMany(o => o.OrderDetails
                    .Where(od => childProductIds.Contains(od.ProductId))
                    .Select(od => new OrderByProductViewModel
                    {
                        ProductTitle = od.Product.Title,
                        ProductColor = od.Product.Color?.Title,
                        Quantity = od.Quantity,
                        OrderNumber = o.Id,
                        OrderDate = o.CreationDate,
                        CustomerName = o.User.FullName,
                        CustomerPhone = o.User.PhoneNumber,
                        OrderType = o.OrderType
                    }))
                .OrderByDescending(x => x.OrderDate)
                .ToList();

            return View(result);
        }

        // فهرست سبدهای خرید فعلی (آینه‌ی کوکی basket-podkala که در OrdersController سمت سایت
        // سینک می‌شه) — تا قبل از رفتن کاربر به درگاه پرداخت هم بشه دید چه محصولی توسط چه
        // کاربری به سبد اضافه شده. سبدهای بدون آیتم (خالی‌شده) نمایش داده نمی‌شن.
        public ActionResult Carts(long? id)
        {
            if (HttpContext.User.Identity.IsAuthenticated)
            {
                var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                //if (identity.Name == "5")
                //{
                //    return Redirect("/accounts/LogOff");
                //}
            }

            ViewBag.CurrentStatusId = id;

            MarkStaleActiveCartsAsAbandoned();

            var carts = _service._cart.GetAll().ToList();
            if (id != null)
                carts = carts.Where(c => c.Status == (CartStatus)id).ToList();

            var result = new List<CartListItemViewModel>();
            foreach (var cart in carts)
            {
                var items = _service._cartItem.GetAll(ci => ci.CartId == cart.Id).ToList();
                if (items.Count == 0)
                    continue;

                User user = cart.UserId != null ? _service._user.GetById(cart.UserId.Value) : null;
                DateTime lastActivity = cart.LastModifiedDate ?? cart.CreationDate;

                var cartViewModel = new CartListItemViewModel
                {
                    CartId = cart.Id,
                    Status = cart.Status,
                    IsGuest = cart.UserId == null,
                    UserId = cart.UserId,
                    ConvertedOrderId = cart.ConvertedOrderId,
                    CustomerName = user?.FullName,
                    CustomerPhone = user?.PhoneNumber,
                    Referrer = cart.Referrer,
                    CreationDate = cart.CreationDate,
                    LastModifiedDate = lastActivity
                };

                foreach (var item in items)
                {
                    var product = _service._product.GetById(item.ProductId);
                    cartViewModel.Items.Add(new CartItemLineViewModel
                    {
                        ProductTitle = product?.Title ?? "(محصول حذف شده)",
                        ProductColor = product?.Color?.Title,
                        Quantity = item.Quantity,
                        Source = item.Source
                    });
                }

                result.Add(cartViewModel);
            }

            result = result.OrderByDescending(r => r.LastModifiedDate).ToList();

            return View(result);
        }

        // سبدهایی که وضعیتشون فعاله ولی بیش از ۲ ساعت از آخرین فعالیتشون گذشته رو واقعاً
        // توی دیتابیس به «رهاشده» تغییر می‌ده (نه فقط نمایشی). سبدهای Converted دست نمی‌خورن.
        // اگه کاربر بعداً برگرده و همین سبد رو تغییر بده یا نهایی کنه، چون این متدها
        // (SyncCartToDb/MarkCartConverted سمت سایت) سبد رو با UserId/GuestToken پیدا می‌کنن
        // نه با Status==Active، دوباره همین ردیف استفاده می‌شه، نه یه ردیف جدید.
        private void MarkStaleActiveCartsAsAbandoned()
        {
            var staleCutoff = DateTime.Now.AddHours(-2);
            var staleCarts = _service._cart
                .GetAll(c => c.Status == CartStatus.Active)
                .Where(c => (c.LastModifiedDate ?? c.CreationDate) < staleCutoff)
                .ToList();

            foreach (var cart in staleCarts)
            {
                cart.Status = CartStatus.Abandoned;
                _service._cart.Update(cart);
            }
        }

        public ActionResult ChangeAddress(long id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Order order = _service._order.GetById(id);
            if (order == null)
            {
                return HttpNotFound();
            }
            ViewBag.Title = "تغییر آدرس سفارش کد " + order.Id;
            ChangeAddressViewModel orderAddress = new ChangeAddressViewModel()
            {
                Id = order.Id,
                Address = order.Address,
                PostalCode = order.UserAddress?.PostalCode,

            };
            ViewBag.CityId = new SelectList(_service._city.GetAll(c => c.ProvinceId == order.UserAddress.City.ProvinceId).OrderBy(c => c.Title), "Id", "Title", order.UserAddress?.CityId);
            ViewBag.ProvinceId = new SelectList(_service._province.GetAll().OrderBy(c => c.Title), "Id", "Title", order.UserAddress?.City?.ProvinceId);
            return View(orderAddress);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult ChangeAddress(ChangeAddressViewModel orderAddress)
        {
            if (ModelState.IsValid)
            {
                Order order = _service._order.GetById(orderAddress.Id);

                order.Address = orderAddress.Address;
                order.LastModifiedDate = DateTime.Now;

                order.Description = "تغییر آدرس توسط ادمین";

                User user = _service._user.GetById(order.UserId);
                order.UserAddress.CityId = orderAddress.CityId;
                order.UserAddress.PostalCode = orderAddress.PostalCode;

                _service._order.Update(order);
                _service._user.Update(user);
                return RedirectToAction("Details", new { id = orderAddress.Id });
            }
            ViewBag.CityId = new SelectList(_service._city.GetAll(c => c.ProvinceId == orderAddress.ProvinceId).OrderBy(c => c.Title), "Id", "Title", orderAddress?.CityId);
            ViewBag.ProvinceId = new SelectList(_service._province.GetAll().OrderBy(c => c.Title), "Id", "Title", orderAddress?.ProvinceId);

            return View(orderAddress);
        }


        [HttpPost]
        public JsonResult SubmitOrderShipmentCost(long orderId, decimal shipmentCost)
        {
            Cost cost = new Cost();
            var shipmentCostType = _service._costType.FirstOrDefault(sct => sct.Title == "هزینه ارسال");
            if (shipmentCostType != null)
            {
                var oldCost = _service._cost.FirstOrDefault(c => c.CostTypeId == shipmentCostType.Id &&
                c.OrderId == orderId);
                if (oldCost == null)
                {
                    cost.OrderId = orderId;
                    cost.CostTypeId = shipmentCostType.Id;
                    cost.Amount = shipmentCost;
                    cost.IsActive = true;
                    cost.CostDate = DateTime.Now;
                    cost.Title = $"هزینه ارسال سفارش کد {orderId}";
                    _service._cost.Add(cost);
                }
                else
                {
                    oldCost.Amount = shipmentCost;
                    _service._cost.Update(oldCost);
                }
                return Json("true");
            }
            else
                return Json("false");
        }

        public string GetDigiPayToken()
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
