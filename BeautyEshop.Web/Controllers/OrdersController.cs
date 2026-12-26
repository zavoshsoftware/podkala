using BeautyEshop.Models.Entities.Order;
using BeautyEshop.Models.Entities.Product;
using BeautyEshop.Web.ViewModels.Home;
using BeautyEshop.Web.ViewModels.Order;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using BeautyEshop.Models.Entities;
using BeautyEshop.Models.Entities.Order;
using BeautyEshop.Models.Entities.Payment;
using BeautyEshop.Models.Entities.User;
using Core.Enums;
using Helpers;
using ZarinPal;
using BeautyEshop.Web.Helpers;
using System.Web.Http.Results;

namespace BeautyEshop.Web.Controllers
{
    public class OrdersController : BaseController
    {
        public OrdersController(ServiceCollections service) : base(service)
        {
        }
        private BaseViewModelHelper baseviewmodel = new BaseViewModelHelper();
        [HttpPost]
        public ActionResult AddToBasket(string productId, string quantity, string colorId, string source = null)
        {
            if (!long.TryParse(productId, out long parentId) || !int.TryParse(quantity, out int requested)
                || requested <= 0 || !long.TryParse(string.IsNullOrEmpty(colorId) ? "0" : colorId, out long color))
                return Json("invalid");

            var parent = _service._product.GetActiveEntites(p => p.Id == parentId && p.ParentId == null).FirstOrDefault();
            if (parent == null)
                return Json("invalid");

            var children = _service._product.GetActiveEntites(p => p.ParentId == parentId).ToList();
            var product = color == 0 ? children.FirstOrDefault(p => p.ColorId == null)
                : children.FirstOrDefault(p => p.ColorId == color);
            if (product == null)
                return Json(children.Count > 0 ? "noColor" : "invalid");

            if (product != null)
            {
                if (product.IsAvailable && product.Quantity >= requested)
                {
                    string cookieValue = GenerateCookieValue(product.Id.ToString(), quantity);
                    string updatedCookie = UpdateCookieQuantity(product.Id.ToString(), requested);
                    if (updatedCookie == "invalid")
                        return Json("invalid");
                    List<ProductInCart> productInCarts = new List<ProductInCart>
            {
                new ProductInCart { Product = product, Quantity = requested }
            };
                    // Retrieve the updated list of products from the updated cookie
                    var getBasketProducts = GetProductInBasketByUpdatedCookie(updatedCookie);
                    //Get Amounts After Changes For If User Was In Basket Page
                    decimal? subTotal = GetSubtotal(getBasketProducts);
                    string subTotalString = subTotal.Value.ToString("n0") + " تومان";
                    //var shipmentAmount = GetShipmentAmountByTotal((decimal)subTotal);
                    //string shipmentAmountString = shipmentAmount.ToString("n0") + "تومان";
                    var discountId = GetDiscountId();
                    decimal discountAmount = 0;
                    if (discountId != null && discountId > 0)
                    {
                        var discount = _service._discountcode.GetById(discountId.Value);
                        if (discount != null && discount.Code != "paybeauty9")
                        {
                            if (subTotal <= discount.MaxAmount)
                                discountAmount = (decimal)((subTotal * discount.Amount) / 100);
                            else
                                discountAmount = (decimal)((discount.MaxAmount * discount.Amount) / 100);

                            if (discountAmount % 1000 != 0)
                            {
                                discountAmount = Math.Ceiling(discountAmount / 1000) * 1000;
                            }
                        }
                        else
                            discountAmount = 250000;
                    }
                    string discountAmountString = discountAmount.ToString("n0") + " تومان";

                    decimal? total = (subTotal /*+ shipmentAmount*/) - discountAmount;
                    if (total < 0)
                        total = 0;
                    string totalString = total.Value.ToString("n0") + " تومان";
                    var basketProducts = productInCarts.Select(b => new
                    {
                        Id = b.Product.Id,
                        Title = b.Product.Title,
                        TitleEn = b.Product.TitleEn,
                        ImageUrl = b.Product.Parent.ImageUrl,
                        RowAmount = b.RowAmount,
                        HexCode = b.Product.Color?.HexCode,
                        Color = b.Product.Color?.Title,
                        Quantity = b.Quantity,
                        BasketCount = baseviewmodel.GetBasketCount(updatedCookie),
                        SubTotal = subTotalString,
                        //ShipmentAmount = shipmentAmountString,
                        DiscountAmount = discountAmountString,
                        TotalAmount = totalString,
                        Brand = b.Product.Brand?.Title,
                        BrandEn = b.Product.Brand?.TitleEn
                    }).ToList();

                    // فقط مقدار مجاز پذیرفته می‌شه تا کلاینت نتونه متن دلخواه توی جدول بنویسه
                    SyncCartToDb(getBasketProducts, source == BasketSuggestionSource ? source : null);

                    //return Json(new { basketProducts, updatedCookie }, JsonRequestBehavior.AllowGet);
                    return Json(new { basketProducts });
                }
                else
                {
                    //return Json(new { message = "invalid", productId = product.Id }, JsonRequestBehavior.AllowGet);
                    return Json("invalid");
                }
            }
            else
            {
                //return Json(new { message = "invalid" }, JsonRequestBehavior.AllowGet);
                return Json("invalid");
            }
        }
        // Helper method to parse the updated cookie value and get the products
        private List<ProductInCart> GetProductInBasketByUpdatedCookie(string updatedCookieValue)
        {
            var productInCarts = new List<ProductInCart>();

            if (!string.IsNullOrEmpty(updatedCookieValue))
            {
                var cookieItems = updatedCookieValue.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var item in cookieItems)
                {
                    var productDetails = item.Split('^');
                    if (productDetails.Length == 2)
                    {
                        long productId = long.Parse(productDetails[0]);
                        int quantity = int.Parse(productDetails[1]);

                        var product = _service._product.GetById(productId);
                        if (product != null)
                        {
                            productInCarts.Add(new ProductInCart
                            {
                                Product = product,
                                Quantity = quantity
                            });
                        }
                    }
                }
            }

            return productInCarts;
        }
        private string UpdateCookieQuantity(string productId, int quantityToAdd)
        {
            HttpCookie existingCookie = HttpContext.Request.Cookies["basket-podkala"];
            string updatedValue = "";
            bool productExists = false;

            if (existingCookie != null)
            {
                var cookieItems = existingCookie.Value.Split('/');
                for (int i = 0; i < cookieItems.Length - 1; i++)
                {
                    string[] item = cookieItems[i].Split('^');
                    if (item[0] == productId)
                    {
                        int existingQuantity = int.Parse(item[1]);
                        var product = _service._product.GetById(Convert.ToInt64(productId));
                        if (product.Quantity < existingQuantity + quantityToAdd)
                            return "invalid";
                        item[1] = (existingQuantity + quantityToAdd).ToString();
                        productExists = true;
                    }
                    updatedValue += item[0] + "^" + item[1] + "/";
                }
            }

            if (!productExists)
            {
                updatedValue += productId + "^" + quantityToAdd + "/";
            }

            var cookie = new HttpCookie("basket-podkala")
            {
                Name = "basket-podkala",
                Value = updatedValue,
                Expires = DateTime.Now.AddDays(1),

                Secure = false,                        // ❗ سبد خرید نباید Secure باشد
                HttpOnly = false,

                // بهتر از None → هم در WebView بهتر کار می‌کند هم روی IIS قدیمی
                SameSite = (SameSiteMode)(-1)
            };

            HttpContext.Response.Cookies.Add(cookie);

            return cookie.Value;
        }
        private string GenerateCookieValue(string code, string quantity)
        {
            string cookieValue = code + "^" + quantity + "/";
            return cookieValue;
        }

