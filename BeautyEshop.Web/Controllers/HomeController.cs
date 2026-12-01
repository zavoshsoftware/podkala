using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls.Expressions;
using BeautyEshop.Models.Entities.Cost;
using BeautyEshop.Models.Entities.Product;
using BeautyEshop.Web.Helpers;
using BeautyEshop.Web.ViewModels;
using BeautyEshop.Web.ViewModels.Home;
using BeautyEshop.Web.ViewModels.Product;
using BeautyEshop.Web.ViewModels.Search;
using Core.Enums;
using Helpers;

namespace BeautyEshop.Web.Controllers
{
    public class HomeController : BaseController
    {
        public HomeController(ServiceCollections service) : base(service)
        {
        }
        public ActionResult Index()
        {
            //SendSms sms = new SendSms();
            //SendSms.SendCommonSms("09124806404","رمز یکبار مصرف شما: 12345");
            //return Redirect("/MessagePanelLogin");
            HomeViewModel result = new HomeViewModel()
            {

                MainSlider = _service._sliderItem.GetActiveEntites(c => c.SliderType == SliderType.MainSlider).OrderBy(c => c.Priority).ToList(),
                SecondSlider = _service._sliderItem.GetActiveEntites(c => c.SliderType == SliderType.Second).OrderBy(c => c.Priority).ToList(),
                ThirdSlider = _service._sliderItem.GetActiveEntites(c => c.SliderType == SliderType.Third).OrderBy(c => c.Priority).ToList(),
                // قبلاً GetActiveEntites روی ProductTag اول کل نتیجه رو توی حافظه می‌آورد
                // و بعد .Select(pt => pt.Product) روی همون لیست حافظه‌ای اجرا می‌شد - یعنی
                // برای هر ردیف یه لازی‌لود جدا به دیتابیس. الان Product/Brand/رنگ‌ها با
                // Include یکجا میان (رفع N+1 که توی View هم برای هر محصول تکرار می‌شد)،
                // و سقف Take(15) هم اضافه شده تا اگه یه تگ محصولات خیلی زیادی داشت، همه‌شون
                // بی‌جهت لود نشن
                ProductsRow1 = _service._productTag
                    .GetActiveEntites(pt => pt.TagId == 1, new List<string> { "Product", "Product.Brand", "Product.Products" })
                    .Select(pt => pt.Product)
                    .Take(15)
                    .ToList(),
                ProductsRow2 = _service._productTag
                    .GetActiveEntites(pt => pt.TagId == 2, new List<string> { "Product", "Product.Brand", "Product.Products" })
                    .Select(pt => pt.Product)
                    .Take(15)
                    .ToList(),
                ProductsRow3 = _service._productTag
                    .GetActiveEntites(pt => pt.TagId == 3, new List<string> { "Product", "Product.Brand", "Product.Products" })
                    .Select(pt => pt.Product)
                    .Take(15)
                    .ToList(),
                Brands = _service._brand.GetActiveEntites(c => c.IsInHome).Take(10).ToList(),
                Blogs = _service._blog.GetActiveEntites().OrderByDescending(b=>b.CreationDate).Take(3).ToList()
            };
            var userAgent = Request.UserAgent.ToLower();
            if (userAgent.Contains("mobile") || userAgent.Contains("android") || userAgent.Contains("iphone"))
            {
                ViewBag.IsMobile = true;
            }
            else
            {
                ViewBag.IsMobile = false;
            }
            ViewBag.HomePage = true;
            return View(result);
        }

        // لینک کوتاه مخصوص پیامک مشتریان دیجی‌پی: /dp
        // فلگ دسترسی به درگاه را برای ادامه مسیر خرید نگه می‌دارد و سپس به خانه می‌رود.
        [HttpGet]
        [Route("dp")]
        public ActionResult DigipaySmsEntry()
        {
            MarkAsDigipayReferral();
            return RedirectToAction("SaleList", "Products");
        }

