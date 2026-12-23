using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls.Expressions;
using BeautyEshop.Models.Entities.Content;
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
            var products = _service._product.GetActiveEntites(p => p.ParentId == null,
                new List<string> { "Brand" });
            var popular = products
                .Where(p => p.IsHomeBestSellerAll || p.IsHomeBestSellerInstallment || p.IsHomeBestSellerNew)
                .OrderByDescending(p => p.Order).ThenByDescending(p => p.CreationDate)
                .ToList();

            var featuredGroup = _service._productGroup.GetActiveEntites(group => group.IsInHome,
                    new List<string> { "Parent.Parent" })
                .OrderBy(group => group.Order).ThenBy(group => group.Id)
                .AsEnumerable().FirstOrDefault(BaseViewModelHelper.HasCategoryUrl);
            var featuredProducts = new List<Product>();
            if (featuredGroup != null)
            {
                var groupId = featuredGroup.Id;
                var allGroups = _service._productGroup.GetActiveEntites(g => true, false)
                    .Select(g => new { g.Id, g.ParentId }).ToList();
                var groupIds = new HashSet<long> { groupId };
                for (var level = 0; level < 2; level++)
                {
                    var parents = groupIds.ToList();
                    foreach (var child in allGroups.Where(g => g.ParentId.HasValue && parents.Contains(g.ParentId.Value)))
                        groupIds.Add(child.Id);
                }
                var groupIdList = groupIds.Cast<long?>().ToList();
                featuredProducts = products.Where(product => groupIdList.Contains(product.ProductGroupId))
                    .OrderByDescending(product => product.IsAvailable).ThenByDescending(product => product.Order)
                    .Take(15).ToList();
            }
            var homeBannerNames = new[]
            {
                "snappay-home-banner", "easy-choice-home-banner"
            };
            var homeBanners = _service._textItem.GetActiveEntites(item => homeBannerNames.Contains(item.Name))
                .OrderBy(item => item.Priority).ThenBy(item => item.Id)
                .GroupBy(item => item.Name, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(group => group.Key, group => group.First(), StringComparer.OrdinalIgnoreCase);

            var mainSliderItems = _service._sliderItem
                .GetActiveEntites(item => item.SliderType == SliderType.MainSlider)
                .AsEnumerable()
                .OrderBy(item => int.TryParse(item.Priority, out var p) ? p : int.MaxValue)
                .ThenBy(item => item.Id)
                .ToList();

            var topSideSliderItem = _service._sliderItem
                .GetActiveEntites(item => item.SliderType == SliderType.Second)
                .AsEnumerable()
                .Where(item => !string.IsNullOrWhiteSpace(item.ImageUrl))
                .OrderBy(item => int.TryParse(item.Priority, out var p) ? p : int.MaxValue)
                .ThenBy(item => item.Id)
                .FirstOrDefault();

            var bottomSideSliderItem = _service._sliderItem
                .GetActiveEntites(item => item.SliderType == SliderType.Third)
                .AsEnumerable()
                .Where(item => !string.IsNullOrWhiteSpace(item.ImageUrl))
                .OrderBy(item => int.TryParse(item.Priority, out var p) ? p : int.MaxValue)
                .ThenBy(item => item.Id)
                .FirstOrDefault();

            var result = new HomeViewModel
            {
                TopSideSliderItem = topSideSliderItem,
                BottomSideSliderItem = bottomSideSliderItem,
                MainSliderItems = mainSliderItems,
                HomeBanners = homeBanners,
                ProductsRow1 = popular,
                ProductsRow2 = featuredProducts,
                FeaturedProductGroup = featuredGroup,
                Brands = _service._brand.GetActiveEntites(c => c.IsInHome, new List<string>()).OrderBy(c => c.Id).Take(6).ToList(),
                Blogs = _service._blog.GetActiveEntites(c => true, new List<string>())
                    .OrderByDescending(b => b.CreationDate).Take(4).ToList()
            };
            // منوی هدر باید همه برندها را نشان بدهد، نه فقط برندهای انتخاب‌شده برای صفحه اصلی
            ViewBag.HomeBrands = _service._brand.GetActiveEntites().OrderBy(b => b.Id).ToList();
            ViewBag.HomePage = true;
            ViewBag.InstallmentEnabled = IsInstallmentEnabled();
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



        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        public JsonResult LiveSearch(string searchParam , int totalCount)
        {
            try
            {
                var searchResults = new List<LiveSearchViewModel>();
                searchParam = searchParam?.Trim();
                if (string.IsNullOrEmpty(searchParam))
                    return Json(searchResults, JsonRequestBehavior.AllowGet);
                totalCount = Math.Max(1, Math.Min(10, totalCount));
                // Searching products
                var products = _service._product
                    .GetActiveEntites(p => p.ParentId == null &&
                        (p.Title.Contains(searchParam) || p.TitleEn.Contains(searchParam)
                            || p.Brand.Title.Contains(searchParam) || p.Brand.TitleEn.Contains(searchParam))
                        && p.UrlParam != null && p.UrlParam.Trim() != "", new List<string> { "ProductGroup" })
                    .OrderByDescending(p => p.IsAvailable).ThenByDescending(p => p.Order).ThenBy(p => p.Id)
                    .Take(totalCount).ToList()
                    .Select(p => new LiveSearchItemViewModel
                    {
                        Title = p.Title,
                        ImageUrl = string.IsNullOrWhiteSpace(p.ImageUrl) ? null : Url.Content(p.ImageUrl.Replace('\\', '/')),
                        Url = Url.Content("~" + BaseViewModelHelper.GetProductUrl(p))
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
                    .GetActiveEntites(b => (b.Title.Contains(searchParam) || b.TitleEn.Contains(searchParam))
                        && b.UrlParam != null && b.UrlParam.Trim() != "", new List<string>())
                    .OrderBy(b => b.Title).ThenBy(b => b.Id).Take(totalCount).ToList()
                    .Select(b => new LiveSearchItemViewModel
                    {
                        Title = b.Title,
                        ImageUrl = b.ImageUrl,
                        Url = Url.Action("ListByBrand", "Products", new { urlParam = b.UrlParam })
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
                    .GetActiveEntites(g => g.Title.Contains(searchParam), new List<string> { "Parent.Parent" })
                    .OrderBy(g => g.Order).ThenBy(g => g.Id).AsEnumerable()
                    .Where(BaseViewModelHelper.HasCategoryUrl).Take(totalCount)
                    .Select(g => new LiveSearchItemViewModel
                    {
                        Title = g.Title,
                        Url = Url.Content("~" + BaseViewModelHelper.GetProductCategoryUrl(g))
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
            catch (Exception)
            {
                Response.StatusCode = 500;
                return Json(new { error = "Search failed." }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpGet]
        [Route("wholesale")]
        public ActionResult Wholesale()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("newsletter")]
        public JsonResult SubscribeNewsletter(string phoneNumber)
        {
            return SaveStorefrontRequest(phoneNumber, null, false);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("wholesale/request")]
        public JsonResult SubmitWholesaleRequest(string fullName, string phoneNumber)
        {
            fullName = fullName?.Trim();
            if (string.IsNullOrWhiteSpace(fullName) || fullName.Length > 100)
                return Json(new { success = false, message = "نام و نام خانوادگی را وارد کنید." });

            return SaveStorefrontRequest(phoneNumber, fullName, true);
        }

        private JsonResult SaveStorefrontRequest(string phoneNumber, string fullName, bool isWholesale)
        {
            phoneNumber = Regex.Replace(phoneNumber ?? "", @"\s+", "");
            for (int digit = 0; digit < 10; digit++)
                phoneNumber = phoneNumber.Replace((char)('۰' + digit), (char)('0' + digit))
                    .Replace((char)('٠' + digit), (char)('0' + digit));

            if (!Regex.IsMatch(phoneNumber, @"^09[0-9]{9}$"))
                return Json(new { success = false, message = "شماره موبایل معتبر وارد کنید." });

            var requests = _service._storefrontRequest;
            if (!requests.Any(item => item.PhoneNumber == phoneNumber && item.IsWholesale == isWholesale))
            {
                var result = requests.Add(new StorefrontRequest
                {
                    FullName = fullName,
                    PhoneNumber = phoneNumber,
                    IsWholesale = isWholesale,
                    IsActive = true
                });
                if (!result.Success && !requests.Any(item => item.PhoneNumber == phoneNumber && item.IsWholesale == isWholesale))
                    return Json(new { success = false, message = "ثبت انجام نشد. دوباره تلاش کنید." });
            }

            return Json(new
            {
                success = true,
                message = isWholesale ? "درخواست همکاری شما ثبت شد." : "عضویت شما در خبرنامه ثبت شد."
            });
        }

        [Route("contactus")]
        public ActionResult ContactUs()
        {
            // ویو این صفحه به هیچ‌کدوم از فیلدهای HomeViewModel (اسلایدرها، ردیف‌های
            // محصول، برندها، بلاگ‌ها) دست نمی‌زنه؛ قبلاً برای هیچ، ۸+ کوئری به دیتابیس
            // زده می‌شد (که سه‌تاش هم N+1 داشتن)
            HomeViewModel result = new HomeViewModel();
            var userAgent = (Request.UserAgent ?? "").ToLowerInvariant();
            if (userAgent.Contains("mobile") || userAgent.Contains("android") || userAgent.Contains("iphone"))
            {
                ViewBag.IsMobile = true;
            }
            else
            {
                ViewBag.IsMobile = false;
            }
            ViewBag.HomePage = true;
            ViewBag.InstallmentEnabled = IsInstallmentEnabled();
            return View(result);
        }

        [Route("aboutus")]
        public ActionResult AboutUs()
        {
            // ویو این صفحه به هیچ‌کدوم از فیلدهای HomeViewModel (اسلایدرها، ردیف‌های
            // محصول، برندها، بلاگ‌ها) دست نمی‌زنه؛ قبلاً برای هیچ، ۸+ کوئری به دیتابیس
            // زده می‌شد (که سه‌تاش هم N+1 داشتن)
            HomeViewModel result = new HomeViewModel();
            var userAgent = (Request.UserAgent ?? "").ToLowerInvariant();
            if (userAgent.Contains("mobile") || userAgent.Contains("android") || userAgent.Contains("iphone"))
            {
                ViewBag.IsMobile = true;
            }
            else
            {
                ViewBag.IsMobile = false;
            }
            ViewBag.HomePage = true;
            ViewBag.InstallmentEnabled = IsInstallmentEnabled();
            return View(result);
        }

        [Route("faq")]
        public ActionResult Faq()
        {
            // ویو این صفحه به هیچ‌کدوم از فیلدهای HomeViewModel (اسلایدرها، ردیف‌های
            // محصول، برندها، بلاگ‌ها) دست نمی‌زنه؛ قبلاً برای هیچ، ۸+ کوئری به دیتابیس
            // زده می‌شد (که سه‌تاش هم N+1 داشتن)
            HomeViewModel result = new HomeViewModel();
            var userAgent = (Request.UserAgent ?? "").ToLowerInvariant();
            if (userAgent.Contains("mobile") || userAgent.Contains("android") || userAgent.Contains("iphone"))
            {
                ViewBag.IsMobile = true;
            }
            else
            {
                ViewBag.IsMobile = false;
            }
            ViewBag.HomePage = true;
            ViewBag.InstallmentEnabled = IsInstallmentEnabled();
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
            var userAgent = (Request.UserAgent ?? "").ToLowerInvariant();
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