        #region CartDbSync
        // -----------------------------------------------------------------------------------
        // این ناحیه صرفاً یک آینه‌ی وضعیت سبدِ کوکی‌محور رو توی دیتابیس نگه می‌داره تا در پنل
        // ادمین بشه دید چه کاربری چه محصولی رو توی سبدشه (حتی قبل از رفتن به درگاه پرداخت) و
        // بعداً بشه برای سبدهای رهاشده یادآوری فرستاد.
        //
        // نکته‌ی مهم: منبع حقیقتِ فرایند خرید (Basket/Checkout/Finalize) همچنان و بدون هیچ
        // تغییری کوکی basket-podkala هست. این متدها هیچ‌جای منطق کوکی رو عوض نمی‌کنن، فقط
        // *بعد از* اینکه کوکی مثل قبل آپدیت شد صدا زده می‌شن و کاملاً isolate شدن: هر خطایی
        // داخلشون به‌عمد بلعیده می‌شه تا در بدترین حالت (مثلاً قطعی دیتابیس) فرایند سفارش‌گذاریِ
        // کاربر هیچ تداخلی پیدا نکنه.
        // -----------------------------------------------------------------------------------
        private const string GuestTokenCookieName = "guest-token";

        private string GetOrCreateGuestToken()
        {
            var existing = Request.Cookies[GuestTokenCookieName];
            if (existing != null && !string.IsNullOrEmpty(existing.Value))
                return existing.Value;

            string token = Guid.NewGuid().ToString("N");
            var cookie = new HttpCookie(GuestTokenCookieName, token)
            {
                Expires = DateTime.Now.AddDays(365),
                Secure = false,
                HttpOnly = true,
                SameSite = (SameSiteMode)(-1)
            };
            HttpContext.Response.Cookies.Add(cookie);
            return token;
        }

        private long? ResolveUserIdForCartSync()
        {
            if (User.Identity.IsAuthenticated)
            {
                long parsedId;
                if (Int64.TryParse(User.Identity.Name, out parsedId))
                    return parsedId;
            }

            var userCookie = GetUserCookie();
            if (userCookie != null)
            {
                long parsedId;
                if (Int64.TryParse(userCookie, out parsedId))
                    return parsedId;
            }

            return null;
        }

        // مقدار Source برای آیتم‌هایی که از بلوک پیشنهادهای صفحه‌ی سبد اضافه می‌شن
        private const string BasketSuggestionSource = "basket-suggestion";

        // source فقط برای آیتم‌هایی که همین بار *جدید* به سبد اضافه می‌شن ثبت می‌شه؛ آیتمی که از قبل
        // توی سبد بوده منبع اولیه‌ش رو نگه می‌داره.
        private void SyncCartToDb(List<ProductInCart> productInCarts, string source = null)
        {
            try
            {
                long? userId = ResolveUserIdForCartSync();
                string guestToken = userId == null ? GetOrCreateGuestToken() : null;

                Cart cart = userId != null
                    ? _service._cart.FirstOrDefault(c => c.UserId == userId && c.Status != CartStatus.Converted)
                    : _service._cart.FirstOrDefault(c => c.GuestToken == guestToken && c.Status != CartStatus.Converted);

                var existingItems = cart != null
                    ? _service._cartItem.GetAll(ci => ci.CartId == cart.Id).ToList()
                    : new List<CartItem>();

                if (productInCarts == null || productInCarts.Count == 0)
                {
                    foreach (var existingItem in existingItems)
                        _service._cartItem.Delete(existingItem.Id);

                    if (cart != null)
                    {
                        cart.LastModifiedDate = DateTime.Now;
                        _service._cart.Update(cart);
                    }
                    return;
                }

                // همون منطقی که برای order.Referrer در Finalize استفاده می‌شه
                string referrer = GetOrderReferrer();

                if (cart == null)
                {
                    cart = new Cart
                    {
                        UserId = userId,
                        GuestToken = guestToken,
                        Status = CartStatus.Active,
                        Referrer = referrer
                    };
                    _service._cart.Add(cart);
                }
                else
                {
                    cart.Status = CartStatus.Active;
                    cart.LastModifiedDate = DateTime.Now;
                    cart.Referrer = referrer;
                    _service._cart.Update(cart);
                }

                foreach (var product in productInCarts)
                {
                    var existingItem = existingItems.FirstOrDefault(ci => ci.ProductId == product.Product.Id);
                    if (existingItem == null)
                    {
                        _service._cartItem.Add(new CartItem
                        {
                            CartId = cart.Id,
                            ProductId = product.Product.Id,
                            Quantity = product.Quantity,
                            Source = source
                        });
                    }
                    else if (existingItem.Quantity != product.Quantity)
                    {
                        existingItem.Quantity = product.Quantity;
                        _service._cartItem.Update(existingItem);
                    }
                }

                foreach (var existingItem in existingItems)
                {
                    if (!productInCarts.Any(p => p.Product.Id == existingItem.ProductId))
                        _service._cartItem.Delete(existingItem.Id);
                }
            }
            catch
            {
                // عمداً بلعیده می‌شه؛ سینک سبد هیچ‌وقت نباید فرایند خرید کوکی‌محور رو مختل کنه
            }
        }

        private void MarkCartConverted(long userId, long orderId)
        {
            try
            {
                var cart = _service._cart.FirstOrDefault(c => c.UserId == userId && c.Status != CartStatus.Converted);
                if (cart == null)
                    return;

                cart.Status = CartStatus.Converted;
                cart.ConvertedOrderId = orderId;
                cart.LastModifiedDate = DateTime.Now;
                _service._cart.Update(cart);
            }
            catch
            {
                // عمداً بلعیده می‌شه؛ نباید مانع تکمیل سفارش بشه
            }
        }

        #endregion


        public decimal GetSubtotal(List<ProductInCart> orderDetails)
        {
            decimal? subTotal = 0;

            foreach (ProductInCart orderDetail in orderDetails)
            {
                decimal? amount = orderDetail.Product.Amount;
                var parentProduct = _service._product.GetById(orderDetail.Product.Id);

                if (parentProduct != null)
                {
                    if (parentProduct.IsInPromotion)
                    {
                        if (orderDetail.Product.DiscountAmount != null)
                            amount = orderDetail.Product.DiscountAmount.Value;
                    }
                }

                subTotal = subTotal + (amount * orderDetail.Quantity);
            }

            return (decimal)subTotal;
        }


        public decimal GetDiscount()
        {
            if (Request.Cookies["discount"] != null)
            {
                try
                {
                    string cookievalue = Request.Cookies["discount"].Value;

                    string[] basketItems = cookievalue.Split('|');
                    return Convert.ToDecimal(basketItems[0]);
                }
                catch (Exception)
                {
                    return 0;
                }
            }
            return 0;
        }

