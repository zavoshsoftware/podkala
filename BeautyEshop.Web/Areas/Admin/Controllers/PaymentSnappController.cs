using BeautyEshop.Models.Entities.Order;
using BeautyEshop.Models.Entities.Product;
using BeautyEshop.Models.Entities.Snapp;
using BeautyEshop.Web.ViewModels.Order;
using BeautyEshop.Web.ViewModels.Snapp;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class PaymentSnappController : BaseAdminController
    {
        public PaymentSnappController(ServiceCollections service) : base(service)
        {
        }
        private readonly string snappBaseUrl = WebConfigurationManager.AppSettings["snappBaseUrl"];
        // GET: Admin/PaymentSnapp
        public ActionResult Update(int code, string status)
        {
            if (status == "delete")
            {
                List<ProductInCart> productInCarts = GetProductInBasketByCoockie();
                Order order = _service._order.FirstOrDefault(o => o.Id == code);
                DateTime orderDate = order.CreationDate;
                var ids = new List<long>();
                foreach (var product in productInCarts)
                {
                    ids.Add(product.Product.Id);
                }
                var orderDetails = _service._orderDetail.GetActiveEntites(c => c.OrderId == order.Id && ids.Contains(c.ProductId)).ToList();
                decimal price = 0;
                foreach (var item in orderDetails)
                {
                    price = price + item.Amount;
                }
                string subTotal = "";
                if (price != 0)
                {
                    subTotal = price.ToString("n0");
                }
                var totalAmount = 0;
                if (price - order.DiscountAmount + order.ShipmentAmount > 0)
                    totalAmount = ((int)(price - order.DiscountAmount + order.ShipmentAmount));
                else
                    totalAmount = 0;
                OrderDetailEditViewModel result = new OrderDetailEditViewModel()
                {
                    OrderDate = orderDate,
                    Address = order.Address,
                    CellNumber = order.User.PhoneNumber,
                    FullName = order.User.FirstName + " " + order.User.LastName,
                    OrderDetails = orderDetails,
                    SubTotal = price.ToString("n0"),
                    PaymentAmount = order.PaymentAmount.Value.ToString("n0"),
                    DetailDescription = order.Description,
                    DiscountAmountStr = order.DiscountAmount.Value.ToString("n0"),
                    ShippmentAmountStr = order.ShipmentAmount.Value.ToString("n0"),
                    ShippmentAmount = order.ShipmentAmount,
                    DiscountAmount = order.DiscountAmount,
                    TotalAmount = totalAmount.ToString("n0"),
                    PostalCode = order.PostalCode,
                    Code = (int)order.Id
                };
                result.SubTotal = subTotal;
                foreach (var item in orderDetails)
                {
                    result.OrderDetailViewModelList.Add(new OrderDetailUpdateViewModel()
                    {
                        Id = item.Id,
                        ProductTitle = item.Product.Title,
                        Price = item.Amount,
                        Amount = item.RowAmount,
                        Qty = item.Quantity,
                        AmountStr = item.RowAmount.ToString("n0"),
                        PriceStr = item.Amount.ToString("n0")
                    });
                }
                int i = 0;
                List<string> basket = new List<string>();
                foreach (var orderDetail in _service._orderDetail.GetActiveEntites(c => c.OrderId == order.Id && ids.Contains(c.ProductId)).ToList())
                {

                    string cookieItem = orderDetail.ProductId + "^" + orderDetail.Quantity + "^" +
                                        orderDetail.Amount;

                    basket.Add(cookieItem);
                    i++;
                }
                SetCookie(basket.ToArray());
                return View(result);
            }
            else
            {
                Order order = _service._order.FirstOrDefault(o => o.Id == code);
                DateTime orderDate = order.CreationDate;
                OrderDetailEditViewModel result = new OrderDetailEditViewModel()
                {
                    OrderDate = orderDate,
                    Address = order.Address,
                    CellNumber = order.User.PhoneNumber,
                    FullName = order.User.FirstName + " " + order.User.LastName,
                    OrderDetails = _service._orderDetail.GetActiveEntites(c => c.OrderId == order.Id).ToList(),
                    SubTotal = order.SubAmount.Value.ToString("n0"),
                    PaymentAmount = order.PaymentAmount.Value.ToString("n0"),
                    DetailDescription = order.Description,
                    DiscountAmount = order.DiscountAmount,
                    ShippmentAmount = order.ShipmentAmount,
                    TotalAmount = order.TotalAmount.ToString("n0"),
                    PostalCode = order.PostalCode,
                    Code = (int)order.Id
                };
                foreach (var item in result.OrderDetails)
                {
                    result.OrderDetailViewModelList.Add(new OrderDetailUpdateViewModel()
                    {
                        Id = item.Id,
                        ProductTitle = item.Product.Title,
                        Price = item.Amount,
                        Amount = item.RowAmount,
                        Qty = item.Quantity,
                        AmountStr = item.RowAmount.ToString("n0"),
                        PriceStr = item.Amount.ToString("n0")
                    });
                }
                int i = 0;
                List<string> basket = new List<string>();
                foreach (var orderDetail in _service._orderDetail.GetActiveEntites(c => c.OrderId == order.Id).ToList())
                {

                    string cookieItem = orderDetail.ProductId + "^" + orderDetail.Quantity + "^" +
                                        orderDetail.Amount;

                    basket.Add(cookieItem);
                    i++;
                }
                SetCookie(basket.ToArray());
                return View(result);
            }

        }
        public void SetCookie(string[] basket)
        {
            string cookievalue = null;

            Deletecookie();

            foreach (string s in basket)
            {
                if (!string.IsNullOrEmpty(s))
                    cookievalue = cookievalue + s + "/";
            }

            HttpContext.Response.Cookies.Set(new System.Web.HttpCookie("basket")
            {
                Name = "basket",
                Value = cookievalue,
                Expires = DateTime.Now.AddDays(1)
            });
        }
        public void Deletecookie()
        {
            System.Web.HttpCookie currentUserCookie = Request.Cookies["basket"];
            Response.Cookies.Remove("basket");
            if (currentUserCookie != null)
            {
                currentUserCookie.Expires = DateTime.Now.AddDays(-10);
                currentUserCookie.Value = null;
                Response.SetCookie(currentUserCookie);
            }
        }
        public List<ProductInCart> GetProductInBasketByCoockie()
        {
            List<ProductInCart> productInCarts = new List<ProductInCart>();

            string[] basketItems = GetCookie();
            basketItems = basketItems.Where(current => current != "").ToArray();
            if (basketItems != null)
            {
                for (int i = 0; i < basketItems.Length; i++)
                {
                    if (basketItems[i] != "0000")
                    {
                        string[] productItem = basketItems[i].Split('^');
                        var id = long.Parse(productItem[0]);
                        var code = _service._product.FirstOrDefault(p => p.Id == id).Id;
                        Product product =
                            _service._product.FirstOrDefault(current => current.IsActive && current.Id == code);

                        if (productItem[1] != "undefined" && productItem[1] != "0")
                        {
                            int qty = Convert.ToInt32(productItem[1]);

                            if (qty > 0 && product != null)
                            {
                                productInCarts.Add(new ProductInCart()
                                {
                                    Product = product,
                                    Quantity = qty,

                                });
                            }
                        }
                    }
                }
            }

            return productInCarts;
        }

        public string[] GetCookie()
        {
            if (Request.Cookies["basket"] != null)
            {
                string cookievalue = Request.Cookies["basket"].Value;

                string[] basketItems = cookievalue.Split('/');

                return basketItems;
            }

            return null;
        }

        public JsonResult ChangeQuantityOfProductsFromBasket(long id, int quantity)
        {
            var orderDetail = _service._orderDetail.FirstOrDefault(p => p.Id == id);
            if (orderDetail == null)
            {
                return Json(new { success = false, message = "Product not found" }, JsonRequestBehavior.AllowGet);
            }

            var productId = orderDetail.ProductId;
            var order = _service._order.FirstOrDefault(o => o.Id == orderDetail.OrderId);
            var code = order.Id;

            decimal pricePerUnit = orderDetail.Amount;
            decimal newAmount = pricePerUnit * quantity;

            string[] coockieItems = GetCookie();
            coockieItems = coockieItems.Where(current => current != "").ToArray();
            for (int j = 0; j < coockieItems.Length - 1; j++)
            {
                if (coockieItems[j] == "0000" || coockieItems[j] == "")
                {
                    string removeArray = "0000";
                    coockieItems = coockieItems.Where(current => current != removeArray && current != "").ToArray();
                }
            }
            string oldArray = "";
            string changeArray = productId.ToString() + "^" + quantity + "^" + newAmount.ToString();

            for (int i = 0; i < coockieItems.Length; i++)
            {
                string[] coockieItem = coockieItems[i].Split('^');
                if (coockieItem[0] == productId.ToString())
                {
                    oldArray = coockieItems[i];
                    coockieItems = coockieItems.Where(current => current != oldArray).ToArray();
                    break;
                }
            }

            var list = coockieItems.ToList();
            list.Add(changeArray);
            coockieItems = list.ToArray();

            string cookievalue = string.Join("/", coockieItems);
            HttpContext.Response.Cookies.Set(new System.Web.HttpCookie("basket")
            {
                Name = "basket",
                Value = cookievalue,
                Expires = DateTime.Now.AddDays(1)
            });
            decimal subTotal = coockieItems.Sum(item =>
            {
                var parts = item.Split('^');
                if (parts.Length == 3 && decimal.TryParse(parts[2], out decimal itemAmount))
                {
                    return itemAmount;
                }
                return 0;
            });

            decimal totalAmount = (decimal)(subTotal - order.DiscountAmount + order.ShipmentAmount);
            if (totalAmount <= 0)
                totalAmount = 0;

            return Json(new
            {
                success = true,
                newAmount = newAmount.ToString("n0"),
                subTotal = subTotal.ToString("n0"),
                totalAmount = totalAmount.ToString("n0")
            }, JsonRequestBehavior.AllowGet);
        }


        [Route("PaymentSnapp/remove/{code}")]
        public ActionResult RemoveFromBasket(string code, string orderCode)
        {
            string[] coockieItems = GetCookie();


            for (int i = 0; i < coockieItems.Length - 1; i++)
            {
                string[] coockieItem = coockieItems[i].Split('^');
                var integerCode = Convert.ToInt64(code);
                var id = _service._product.FirstOrDefault(x => x.Id == integerCode).Id;


                for (int j = 0; j < coockieItems.Length - 1; j++)
                {
                    if (coockieItems[j] == "0000")
                    {
                        string removeArray = "0000";
                        coockieItems = coockieItems.Where(current => current != removeArray).ToArray();
                        //break;
                    }
                }

                if (coockieItem[0] == id.ToString())
                {
                    string removeArray = coockieItem[0] + "^" + coockieItem[1] + "^" + coockieItem[2];
                    coockieItems = coockieItems.Where(current => current != removeArray).ToArray();
                    break;
                }

            }

            string cookievalue = null;
            for (int i = 0; i < coockieItems.Length - 1; i++)
            {
                cookievalue = cookievalue + coockieItems[i] + "/";
            }

            HttpContext.Response.Cookies.Set(new System.Web.HttpCookie("basket")
            {
                Name = "basket",
                Value = cookievalue,
                Expires = DateTime.Now.AddDays(1)
            });
            return RedirectToAction("update", "Paymentsnapp", new { code = orderCode, status = "delete", area = "Admin" });

        }

        public ActionResult UpdateSnapp(string discountAmount, string subtotalAmount, string totalAmount, int code)
        {
            List<ProductInCart> productInCarts = GetProductInBasketByCoockie();
            Order order = _service._order.FirstOrDefault(o => o.Id == code);
            List<UpdateSnapp> updateSnapps = new List<UpdateSnapp>();
            var ids = new List<long>();
            foreach (var product in productInCarts)
            {
                ids.Add(product.Product.Id);
            }
            var removedOrderDetails = _service._orderDetail.GetActiveEntites(c => c.OrderId == order.Id && !ids.Contains(c.ProductId)).ToList();
            foreach (var detail in removedOrderDetails)
            {
                var product = _service._product.FirstOrDefault(x => x.Id == detail.ProductId);
                product.Quantity += detail.Quantity;
                product.Parent.Quantity += detail.Quantity;
                detail.IsDeleted = true;
                detail.DeletionDate = DateTime.Now;
                updateSnapps.Add(new UpdateSnapp
                {
                    OrderDetailId = detail.Id,
                    OldQty = detail.Quantity,
                    NewQty = 0,
                    CreationDate = DateTime.Now,
                    IsDeleted = false,
                    IsActive = true,
                });
            }
            var orderDetails = _service._orderDetail.GetActiveEntites(c => c.OrderId == order.Id && ids.Contains(c.ProductId)).ToList();
            decimal newSubAmount = 0;
            int oldQuantity = 0;
            foreach (var detail in orderDetails)
            {

                oldQuantity = detail.Quantity;

                var newDetail = productInCarts.FirstOrDefault(pc => pc.Product.Id == detail.ProductId);
                detail.Quantity = newDetail.Quantity;
                var newAmount = newDetail.Product.IsInPromotion == true ? newDetail.Product.DiscountAmount : newDetail.Product.Amount;
                detail.RowAmount = (decimal)(newAmount * newDetail.Quantity);
                detail.LastModifiedDate = DateTime.Now;
                newSubAmount += detail.Amount;
                updateSnapps.Add(new UpdateSnapp
                {
                    OrderDetailId = detail.Id,
                    OldQty = oldQuantity,
                    NewQty = newDetail.Quantity,
                    CreationDate = DateTime.Now,
                    IsDeleted = false,
                    IsActive = true,
                });
            }
            foreach (var item in updateSnapps)
            {
                _service._updateSnapp.Add(item);
            }
            order.SubAmount = newSubAmount;
            order.TotalAmount = (decimal)((order.SubAmount - Convert.ToDecimal(discountAmount)) + order.ShipmentAmount) < 0 ? 0 : (decimal)((order.SubAmount - Convert.ToDecimal(discountAmount)) + order.ShipmentAmount);
            order.PaymentAmount = order.TotalAmount;
            order.LastModifiedDate = DateTime.Now;
            order.DiscountAmount = Convert.ToDecimal(discountAmount);
            var paymentSnappUniqCode = _service._paymentSnappLog.FirstOrDefault(x => x.OrderId == order.Id);
            var token = "Bearer " + GetToken();
            var request = new RestRequest(Method.POST);
            var client = new RestClient($"{snappBaseUrl}/api/online/payment/v1/update");
            client.Timeout = -1;
            request.AddHeader("Authorization", token);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Cookie", "ffebcfa09c3ba2a82f8f6eca94a194aa=cfbabaa1bfec30ae3a85ec8c63991f83");
            subtotalAmount = subtotalAmount.Replace(",", "");
            totalAmount = totalAmount.Replace(",", "");
            discountAmount = discountAmount.Replace(",", "");
            var paymentSnappLog = _service._paymentSnappLog.GetAll().OrderByDescending(o => o.OrderId).FirstOrDefault(o => o.OrderId == order.Id);
            int uniqueCode = 0;
            string paymentToken = "";
            if (paymentSnappLog != null)
            {
                uniqueCode = paymentSnappLog.UniqeOrderId;
                paymentToken = paymentSnappLog.PaymentToken;
            }
            var carts = new List<cartItem>();
            decimal totalOrderDetailAmount = 0;
            foreach (var item in orderDetails)
            {
                totalOrderDetailAmount = totalOrderDetailAmount + item.Amount;
                string categoryTitle = "category";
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
                        id = Int32.Parse(uniqueCode.ToString()),
                        amount = (long)item.Amount*10,
                        category = categoryTitle,
                        count = item.Quantity,
                        name = item.Product.Title,
                        commissionType = 100
                    });
            }

            var cartList = new List<CartList>();
            cartList.Add(new CartList()
            {
                cartId = Int32.Parse(uniqueCode.ToString()),
                isShipmentIncluded = true,
                isTaxIncluded = true,
                shippingAmount = (long)order.ShipmentAmount.Value * 10,
                taxAmount = 0,
                totalAmount = (long)(totalOrderDetailAmount + order.ShipmentAmount) * 10,
                cartItems = carts,

            });


            PaymentSnappUpdateViewModel paymentSnappViewModel = new PaymentSnappUpdateViewModel()
            {
                amount = order.TotalAmount * 10,
                discountAmount = Convert.ToInt64(discountAmount) * 10,
                externalSourceAmount = 0,
                paymentMethodTypeDto = "INSTALLMENT",
                paymentToken = paymentToken,
                cartList = cartList,
            };
            var body = JsonConvert.SerializeObject(paymentSnappViewModel);
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            var jsonResponse = JObject.Parse(response.Content);

            if (jsonResponse["successful"].Value<bool>())
            {
                _service._order.Update(order);
                foreach(var removedOrderDetail in removedOrderDetails)
                {
                    _service._orderDetail.Delete(removedOrderDetail);
                }
                foreach(var orderDetail in orderDetails)
                {
                    oldQuantity = orderDetail.Quantity;
                    var product = _service._product.FirstOrDefault(x => x.Id == orderDetail.ProductId);

                    var newDetail = productInCarts.FirstOrDefault(pc => pc.Product.Id == orderDetail.ProductId);
                    product.Quantity += orderDetail.Quantity - newDetail.Quantity;
                    if (product.Quantity <= 0)
                        product.IsAvailable = false;
                    product.Parent.Quantity += orderDetail.Quantity - newDetail.Quantity;
                    if (product.Parent.Quantity <= 0)
                        product.Parent.IsAvailable = false;
                    _service._product.Update(product);
                    _service._product.Update(product.Parent);
                    _service._orderDetail.Update(orderDetail);
                }
                return Json(new { success = true, message = "عملیات با موفقیت انجام شد." }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, message = jsonResponse["errorData"]["message"].ToString() }, JsonRequestBehavior.AllowGet);
            }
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
    }
}