        public List<Product> GetProductsByTag(long tagId)
        {
            List<Product> result = new List<Product>();

            var productTags = _service._productTag.GetActiveEntites(c => c.TagId == tagId).ToList();

            foreach (var productTag in productTags)
            {
                result.Add(productTag.Product);
            }

            return result;
        }
        public ActionResult ProductList()
        {
            HomeViewModel result = new HomeViewModel();
            return View(result);
        }
        public ActionResult BrandList()
        {
            HomeViewModel result = new HomeViewModel();
            return View(result);
        }
        public ActionResult Checkout()
        {
            HomeViewModel result = new HomeViewModel();
            return View(result);
        }
        public ActionResult Login()
        {
            HomeViewModel result = new HomeViewModel();
            return View(result);
        }
        public ActionResult Register()
        {
            HomeViewModel result = new HomeViewModel();
            return View(result);
        }
        public ActionResult PageNotFound()
        {
            _BaseViewModel _BaseViewModel = new _BaseViewModel();
            Response.StatusCode = 404;
            return View("PageNotFound", _BaseViewModel);
        }
        [Route("Maintenance")]
        public ActionResult Maintenance()
        {
            return View();
        }



        [HttpPost]
        public JsonResult LiveSearch(string searchParam , int totalCount)
        {
            try
            {
                var searchResults = new List<LiveSearchViewModel>();
                // Searching products
                var products = _service._product
                    .GetActiveEntites(p => p.ParentId == null &&
                    (p.Title.Contains(searchParam) || p.TitleEn.Contains(searchParam)))
                    .Take(totalCount)
                    .Select(p => new LiveSearchItemViewModel
                    {
                        Title = p.Title,
                        ImageUrl = p.ImageUrl,
                        Url = $"/product/{p.UrlParam}"
                    }).ToList();

                if (products.Any())
                {
                    searchResults.Add(new LiveSearchViewModel
                    {
                        SearchType = SearchResultType.Product,
                        SearchItems = products
                    });
                }

                // Searching brands
                var brands = _service._brand
                    .GetActiveEntites(b => b.Title.Contains(searchParam)
                    || b.TitleEn.Contains(searchParam)).Take(totalCount)
                    .Select(b => new LiveSearchItemViewModel
                    {
                        Title = b.Title,
                        ImageUrl = b.ImageUrl,
                        Url = $"/brand/{b.UrlParam}"
                    }).ToList();

                if (brands.Any())
                {
                    searchResults.Add(new LiveSearchViewModel
                    {
                        SearchType = SearchResultType.Brand, // Setting the search type for brands
                        SearchItems = brands
                    });
                }

                // Searching product groups
                var productGroups = _service._productGroup
                    .GetActiveEntites(g => g.Title.Contains(searchParam)).Take(totalCount)
                    .Select(g =>
                    {
                        string url;
                        if (g.ParentId == null)
                        {
                            url = $"/category/{g.UrlParam}";
                        }
                        else if (g.Parent.ParentId == null)
                        {
                            url = $"/category/{g.Parent.UrlParam}/{g.UrlParam}";
                        }
                        else
                        {
                            url = $"/category/{g.Parent.Parent.UrlParam}/{g.Parent.UrlParam}/{g.UrlParam}";
                        }

                        return new LiveSearchItemViewModel
                        {
                            Title = g.Title,
                            ImageUrl = null,
                            Url = url
                        };
                    }).ToList();

                if (productGroups.Any())
                {
                    searchResults.Add(new LiveSearchViewModel
                    {
                        SearchType = SearchResultType.ProductGroup, // Setting the search type for product groups
                        SearchItems = productGroups
                    });
                }

                return Json(searchResults, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }
        [HttpGet]
        [Route("wholesale")]
        public ActionResult Wholesale()
        {
            return View();
        }

        [Route("contactus")]
        public ActionResult ContactUs()
        {
            // ویو این صفحه به هیچ‌کدوم از فیلدهای HomeViewModel (اسلایدرها، ردیف‌های
            // محصول، برندها، بلاگ‌ها) دست نمی‌زنه؛ قبلاً برای هیچ، ۸+ کوئری به دیتابیس
            // زده می‌شد (که سه‌تاش هم N+1 داشتن)
            HomeViewModel result = new HomeViewModel();
            var userAgent = Request.UserAgent.ToLower();
            if (userAgent.Contains("mobile") || userAgent.Contains("android") || userAgent.Contains("iphone"))
            {
                ViewBag.IsMobile = true;
            }
            else
            {
                ViewBag.IsMobile = false;
            }
            ViewBag.HomePage = true;
            return View(result);
        }

        [Route("aboutus")]
        public ActionResult AboutUs()
        {
            // ویو این صفحه به هیچ‌کدوم از فیلدهای HomeViewModel (اسلایدرها، ردیف‌های
            // محصول، برندها، بلاگ‌ها) دست نمی‌زنه؛ قبلاً برای هیچ، ۸+ کوئری به دیتابیس
            // زده می‌شد (که سه‌تاش هم N+1 داشتن)
            HomeViewModel result = new HomeViewModel();
            var userAgent = Request.UserAgent.ToLower();
            if (userAgent.Contains("mobile") || userAgent.Contains("android") || userAgent.Contains("iphone"))
            {
                ViewBag.IsMobile = true;
            }
            else
            {
                ViewBag.IsMobile = false;
            }
            ViewBag.HomePage = true;
            return View(result);
        }

        [Route("faq")]
        public ActionResult Faq()
        {
            // ویو این صفحه به هیچ‌کدوم از فیلدهای HomeViewModel (اسلایدرها، ردیف‌های
            // محصول، برندها، بلاگ‌ها) دست نمی‌زنه؛ قبلاً برای هیچ، ۸+ کوئری به دیتابیس
            // زده می‌شد (که سه‌تاش هم N+1 داشتن)
            HomeViewModel result = new HomeViewModel();
            var userAgent = Request.UserAgent.ToLower();
            if (userAgent.Contains("mobile") || userAgent.Contains("android") || userAgent.Contains("iphone"))
            {
                ViewBag.IsMobile = true;
            }
            else
            {
                ViewBag.IsMobile = false;
            }
            ViewBag.HomePage = true;
            return View(result);
        }
        [Route("bahman403")]
        public ActionResult Bahman403Landing()
        {
            var products = _service._product.GetActiveEntites(p=>p.IsAvailable && p.Quantity > 0
            &&p.IsInPromotion&&p.DiscountPercent!=null
            &&p.ParentId==null&&p.UrlParam!=null).OrderByDescending(p=>p.DiscountPercent).Take(12).ToList();
            LandingViewModel landingViewModel = new LandingViewModel();
            landingViewModel.Products = products;
            var userAgent = Request.UserAgent.ToLower();
            if (userAgent.Contains("mobile") || userAgent.Contains("android") || userAgent.Contains("iphone"))
            {
                ViewBag.IsMobile = true;
            }
            else
            {
                ViewBag.IsMobile = false;
            }
            return View(landingViewModel);
        }


        public void UpdateTap30Orders()
        {
            var orders = _service._order.GetActiveEntites(c => c.OrderType == OrderType.TapsiShop).ToList();

            foreach (var order in orders)
            {
                order.TotalAmount = order.SubAmount.Value;
                order.PaymentAmount = order.SubAmount;
                order.DiscountAmount = 0;
                order.DiscountCodeId = null;

                _service._order.Update(order);

                Cost cost = new Cost()
                {
                    Amount = (decimal)order.TotalAmount / 10,
                    CreationDate = DateTime.Now,
                    CostDate = DateTime.Now,
                    CostTypeId = 2,
                    IsActive = true,
                    IsDeleted = false,
                    Title = "کارمزد تپسی",
                    OrderId = order.Id
                };

                _service._cost.Add(cost);

                cost = new Cost()
                {
                    Amount = 20000,
                    CreationDate = DateTime.Now,
                    CostDate = DateTime.Now,
                    CostTypeId = 1,
                    IsActive = true,
                    IsDeleted = false,
                    Title = "هزینه ارسال سفارش " + order.Id,
                    OrderId = order.Id
                };

                _service._cost.Add(cost);
            }
        }

        public ActionResult TestHLS()
        {
            return View();
        }
        public ActionResult TestDigipay()
        {
            if (User.Identity.IsAuthenticated)
            {
                var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                string role = identity.FindFirst(System.Security.Claims.ClaimTypes.Role).Value;
                string id = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                long userId = Int64.Parse(id);
               // User user = _service._user.GetById(userId);

               ViewBag.authId = id;
            }
             if (GetUserCookie() != null)
            {
                //  User user = _service._user.GetById(Convert.ToInt64(GetUserCookie()));

                ViewBag.coockie = GetUserCookie();
            }
            return View();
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
    }
}