        [HttpGet]
        [Route("basket")]
        public ActionResult Basket()
        {
            var products = GetProductInBasketByCoockie();
            var parentIds = products.Select(p => p.Product.ParentId).Where(id => id.HasValue).Distinct().ToList();
            ViewBag.Suggestions = _service._product.GetActiveEntites(
                p => p.ParentId == null && p.IsAvailable && !parentIds.Contains(p.Id),
                new List<string> { "Brand", "Products" }).OrderByDescending(p => p.Order).Take(8).ToList();
            ViewBag.Provinces = products.Count > 0
                ? _service._province.GetActiveEntites().OrderBy(p => p.Title)
                    .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Title }).ToList()
                : new List<SelectListItem>();
            var allowDigipayReferral = IsReferredFromDigipay();
            var gateways = _service._paymentGateway.GetAll(g => !g.IsDeleted &&
                (g.IsActive || (g.Summary == "digipay" && allowDigipayReferral)));
            var gatewayNames = gateways.Select(g => g.Summary).ToList();
            ViewBag.InstallmentEnabled = gatewayNames.Contains("snapp");
            ViewBag.ZibalEnabled = gatewayNames.Contains("zibal") && ZibalHelper.IsConfigured;
            ViewBag.OnlinePaymentEnabled = !string.IsNullOrWhiteSpace(zp.GetMerchantId()) &&
                gatewayNames.Contains("zarinpal");
            ViewBag.DigipayEnabled = gatewayNames.Contains("digipay");
            if (User.IsInRole("Customer"))
                ViewBag.CheckoutCustomer = GetAuthorizedUser();
            return View(products);
        }

        [HttpPost]
        [Authorize(Roles = "Customer")]
        [ValidateAntiForgeryToken]
        public ActionResult SubmitBasketCheckout(string fullName, string mobile, string city, string postal,
            string address, string bank, bool immediateDelivery)
        {
            var parts = (fullName ?? "").Split(new[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
            mobile = NormalizeDigits(mobile);
            postal = NormalizeDigits(postal);
            if (parts.Length < 2 || parts[0].Length > 100 || parts[1].Length > 100
                || !System.Text.RegularExpressions.Regex.IsMatch(mobile, @"^09[0-9]{9}$")
                || !System.Text.RegularExpressions.Regex.IsMatch(postal, @"^[0-9]{10}$")
                || string.IsNullOrWhiteSpace(address) || address.Length > 500
                || !long.TryParse(city, out long cityId) || (bank != "snapp" && bank != "zarinpal" && bank != "digipay" && bank != "zibal")
                || !_service._city.GetActiveEntites(c => c.Id == cityId).Any())
                return Json("invalid-address");

            var result = (JsonResult)Finalize(null, mobile, postal, address.Trim(), city,
                parts[0], parts[1], bank, mobile, immediateDelivery, false, null);
            var target = result.Data as string;
            if (Uri.TryCreate(target, UriKind.Absolute, out var paymentUri) && paymentUri.Scheme == "https")
                return Json(new { url = target });
            if (Url.IsLocalUrl(target))
                return Json(new { url = target });
            return result;
        }

        private static bool CanUseCourier(string cityTitle)
        {
            return cityTitle?.Trim() == "تهران";
        }

        private static string NormalizeDigits(string value)
        {
            value = (value ?? "").Trim();
            for (int digit = 0; digit < 10; digit++)
                value = value.Replace((char)('۰' + digit), (char)('0' + digit))
                    .Replace((char)('٠' + digit), (char)('0' + digit));
            return value;
        }

        public decimal GetRemainAmountForFreeShipment(decimal? subAmount)
        {

            var settingValue = _service._settingValue.GetActiveEntites(c => c.Key == "shipment-free").FirstOrDefault();

            if (settingValue != null)
            {
                decimal shipmentFreeDecimal = Convert.ToDecimal(settingValue.Value);

                if (subAmount == null)
                    return shipmentFreeDecimal;
                if (subAmount >= shipmentFreeDecimal)
                    return 0;
                else
                    return shipmentFreeDecimal - subAmount.Value;
            }

            return 0;
        }

        public List<ProductInCart> GetProductInBasketByCoockie()
        {
            var items = new Dictionary<long, int>();
            foreach (var value in GetCookie() ?? Array.Empty<string>())
            {
                var fields = value.Split('^');
                if (fields.Length == 2 && long.TryParse(fields[0], out long id)
                    && int.TryParse(fields[1], out int quantity) && quantity > 0)
                    items[id] = quantity;
            }

            var ids = items.Keys.ToList();
            if (ids.Count == 0)
                return new List<ProductInCart>();

            return _service._product.GetActiveEntites(p => ids.Contains(p.Id) && p.ParentId != null
                    && p.Parent.IsActive && !p.Parent.IsDeleted,
                    new List<string> { "Parent", "Parent.Brand", "Brand", "Color" })
                .ToList().Select(p => new ProductInCart { Product = p, Quantity = items[p.Id] }).ToList();
        }

        public string[] GetCookie()
        {
            if (Request.Cookies["basket-podkala"] != null)
            {
                string cookievalue = Request.Cookies["basket-podkala"].Value;

                string[] basketItems = cookievalue.Split('/');

                return basketItems;
            }

            return null;
        }
        public string GetUserCookie()
        {
            if (Request.Cookies["userPhone"] != null)
            {
                string cookievalue = Request.Cookies["userPhone"].Value;


                return cookievalue;
            }

            return null;
        }


        [HttpPost]
        public ActionResult UpdateQuantity(long productId, string qty)
        {
            if (!int.TryParse(qty, out int requested) || requested < 1
                || !GetProductInBasketByCoockie().Any(item => item.Product.Id == productId))
                return Json("invalid");

            Product product = _service._product.GetById(productId);

            if (product != null)
            {
                if (product.IsAvailable && product.Quantity >= requested)
                {
                    // Update the cookie with the new quantity
                    string updatedValue = UpdateCookie(product.Id.ToString(), qty);

                    // Get updated basket information
                    var productInCarts = GetProductInBasketByUpdatedCookie(updatedValue);
                    decimal? subTotal = GetSubtotal(productInCarts);
                    string subTotalString = subTotal.Value.ToString("n0") + " تومان";
                    var discountId = GetDiscountId();
                    decimal discountAmount = 0;
                    if (discountId != null && discountId > 0)
                    {
                        var discount = _service._discountcode.GetById(discountId.Value);
                        if (discount != null && discount.Code != "paybeauty9")
                        {
                            if (subTotal <= discount.MaxAmount)
                                discountAmount = (decimal)((subTotal * discount.Amount) / 100);
                            else
                                discountAmount = (decimal)((discount.MaxAmount * discount.Amount) / 100);

                            if (discountAmount % 1000 != 0)
                            {
                                discountAmount = Math.Ceiling(discountAmount / 1000) * 1000;
                            }
                        }
                        else
                        {
                            discountAmount = 250000;
                        }
                    }
                    string discountAmountString = discountAmount.ToString("n0") + " تومان";
                    decimal subTotalBeforeShipment = (decimal)(subTotal - discountAmount);
                    decimal shipmentAmount = 0;
                    decimal remailToFreeShipmentAmount = GetRemainAmountForFreeShipment(subTotalBeforeShipment);
                    if (remailToFreeShipmentAmount > 0)
                    {
                        shipmentAmount = Convert.ToDecimal(_service._settingValue
                    .GetActiveEntites(c => c.Key == "shipment-amount")
                    .FirstOrDefault()?.Value);

                    }
                    decimal? total = (subTotal + shipmentAmount) - discountAmount;
                    if (total < 0)
                        total = 0;
                    string totalString = total.Value.ToString("n0") + " تومان";


                    if (remailToFreeShipmentAmount > 0)
                    {
                        shipmentAmount = Convert.ToDecimal(_service._settingValue
                    .GetActiveEntites(c => c.Key == "shipment-amount")
                    .FirstOrDefault()?.Value);

                    }
                    var basketProducts = productInCarts.Select(b => new
                    {
                        BasketCount = baseviewmodel.GetBasketCount(null),
                        SubTotal = subTotalString,
                        DiscountAmount = discountAmountString,
                        TotalAmount = totalString,
                        ShipmentAmount = shipmentAmount.ToString("n0") + " تومان",
                        remailToFreeShipmentAmount = remailToFreeShipmentAmount
                    }).ToList();

                    SyncCartToDb(productInCarts);

                    return Json(basketProducts);
                }
                else
                {
                    return Json("invalid", JsonRequestBehavior.AllowGet);
                }
            }
            else
            {
                return Json("invalid", JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public ActionResult RemoveDiscount()
        {
            List<ProductInCart> productInCarts = GetProductInBasketByCoockie();
            decimal? subTotal = GetSubtotal(productInCarts);
            string subTotalString = subTotal.Value.ToString("n0") + " تومان";
            decimal discountAmount = 0;
            RemoveCookie("discount");
            string discountAmountString = discountAmount.ToString("n0") + " تومان";
            decimal subTotalBeforeShipment = (decimal)(subTotal - discountAmount);
            decimal shipmentAmount = 0;
            decimal remailToFreeShipmentAmount = GetRemainAmountForFreeShipment(subTotalBeforeShipment);
            if (remailToFreeShipmentAmount > 0)
            {
                shipmentAmount = Convert.ToDecimal(_service._settingValue
            .GetActiveEntites(c => c.Key == "shipment-amount")
            .FirstOrDefault()?.Value);

            }
            decimal? total = (subTotal + shipmentAmount) - discountAmount;
            if (total < 0)
                total = 0;
            string totalString = total.Value.ToString("n0") + " تومان";


            if (remailToFreeShipmentAmount > 0)
            {
                shipmentAmount = Convert.ToDecimal(_service._settingValue
            .GetActiveEntites(c => c.Key == "shipment-amount")
            .FirstOrDefault()?.Value);

            }
            var basketProducts = new
            {
                BasketCount = baseviewmodel.GetBasketCount(null),
                SubTotal = subTotalString,
                DiscountAmount = discountAmountString,
                TotalAmount = totalString,
                ShipmentAmount = shipmentAmount.ToString("n0") + " تومان",
                remailToFreeShipmentAmount = remailToFreeShipmentAmount
            };

            return Json(basketProducts);
        }

        private string UpdateCookie(string code, string quantity)
        {
            string cookievalue = null;

            if (Request.Cookies["basket-podkala"] != null)
            {
                bool changeCurrentItem = false;
                cookievalue = Request.Cookies["basket-podkala"].Value;

                string[] coockieItems = cookievalue.Split('/');

                for (int i = 0; i < coockieItems.Length - 1; i++)
                {
                    string[] coockieItem = coockieItems[i].Split('^');

                    if (coockieItem[0] == code)
                    {
                        coockieItem[1] = (quantity).ToString();
                        changeCurrentItem = true;
                        coockieItems[i] = coockieItem[0] + "^" + coockieItem[1];
                        break;
                    }
                }

                if (changeCurrentItem)
                {
                    cookievalue = null;
                    for (int i = 0; i < coockieItems.Length - 1; i++)
                    {
                        cookievalue = cookievalue + coockieItems[i] + "/";
                    }
                }
                else
                {
                    cookievalue = cookievalue + code + "^" + quantity + "/";
                }
            }
            else
            {
                cookievalue = code + "^" + quantity + "/";
            }

            // Update the cookie immediately
            var cookie = new HttpCookie("basket-podkala")
            {
                Name = "basket-podkala",
                Value = cookievalue,
                Expires = DateTime.Now.AddDays(1),

                Secure = false,                        // ❗ سبد خرید نباید Secure باشد
                HttpOnly = false,

                // بهتر از None → هم در WebView بهتر کار می‌کند هم روی IIS قدیمی
                SameSite = (SameSiteMode)(-1)
            };

            HttpContext.Response.Cookies.Add(cookie);

            return cookievalue;
        }


        [HttpPost]
        public ActionResult RemoveProductFromCookie(string code)
        {
            string[] cookieItems = GetCookie();
            string updatedValue = "";

            // Remove the specified product from the cookie
            for (int i = 0; i < cookieItems.Length - 1; i++)
            {
                string[] cookieItem = cookieItems[i].Split('^');
                if (cookieItem[0] != code)
                {
                    updatedValue += cookieItem[0] + "^" + cookieItem[1] + "/";
                }
            }

            // Update the cookie immediately
            var cookie = new HttpCookie("basket-podkala")
            {
                Name = "basket-podkala",
                Value = updatedValue,
                Expires = DateTime.Now.AddDays(1),

                Secure = false,                        // ❗ سبد خرید نباید Secure باشد
                HttpOnly = false,

                // بهتر از None → هم در WebView بهتر کار می‌کند هم روی IIS قدیمی
                SameSite = (SameSiteMode)(-1)
            };

            HttpContext.Response.Cookies.Add(cookie);


            var getBasketProducts = GetProductInBasketByUpdatedCookie(updatedValue);
            //Get Amounts After Changes For If User Was In Basket Page
            decimal? subTotal = GetSubtotal(getBasketProducts);
            string subTotalString = subTotal.Value.ToString("n0") + " تومان";
            //var shipmentAmount = GetShipmentAmountByTotal((decimal)subTotal);
            //string shipmentAmountString = shipmentAmount.ToString("n0") + "تومان";
            var discountId = GetDiscountId();
            decimal discountAmount = 0;
            if (discountId != null && discountId > 0)
            {
                var discount = _service._discountcode.GetById(discountId.Value);
                if (discount != null && discount.Code != "paybeauty9")
                {
                    if (subTotal <= discount.MaxAmount)
                        discountAmount = (decimal)((subTotal * discount.Amount) / 100);
                    else
                        discountAmount = (decimal)((discount.MaxAmount * discount.Amount) / 100);

                    if (discountAmount % 1000 != 0)
                    {
                        discountAmount = Math.Ceiling(discountAmount / 1000) * 1000;
                    }
                }
                else
                {
                    discountAmount = 250000;
                }
            }
            string discountAmountString = discountAmount.ToString("n0") + " تومان";
            decimal subTotalBeforeShipment = (decimal)(subTotal - discountAmount);
            decimal shipmentAmount = 0;
            decimal remailToFreeShipmentAmount = GetRemainAmountForFreeShipment(subTotalBeforeShipment);
            if (remailToFreeShipmentAmount > 0)
            {
                shipmentAmount = Convert.ToDecimal(_service._settingValue
            .GetActiveEntites(c => c.Key == "shipment-amount")
            .FirstOrDefault()?.Value);

            }


            decimal? total = (subTotal + shipmentAmount) - discountAmount;
            if (total < 0)
                total = 0;
            string totalString = total.Value.ToString("n0") + " تومان";
            var basketProducts = getBasketProducts.Select(b => new
            {
                BasketCount = baseviewmodel.GetBasketCount(updatedValue),
                SubTotal = subTotalString,
                DiscountAmount = discountAmountString,
                TotalAmount = totalString,
                ShipmentAmount = shipmentAmount.ToString("n0") + " تومان",
                remailToFreeShipmentAmount = remailToFreeShipmentAmount
            }).ToList();

            SyncCartToDb(getBasketProducts);

            return Json(basketProducts);
        }



        [HttpGet]
        [Route("checkout")]
        public ActionResult Checkout()
        {
            if (!User.IsInRole("Customer"))
            {
                var returnUrl = Url.Action("Basket", new { step = "checkout" });
                return RedirectToAction("Login", "Accounts", new { returnUrl });
            }
            return RedirectToAction("Basket", new { step = "checkout" });
        }


        public User GetCurrentUser()
        {
            if (User.Identity.IsAuthenticated)
            {
                var identity = (System.Security.Claims.ClaimsIdentity) User.Identity;
                string role = identity.FindFirst(System.Security.Claims.ClaimTypes.Role).Value;
                string id = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                long userId = Int64.Parse(id);
                User user = _service._user.GetById(userId);

                return user;
            }
            else if (GetUserCookie() != null)
            {
                User user = _service._user.GetById(Convert.ToInt64(GetUserCookie()));

                return user;
            }

            return null;

        }

        public ActionResult FillCities(string id)
        {
            if (!long.TryParse(id, out long provinceId))
                return Json(new List<CityItemViewModel>(), JsonRequestBehavior.AllowGet);
            //   ViewBag.cityId = ReturnCities(provinceId);
            var cities = _service._city.GetActiveEntites(c => c.ProvinceId == provinceId).OrderBy(current => current.Title).ToList();
            List<CityItemViewModel> cityItems = new List<CityItemViewModel>();
            foreach (City city in cities)
            {
                cityItems.Add(new CityItemViewModel()
                {
                    Text = city.Title,
                    Value = city.Id.ToString(),
                    CanUseCourier = CanUseCourier(city.Title)
                });
            }
            return Json(cityItems, JsonRequestBehavior.AllowGet);
        }

        // آیا کاربر از دیجی‌پی به سایت اومده؟ سه تا سیگنال رو به ترتیب اعتبار چک می‌کنه:
        // ۱. Session["IsDigipayReferral"] - قوی‌ترین و قابل‌اعتمادترین؛ از پارامتر
        //    dp-source روی URL لندینگ‌پیج ست می‌شه (BaseController.OnActionExecuting) و
        //    برخلاف Referer، مستقل از نوع بازشدن لینکه (اپ نیتیو/وب‌ویو/مرورگر معمولی)
        // ۲. Session["Referrer"] - ریفرر سشن (ممکنه با یه ریفرر قدیمی‌تر پر شده باشه)
        // ۳. Request.UrlReferrer همین درخواست فعلی - fallback مستقل از تاریخچه‌ی سشن
        private string GetOrderReferrer()
        {
            // لینک /dp برای کمپین پیامکی است: دیجی‌پی را نمایش می‌دهد، اما attribution پیامک می‌ماند.
            if (String.Equals(Session["DigipayReferralSource"] as string, "sms", StringComparison.OrdinalIgnoreCase))
                return "sms";

            return IsReferredFromDigipay()
                ? "digipay"
                : Session["Referrer"]?.ToString();
        }

        public bool IsReferredFromDigipay()
        {
            if (Session["IsDigipayReferral"] as bool? == true)
                return true;

            return IsDigipayHost(Session["Referrer"] as string) ||
                   IsDigipayHost(Request.UrlReferrer?.ToString());
        }

        private static bool IsDigipayHost(string referrer)
        {
            if (string.IsNullOrEmpty(referrer))
                return false;

            Uri referrerUri;
            if (!Uri.TryCreate(referrer, UriKind.Absolute, out referrerUri))
                return false;

            // با هاست واقعی چک می‌شه (نه صرفاً substring روی کل URL) تا هم زیردامنه‌ها
            // (mydigipay.com، www.digipay.com، app.digipay.com و...) درست تشخیص داده بشن،
            // هم یه دامنه‌ی غیرمرتبط که فقط شبیه دیجی‌پی می‌نویسه (مثلاً digipay.com.fake.ir) قبول نشه
            var host = referrerUri.Host;
            string[] digipayDomains = { "digipay.com", "mydigipay.com" };
            return digipayDomains.Any(domain =>
                host.Equals(domain, StringComparison.OrdinalIgnoreCase) ||
                host.EndsWith("." + domain, StringComparison.OrdinalIgnoreCase));
        }

        public long? GetDiscountId()
        {
            if (Request.Cookies["discount"] != null)
            {
                try
                {
                    string cookievalue = Request.Cookies["discount"].Value;

                    string[] basketItems = cookievalue.Split('|');
                    string code = basketItems[1];
                    DiscountCode discountCode =
                       _service._discountcode.GetActiveEntites(current => current.Code == code).FirstOrDefault();

                    return discountCode?.Id;
                }
                catch (Exception e)
                {
                    return null;
                }
            }
            return null;
        }

        public List<long> GetNonStockProductList(List<OrderDetail> orderDetails)
        {

            List<long> nonStockProducts = new List<long>();

            foreach (OrderDetail orderDetail in orderDetails)
            {
                Product product = _service._product.GetById(orderDetail.ProductId);

                if (product == null || product.Quantity < orderDetail.Quantity)
                {
                    nonStockProducts.Add(orderDetail.ProductId);
                }
            }

            return nonStockProducts;
        }
        public CookieToOrderViewModel ConvertCoockieToOrder(List<ProductInCart> products, long userId, bool immediateDelivery, bool isUseWalletCheckbox)
        {
            try
            {
                decimal subTotal = GetSubtotal(products);
                var discountId = GetDiscountId();
                decimal discountAmount = 0;
                if (discountId != null && discountId > 0)
                {
                    var discount = _service._discountcode.GetById(discountId.Value);
                    if (discount != null && discount.Code != "paybeauty9")
                    {
                        if (subTotal < discount.MaxAmount)
                            discountAmount = (subTotal * discount.Amount) / 100;
                        else
                            discountAmount = (discount.MaxAmount * discount.Amount) / 100;

                        if (discountAmount % 1000 != 0)
                        {
                            discountAmount = Math.Ceiling(discountAmount / 1000) * 1000;
                        }
                    }
                    else
                    {
                        discountAmount = 250000;
                    }
                }
                decimal remailToFreeShipmentAmount = GetRemainAmountForFreeShipment(subTotal - discountAmount);


                decimal shipmentAmount = 0;
                if (remailToFreeShipmentAmount != 0)
                {
                    if (immediateDelivery == false)
                    {
                        shipmentAmount = Convert.ToDecimal(_service._settingValue
                            .GetActiveEntites(c => c.Key == "shipment-amount")
                            .FirstOrDefault()?.Value);
                    }
                    else
                        shipmentAmount = 0;
                }
                else
                    shipmentAmount = 0;

                decimal walletAmount = 0;
                var user = _service._user.GetById(userId);
                if(isUseWalletCheckbox == true && user != null && user.WalletAmount.HasValue)
                {
                    walletAmount = user.WalletAmount.Value;
                }

                Order order = new Order();


                order.IsActive = true;
                order.IsDeleted = false;
                order.IsPaid = false;
                order.CreationDate = DateTime.Now;
                order.LastModifiedDate = DateTime.Now;
                order.OrderStatus = OrderStatus.WaitForPayment;
                order.SubAmount = subTotal;
                //order.OrderType = OrderType.Site;
                order.DiscountAmount = discountAmount;
                order.DiscountCodeId = discountId;
                order.ShipmentAmount = shipmentAmount;
                order.UsedWalletAmount = walletAmount;
                order.IsImmediateDelivery = immediateDelivery;
                order.UserId = userId;
                order.PaymentAmount = 0;
                order.OrderType = OrderType.Site;
                order.TotalAmount = Convert.ToDecimal(order.SubAmount + order.ShipmentAmount - order.DiscountAmount - order.UsedWalletAmount);

                // توجه: سفارش عمداً اینجا Add/ذخیره نمی‌شود. مسئول این کار Finalize است،
                // بعد از تکمیل و اعتبارسنجی آدرس/شهر/درگاه پرداخت، تا هیچ‌وقت یک سفارش
                // ناقص (بدون آدرس/درگاه) در دیتابیس ثبت نشود.
                List<OrderDetail> orderDetails = new List<OrderDetail>();
                foreach (ProductInCart product in products)
                {
                    decimal? amount = product.Product.Amount;

                    if (product.Product.IsInPromotion)
                    {
                        if (product.Product.DiscountAmount != null)
                            amount = product.Product.DiscountAmount.Value;
                    }

                    OrderDetail orderDetail = new OrderDetail()
                    {
                        ProductId = product.Product.Id,
                        Quantity = product.Quantity,
                        RowAmount = amount.Value * product.Quantity,
                        IsDeleted = false,
                        IsActive = true,
                        CreationDate = DateTime.Now,
                        Amount = amount.Value
                    };
                    orderDetails.Add(orderDetail);
                }
                order.OrderDetails = orderDetails;
                CookieToOrderViewModel result = new CookieToOrderViewModel()
                {
                    Order = order,
                    OrderDetails = orderDetails
                };
                return result;
            }
            catch (Exception e)
            {
                return null;
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult Finalize(string email, string cellnumber, string postal,
                                    string address, string city, string firstName, string lastName,
                                    string bank, string phoneNumber, bool immediateDelivery,
                                    bool isUseWalletCheckbox
            , string customerDesc)
        {
            try
            {
                if (string.IsNullOrEmpty(address) || string.IsNullOrWhiteSpace(address))
                    return Json("noAddress", JsonRequestBehavior.AllowGet);

                if (!User.Identity.IsAuthenticated && GetUserCookie() == null)
                    return Json("/login?ReturnUrl=checkout", JsonRequestBehavior.AllowGet);

                // اعتبارسنجی شهر همین‌جا، قبل از ساخت هر رکوردی؛ قبلاً Int64.Parse(city) بعد از
                // ساخت سفارش اجرا می‌شد و اگه شکست می‌خورد یه سفارش ناقص (بدون آدرس/شهر/درگاه) توی دیتابیس جا می‌موند
                long cityId;
                if (!Int64.TryParse(city, out cityId))
                    return Json("false", JsonRequestBehavior.AllowGet);

                if (immediateDelivery)
                {
                    var cityTitle = _service._city.GetActiveEntites(c => c.Id == cityId).Select(c => c.Title).FirstOrDefault();
                    if (!CanUseCourier(cityTitle))
                        return Json("invalid-delivery");
                }

                var gateway = _service._paymentGateway.GetActiveEntites(pg => pg.Summary == bank).FirstOrDefault();
                if (gateway == null && bank == "digipay" && IsReferredFromDigipay())
                {
                    // درگاه دیجی‌پی غیرفعاله، ولی چون کاربر از خودِ mydigipay.com اومده
                    // اجازه بده با همین درگاه (غیرفعال برای بقیه) خرید رو کامل کنه
                    gateway = _service._paymentGateway.FirstOrDefault(pg => pg.Summary == "digipay" && !pg.IsDeleted);
                }
                if (gateway == null || (bank == "zarinpal" && string.IsNullOrWhiteSpace(zp.GetMerchantId()))
                    || (bank == "zibal" && !ZibalHelper.IsConfigured))
                    return Json("false", JsonRequestBehavior.AllowGet);

                if (isUseWalletCheckbox == true && gateway.IsAvailableWithWallet == false)
                    return Json("unavailable-with-wallet", JsonRequestBehavior.AllowGet);

                var discountId = GetDiscountId();
                if (gateway.IsAvailableWithDiscount == false && discountId != null && discountId > 0)
                    return Json("unavailable-with-discount", JsonRequestBehavior.AllowGet);

                TempData["emptyDigipay"] = false;
                long userId = 0;
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string name = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    userId = Int64.Parse(name);
                }
                else if (GetUserCookie() != null)
                {
                    userId = Int64.Parse(GetUserCookie());
                }

                User user = _service._user.GetById(userId);
                if (user == null)
                    return Json("false", JsonRequestBehavior.AllowGet);

                List<ProductInCart> productInCarts = GetProductInBasketByCoockie();
                if (productInCarts.Count == 0)
                    return Json("emptyBasket", JsonRequestBehavior.AllowGet);

                // بررسی موجودی قبل از ساخت سفارش (نه بعدش)، تا اگه محصولی بین افزودن به سبد
                // و لحظه‌ی نهایی‌کردن ناموجود شده باشه، هیچ سفارش ناقصی در دیتابیس باقی نمونه
                List<OrderDetail> tentativeDetails = productInCarts
                    .Select(pc => new OrderDetail { ProductId = pc.Product.Id, Quantity = pc.Quantity })
                    .ToList();
                List<long> nonStockProducts = GetNonStockProductList(tentativeDetails);

                if (nonStockProducts.Any())
                {
                    string returnProducts = "";
                    foreach (long productId in nonStockProducts)
                    {
                        Product product = _service._product.GetById(productId);

                        if (product != null)
                            returnProducts = returnProducts + product.Title + "|";
                    }
                    DeleteBasketCookie("basket-podkala");
                    return Json("nonstock|" + returnProducts, JsonRequestBehavior.AllowGet);
                }

                CookieToOrderViewModel orderAndDetails = ConvertCoockieToOrder(productInCarts, userId, immediateDelivery, isUseWalletCheckbox);
                if (orderAndDetails == null || orderAndDetails.Order == null)
                    return Json("false", JsonRequestBehavior.AllowGet);

                Order order = orderAndDetails.Order;

                UserAddress userAddress = new UserAddress()
                {
                    Address = address,
                    PostalCode = postal,
                    PhoneNumber = phoneNumber,
                    CityId = cityId,
                    CreationDate = DateTime.Now,
                    IsActive = true,
                    IsDeleted = false,
                    CreatorUserId = user.Id,
                    UserId = user.Id,
                };
                _service._userAddress.Add(userAddress);

                order.FirstName = firstName;
                order.LastName = lastName;
                // شماره موبایلِ سفارش همیشه از روی کاربر لاگین‌شده گرفته می‌شود، نه از مقدار ارسالی
                // فرم؛ چون این باید همان شماره‌ای باشد که کاربر با آن وارد شده و نباید قابل جعل باشد
                order.PhoneNumber = user.PhoneNumber;
                order.Address = address;
                order.CustomerDescription = customerDesc;
                order.PostalCode = postal;
                // اگه سفارش با تشخیص dp-source/دیجی‌پی باز شده، همینو به‌عنوان ریفرر ثبت کن -
                // حتی اگه Session["Referrer"] قبلاً (توی همین سشن) با یه منبع دیگه پر شده باشه
                order.Referrer = GetOrderReferrer();
                order.UserAddressId = userAddress.Id;
                order.PaymentGatewayId = gateway.Id;

                // تنها Add؛ سفارش از همون ابتدا کامل (با آدرس/شهر/درگاه) ذخیره می‌شود،
                // نه اینکه خام ثبت بشه و بعداً patch بخوره
                _service._order.Add(order);

                // سبدِ آینه‌ای این کاربر رو Converted علامت بزن (صرفاً گزارشی؛ ایزوله و بی‌خطر)
                MarkCartConverted(userId, order.Id);

                string res = "";
                if (bank == "zibal")
                {
                    if (order.Id <= 0)
                        return Json("false");
                    var trackId = ZibalHelper.RequestPayment(order.TotalAmount, order.Id, order.PhoneNumber);
                    if (trackId <= 0)
                        return Json("false");

                    var pending = new BeautyEshop.Models.Entities.Payment.Payment
                    {
                        OrderId = order.Id,
                        Amount = order.TotalAmount,
                        SaleReferenceId = trackId,
                        PaymentStatus = "zibal-pending",
                        CreationDate = DateTime.Now,
                        IsActive = true
                    };
                    _service._payment.Add(pending);
                    if (pending.Id <= 0)
                        return Json("false");
                    res = ZibalHelper.PaymentUrl(trackId);
                }
                else if (bank == "zarinpal")
                {
                    var callbackUrl = WebConfigurationManager.AppSettings["callBackUrlZaringPal"];
                    if (string.IsNullOrWhiteSpace(callbackUrl))
                        callbackUrl = Url.Action("Callback", "Orders", null, Request.Url.Scheme);
                    PaymentResponse paymentResponse = zp.ZarinPalRedirect(order.TotalAmount, order.PhoneNumber, callbackUrl);
                    InsertToAuthority(order.Id, paymentResponse.Authority, order.TotalAmount);
                    res = paymentResponse.PaymentURL;
                }
                else if (bank == "snapp")
                {
                    res = Url.Action("Index", "PaymentSnapp", new { id = order.Id });
                }
                else if (bank == "digipay")
                {
                    res = Url.Action("Index", "PaymentDigipay", new { id = order.Id });
                }

                return Json(res, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [NonAction]
        public void InsertToAuthority(long orderId, string authority, decimal amount)
        {
            ZarinpallAuthority zarinpallAuthority = new ZarinpallAuthority()
            {
                OrderId = orderId,
                Authority = authority,
                Amount = amount,
                CreationDate = DateTime.Now,
                IsDeleted = false,
                IsActive = true
            };

            _service._zarinpallAuthority.Add(zarinpallAuthority);
        }

        ZarinPalHelper zp = new ZarinPalHelper();






        [HttpPost]
        public ActionResult DiscountRequestPost(string coupon)
        {
            DiscountCode discount =
                _service._discountcode.FirstOrDefault(current => current.Code == coupon &&
                                                           current.IsDeleted == false && current.IsActive);

            List<ProductInCart> productInCarts = GetProductInBasketByCoockie();
            if (discount == null || productInCarts.Count == 0)
                return Json("invalid");
            if (discount.Code.ToLower() != "paybeauty9")
            {
                string result = CheckCouponValidation(discount, GetSubtotal(productInCarts));
                if (result != "true")
                    return Json(result, JsonRequestBehavior.AllowGet);
            }
            decimal subTotal = GetSubtotal(productInCarts);

            string subTotalString = subTotal.ToString("n0") + " تومان";

            decimal? discountAmount = 0;
            string discountAmountString = "";
            if (discount.Code.ToLower() != "paybeauty9")
            {
                discountAmountString = discountAmount.Value.ToString("n0") + " تومان";
                discountAmount = SetDiscountCookie(discount.Amount.ToString(), coupon, subTotal);
            }
            else
            {
                if (subTotal >= 2000000)
                {
                    discountAmount = SetDiscountCookie("250000", coupon, subTotal);
                }
                else
                {
                    return Json("underLimit", JsonRequestBehavior.AllowGet);
                }
            }
            //discountAmount = GetDiscount(); برای اینکه بدون رفرش کردن مقدار جدید رو بخونیم نباید از کوکی دوباره مقادیر رو بگیریم
            discountAmountString = discountAmount.Value.ToString("n0") + " تومان";
            decimal subTotalBeforeShipment = (decimal)(subTotal - discountAmount);
            decimal shipmentAmount = 0;
            decimal remailToFreeShipmentAmount = GetRemainAmountForFreeShipment(subTotalBeforeShipment);
            if (remailToFreeShipmentAmount > 0)
            {
                shipmentAmount = Convert.ToDecimal(_service._settingValue
            .GetActiveEntites(c => c.Key == "shipment-amount")
            .FirstOrDefault()?.Value);

            }
            decimal? total = (subTotal + shipmentAmount) - discountAmount;
            if (total < 0)
                total = 0;
            string totalString = total.Value.ToString("n0") + " تومان";
            var basketProducts = productInCarts.Select(b => new
            {
                BasketCount = baseviewmodel.GetBasketCount(null),
                SubTotal = subTotalString,
                DiscountAmount = discountAmountString,
                TotalAmount = totalString,
                ShipmentAmount = shipmentAmount.ToString("n0") + " تومان",
                remailToFreeShipmentAmount = remailToFreeShipmentAmount
            }).ToList();
            return Json(new { basketProducts }, JsonRequestBehavior.AllowGet);
        }
        public decimal SetDiscountCookie(string discountAmount, string discountCode, decimal subTotal)
        {
            var discount = _service._discountcode.FirstOrDefault(d => d.Code == discountCode);
            if (discount.Code.ToLower() != "paybeauty9")
            {
                if (subTotal < discount.MaxAmount)
                    discountAmount = ((subTotal * Convert.ToDecimal(discountAmount)) / 100).ToString();
                else
                    discountAmount = ((discount.MaxAmount * Convert.ToDecimal(discountAmount)) / 100).ToString();

                if (Convert.ToDecimal(discountAmount) % 1000 != 0)
                {
                    var newDiscountAmount = Math.Ceiling(Convert.ToDecimal(discountAmount) / 1000) * 1000;
                    discountAmount = newDiscountAmount.ToString();
                }
            }
            HttpContext.Response.Cookies.Set(new HttpCookie("discount")
            {
                Name = "discount",
                Value = discountAmount + "|" + discountCode,
                Expires = DateTime.Now.AddDays(1),

                Secure = false,                        // ❗ سبد خرید نباید Secure باشد
                HttpOnly = false,

                // بهتر از None → هم در WebView بهتر کار می‌کند هم روی IIS قدیمی
                SameSite = (SameSiteMode)(-1)
            });
            return Convert.ToDecimal(discountAmount);
        }
        [AllowAnonymous]
        public string CheckCouponValidation(DiscountCode discount, decimal total)
        {

            if (discount == null)
                return "Invald";

            //after orders initialized
            if (!discount.IsMultiUsing)
            {
                bool isUse = false;
                var isPayOrder = _service._order.FirstOrDefault(o => o.IsPaid && o.DiscountCodeId == discount.Id);
                if (isPayOrder != null)
                {
                    isUse = true;
                }
                //if (discount.IsUsed)
                if (isUse == true)
                    return "Used";
            }
            //else
            //{
            //    long userId = Int64.Parse(User.Identity.Name);
            //    bool isUse = false;
            //    var isPayOrder = _service._order.FirstOrDefault(o => o.IsPaid && o.DiscountCodeId == discount.Id && o.UserId == userId);
            //    if (isPayOrder != null)
            //    {
            //        isUse = true;
            //    }
            //    if (isUse == true)
            //        return "Used";
            //}

            if (discount.ExpireDate < DateTime.Today)
                return "Expired";


            //if (discount.IsForFirstOrder)
            //{
            //    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;

            //    string name = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;

            //    long userId = Int64.Parse(name);

            //    if (db.Orders.Any(c => c.UserId == userId && c.IsPaid && c.SaleReferenceId != null))
            //    {
            //        return "notFirstOrder";
            //    }

            //    return "true";
            //}

            if (discount.UserId != null)
            {
                long userId = Int64.Parse(User.Identity.Name);

                if (discount.UserId != userId)
                {
                    //User user =
                    //    db.Users.FirstOrDefault(c => c.Id == userId && c.IsDeleted == false && c.SecurityRole == SecurityRole.Customer);

                    //var otherUser = db.Users.Where(c =>
                    //    c.CellNum == user.CellNum && c.IsDeleted == false && c.SecurityRole == SecurityRole.Customer).ToList();

                    //foreach (User user1 in otherUser)
                    //{
                    //    if (user1.Id == discount.UserId)
                    //        return "true";
                    //}

                    return "Invald";
                }
            }


            return "true";
        }


        private String MerchantId = WebConfigurationManager.AppSettings["MerchantId"];

        public long GetAmountByAuthority(string authority)
        {
            ZarinpallAuthority zarinpallAuthority =
                _service._zarinpallAuthority.GetActiveEntites(current => current.Authority == authority).FirstOrDefault();

            if (zarinpallAuthority != null)
                return Convert.ToInt64(zarinpallAuthority.Amount);

            return 0;
        }
        public Order GetOrderByAuthority(string authority)
        {
            ZarinpallAuthority zarinpallAuthority =
                _service._zarinpallAuthority.GetActiveEntites(current => current.Authority == authority).FirstOrDefault();

            if (zarinpallAuthority != null)
                return
                    _service._order.GetById(zarinpallAuthority.OrderId);
            else
                return null;
        }
        [AllowAnonymous]
        [Route("callback/zibal")]
        public ActionResult ZibalCallback(int? success, long? trackId, long? orderId)
        {
            var failed = new CallBackViewModel();
            if (success != 1 || !(trackId > 0) || !(orderId > 0) || !ZibalHelper.IsConfigured)
                return View("Callback", failed);

            try
            {
                var payment = _service._payment.GetActiveEntites(item => item.OrderId == orderId.Value
                        && item.SaleReferenceId == trackId.Value && item.Order.PaymentGateway.Summary == "zibal"
                        && !item.Order.IsDeleted && item.PaymentStatus == "zibal-pending",
                        new List<string> { "Order" }).FirstOrDefault();
                if (payment == null || payment.Order.IsPaid || payment.Amount != payment.Order.TotalAmount
                    || payment.Order.OrderStatus != OrderStatus.WaitForPayment)
                    return View("Callback", failed);

                var reference = ZibalHelper.VerifyPayment(trackId.Value, orderId.Value, payment.Amount);
                if (reference == null)
                    return View("Callback", failed);

                var result = CompleteZibalPayment(payment, reference);
                if (result == null)
                    return RedirectToAction("Basket");

                RemoveCookie("basket-podkala");
                RemoveCookie("discount");
                NotifyAdminsOfPurchase(result.OrderCode);
                try
                {
                    _service._smslog.Add(SendSms.SendThanksSmsV2(result.Order.PhoneNumber, result.Order.User?.FullName, result.OrderCode));
                }
                catch (Exception exception)
                {
                    System.Diagnostics.Trace.TraceError("Zibal SMS for order {0}: {1}", orderId, exception.GetType().Name);
                }
                return View("Callback", result);
            }
            catch (Exception exception)
            {
                System.Diagnostics.Trace.TraceError("Zibal callback for order {0}: {1}", orderId, exception.GetType().Name);
                return View("Callback", failed);
            }
        }

        private static CallBackViewModel CompleteZibalPayment(BeautyEshop.Models.Entities.Payment.Payment pending, string reference)
        {
            using (var database = new BeautyEshop.Models.DatabaseContext())
            using (var transaction = database.Database.BeginTransaction(System.Data.IsolationLevel.Serializable))
            {
                var lockedId = database.Database.SqlQuery<long>("SELECT Id FROM dbo.Orders WITH (UPDLOCK) WHERE Id = @p0", pending.OrderId)
                    .SingleOrDefault();
                var order = database.Orders.Include(item => item.PaymentGateway).Include(item => item.User)
                    .SingleOrDefault(item => item.Id == lockedId);
                if (order == null || order.IsDeleted || order.IsPaid || order.TotalAmount != pending.Amount
                    || order.OrderStatus != OrderStatus.WaitForPayment || order.PaymentGateway?.Summary != "zibal")
                    return null;

                var payment = database.Payments.Single(item => item.Id == pending.Id && item.OrderId == order.Id
                    && item.SaleReferenceId == pending.SaleReferenceId && item.Amount == pending.Amount
                    && item.IsActive && !item.IsDeleted && !item.IsSuccess && item.PaymentStatus == "zibal-pending");
                payment.IsSuccess = true;
                payment.PaymentStatus = "zibal-paid";
                payment.ReferenceNumber = reference;
                payment.LastModifiedDate = DateTime.Now;
                SetPaid(order, reference);

                var details = database.OrderDetails.Include(item => item.Product.Parent).Include(item => item.Product.Color)
                    .Where(item => item.OrderId == order.Id && item.IsActive && !item.IsDeleted).ToList();
                foreach (var detail in details)
                {
                    var product = detail.Product;
                    product.Quantity -= detail.Quantity;
                    if (product.Quantity <= 0)
                        product.IsAvailable = false;
                    if (product.Parent == null)
                        continue;
                    product.Parent.Quantity -= detail.Quantity;
                    if (product.Parent.Quantity <= 0)
                        product.Parent.IsAvailable = false;
                }

                if (order.UsedWalletAmount > 0)
                {
                    order.User.WalletAmount -= order.UsedWalletAmount.Value;
                    database.Set<UserWalletHistory>().Add(new UserWalletHistory
                    {
                        UserId = order.UserId, OrderId = order.Id, Amount = order.UsedWalletAmount.Value,
                        Status = "کاهش", CreationDate = DateTime.Now, IsActive = true
                    });
                }
                database.SaveChanges();
                transaction.Commit();
                return new CallBackViewModel
                {
                    Order = order, OrderCode = order.Id.ToString(), OrderDetails = details,
                    IsSuccess = true, RefrenceId = reference
                };
            }
        }

        [Route("callback/zp")]
        public ActionResult Callback(string authority, string status)
        {
            String Status = status;
            CallBackViewModel callBack = new CallBackViewModel();
            ZarinPalHelper zarinPal = new ZarinPalHelper();
            if (Status != "OK")
            {
                callBack.IsSuccess = false;
                callBack.RefrenceId = "414";
                Order order = GetOrderByAuthority(authority);
                if (order != null)
                {
                    callBack.Order = order;
                    callBack.OrderDetails = _service._orderDetail.GetActiveEntites(c => c.OrderId == order.Id && c.IsDeleted == false).ToList();
                }
            }

            else
            {
                try
                {
                    var zarinpal = ZarinPal.ZarinPal.Get();
                    zarinpal.DisableSandboxMode();
                    String Authority = authority;
                    long Amount = GetAmountByAuthority(Authority);

                    var verificationRequest = new ZarinPal.PaymentVerification(MerchantId, Amount, Authority);
                    var verificationResponse = zarinpal.InvokePaymentVerification(verificationRequest);
                    if (verificationResponse.Status == 100 || verificationResponse.Status == 101)
                    {
                        Order order = GetOrderByAuthority(authority);
                        if (order != null)
                        {
                            if (!order.IsPaid)
                            {
                                UpdateOrder(order.Id, verificationResponse.RefID);
                                NotifyAdminsOfPurchase(order.Id.ToString());

                                callBack.Order = order;
                                callBack.IsSuccess = true;
                                callBack.OrderCode = order.Id.ToString();
                                callBack.RefrenceId = verificationResponse.RefID;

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
                            callBack.RefrenceId = "سفارش پیدا نشد";
                        }
                    }
                    else
                    {
                        callBack.IsSuccess = false;
                        callBack.RefrenceId = verificationResponse.Status.ToString();
                    }
                }
                catch (Exception e)
                {
                    callBack.IsSuccess = false;
                    callBack.RefrenceId = "خطا سیستمی. لطفا با پشتیبانی سایت تماس بگیرید";
                }
            }

            return View(callBack);
        }
        //[Route("callback/{isSuccess}")]
        //public ActionResult CallBack(string isSuccess)
        //{
        //    HomeViewModel result = new HomeViewModel()
        //    {
        //        MainSlider = _service._sliderItem.GetActiveEntites(c => c.SliderType == SliderType.MainSlider).OrderBy(c => c.Priority).ToList(),
        //        SecondSlider = _service._sliderItem.GetActiveEntites(c => c.SliderType == SliderType.Second).OrderBy(c => c.Priority).ToList(),
        //        ThirdSlider = _service._sliderItem.GetActiveEntites(c => c.SliderType == SliderType.Third).OrderBy(c => c.Priority).ToList(),
        //        ProductsRow1 = _service._productTag
        //            .GetActiveEntites(pt => pt.TagId == 1)
        //            .Select(pt => pt.Product)
        //            .ToList(),
        //        ProductsRow2 = _service._productTag
        //            .GetActiveEntites(pt => pt.TagId == 2)
        //            .Select(pt => pt.Product)
        //            .ToList(),
        //        ProductsRow3 = _service._productTag
        //            .GetActiveEntites(pt => pt.TagId == 3)
        //            .Select(pt => pt.Product)
        //            .ToList(),
        //        Brands = _service._brand.GetActiveEntites(c => c.IsInHome).Take(10).ToList()
        //    };
        //    if (isSuccess == "true")
        //        ViewBag.Success = true;
        //    else
        //        ViewBag.Success = false;
        //    return View(result);
        //}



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

        [NonAction]
        public void UpdateOrder(long orderId, string refId)
        {
            Order order = _service._order.GetById(orderId);
            SetPaid(order, refId);
            _service._order.Update(order);
        }

        private static void SetPaid(Order order, string refId)
        {
            order.IsPaid = true;
            order.PaymentDate = DateTime.Now;
            order.SaleReferenceId = refId;
            order.OrderStatus = OrderStatus.InProgress;
            order.LastModifiedDate = DateTime.Now;
            order.PaymentAmount = order.TotalAmount;
        }
        public void RemoveCookie(string name)
        {
            if (Request.Cookies[name] != null)
            {
                Response.Cookies[name].Expires = DateTime.Now.AddDays(-1);
            }
        }


        public ActionResult UpdateInvoice(bool immediateDelivery , bool isUseWalletCheckbox)
        {
            CheckoutViewModel cart = new CheckoutViewModel();
            List<ProductInCart> productInCarts = GetProductInBasketByCoockie();
            decimal? subTotal = GetSubtotal(productInCarts);
            cart.SubTotal = subTotal.Value.ToString("n0") + " تومان";
            var discountId = GetDiscountId();
            decimal discountAmount = 0;
            if (discountId != null && discountId > 0)
            {
                var discount = _service._discountcode.GetById(discountId.Value);
                if (discount != null && discount.Code != "paybeauty9")
                {
                    if (subTotal <= discount.MaxAmount)
                        discountAmount = (decimal)((subTotal * discount.Amount) / 100);
                    else
                        discountAmount = (decimal)((discount.MaxAmount * discount.Amount) / 100);

                    if (discountAmount % 1000 != 0)
                    {
                        discountAmount = Math.Ceiling(discountAmount / 1000) * 1000;
                    }
                }
                else
                {
                    discountAmount = 250000;
                }
            }
            cart.DiscountAmount = discountAmount.ToString("n0") + " تومان";
            //ShipmentCalculator
            decimal remailToFreeShipmentAmount = GetRemainAmountForFreeShipment(subTotal - discountAmount);
            cart.RemailToFreeShipmentAmount = remailToFreeShipmentAmount;
            decimal shipmentAmount = 0;
            if (remailToFreeShipmentAmount != 0)
            {
                if (immediateDelivery == false)
                {
                    shipmentAmount = Convert.ToDecimal(_service._settingValue
                        .GetActiveEntites(c => c.Key == "shipment-amount")
                        .FirstOrDefault()?.Value);
                }
                else
                    shipmentAmount = 0;
            }
            else
                shipmentAmount = 0;
            decimal walletAmount = 0;
            var user = GetCurrentUser();
            if(user != null && isUseWalletCheckbox == true && user.WalletAmount.HasValue)
            {
                walletAmount = user.WalletAmount.Value;
            }

            decimal? total = (subTotal + shipmentAmount) - discountAmount - walletAmount;
            if (total < 0)
                total = 0;
            cart.ShipmentAmount = shipmentAmount.ToString("n0") + " تومان";
            cart.Total = total.Value.ToString("n0") + " تومان";
            cart.WalletAmount = walletAmount.ToString("n0") + " تومان";
            var newInvoice = new
            {
                SubTotal = cart.SubTotal,
                DiscountAmount = cart.DiscountAmount,
                Total = cart.Total,
                ShipmentAmount = cart.ShipmentAmount,
                WalletAmount = cart.WalletAmount
            };

            return Json(newInvoice, JsonRequestBehavior.AllowGet);
        }

        private void DeleteBasketCookie(string cookieName)
        {
            if (Request.Cookies[cookieName] != null)
            {
                var cookie = new HttpCookie(cookieName)
                {
                    Expires = DateTime.Now.AddDays(-1)
                };
                Response.Cookies.Add(cookie);
            }
        }
    }
}
