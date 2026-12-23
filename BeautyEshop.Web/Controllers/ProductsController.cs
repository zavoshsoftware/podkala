using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Http.Results;
using System.Web.Mvc;
using System.Web.Services.Description;
using System.Web.UI;
using BeautyEshop.Models.Entities.Product;
using BeautyEshop.Models.Entities.User;
using BeautyEshop.Web.Helpers;
using BeautyEshop.Web.ViewModels;
using BeautyEshop.Web.ViewModels.Product;
using Core.Enums;

namespace BeautyEshop.Web.Controllers
{
    public class ProductsController : BaseController
    {
        public ProductsController(ServiceCollections service) : base(service)
        {
        }

        private readonly int _productPagination = Convert.ToInt32(WebConfigurationManager.AppSettings["productPaginationSize"]);

        [Route("product")]
        public ActionResult List(string sort, int? pageId)
        {
            return View(BuildCatalog(_service._product.GetActiveEntites(p => p.ParentId == null,
                new List<string> { "Brand", "Products", "ProductGroup" }), sort, pageId));
        }

        // آدرس‌های قدیمی (category و category/parent/child) به product و product/child ریدایرکت دائم می‌شن
        [Route("category/{*path}")]
        public ActionResult LegacyCategory(string path)
        {
            var levels = (path ?? "").Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            if (levels.Length == 0)
                return RedirectToNewUrl("/product");
            if (levels.Length > 3)
                return HttpNotFound();

            var group = FindGroup(levels[levels.Length - 1]);
            return group == null ? (ActionResult)HttpNotFound()
                : RedirectToNewUrl(BaseViewModelHelper.GetProductCategoryUrl(group));
        }

        // product/{slug} صفحه‌ی دسته‌بندیه؛ اگه دسته‌ای پیدا نشد، آدرس قدیمی محصوله
        [Route("product/{urlParam}")]
        public ActionResult Category(string urlParam, string sort, int? pageId)
        {
            var group = FindGroup(urlParam);
            if (group == null)
                return Details(null, urlParam);

            // شامل محصولات خود دسته و همه‌ی زیر‌دسته‌ها، مستقل از سطح دسته
            var result = BuildCatalog(_service._productService.GetProductListLvl1(group.Id), sort, pageId);
            result.ProductGroup = group;
            ViewBag.Canonical = BaseViewModelHelper.GetProductCategoryUrl(group);
            ViewBag.Title = string.IsNullOrEmpty(group.TitleTag) ? group.Title + " | پادکالا" : group.TitleTag;
            ViewBag.Description = group.MetaDescriptionTag;
            return View("List", result);
        }

        private ProductGroup FindGroup(string slug)
        {
            return string.IsNullOrWhiteSpace(slug) ? null
                : _service._productGroup.GetActiveEntites(g => g.UrlParam == slug).OrderBy(g => g.Id).FirstOrDefault();
        }

        private ActionResult RedirectToNewUrl(string url)
        {
            return RedirectPermanent(Url.Content("~" + url) + Request.Url.Query);
        }

        [HttpGet]
        public ActionResult ListByGroup(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return RedirectToAction("List");

            var group = _service._productGroup.GetActiveEntites(g => g.Title == title
                || g.Title.Replace("‌", "") == title.Replace("‌", ""),
                new List<string> { "Parent", "Parent.Parent" }).FirstOrDefault();
            if (group == null)
                return RedirectToAction("ListBySearch", new { searchParam = title });
            return Redirect(Url.Content("~" + BaseViewModelHelper.GetProductCategoryUrl(group)));
        }


        [HttpGet]
        [Route("brand/{urlParam}")]
        public ActionResult ListByBrand(string urlParam, string sort, int? pageId)
        {
            var brand = _service._brand
                .GetActiveEntites(c => c.UrlParam == urlParam)
                .FirstOrDefault();

            if (brand == null)
                return HttpNotFound();

            var products = _service._product.GetActiveEntites(
                p => p.ParentId == null && p.BrandId == brand.Id,
                new List<string>
                {
            "Brand",
            "Products",
            "ProductGroup"
                });

            var result = BuildCatalog(products, sort, pageId);

            var heading = string.IsNullOrWhiteSpace(brand.Title)
                ? "محصولات برند"
                : brand.Title;

            ViewBag.Title = string.IsNullOrWhiteSpace(brand.TitleTag)
                ? heading + " | پادکالا"
                : brand.TitleTag;

            ViewBag.Description = string.IsNullOrWhiteSpace(brand.MetaDescriptionTag)
                ? "خرید " + heading + " از وب سایت پادکالا. قیمت انواع محصولات " + heading
                : brand.MetaDescriptionTag;

            ViewBag.Canonical = "/brand/" + brand.UrlParam;

            ViewBag.CatalogHeading = heading;

            ViewBag.IsBrandPage = true;
            ViewBag.CatalogBrandBody = brand.Body;
            ViewBag.CatalogBrandImage = brand.ImageUrl;

            return View("List", result);
        }



        [Route("tag/{id:long}")]
        public ActionResult ListByTag(long id, string sort, int? pageId)
        {
            Helpers.ProductHelper productHelper = new Helpers.ProductHelper();
            pageId = Math.Max(1, Math.Min(int.MaxValue / _productPagination, pageId ?? 1));
            ViewBag.PageId = pageId;
            ViewBag.CanonicalPage = pageId;
            ProductListByBrandViewModel result = new ProductListByBrandViewModel();
            List<_BreadcrumpViewModel> Breadcrump = new List<_BreadcrumpViewModel>();
            Brand oBrand = new Brand();



            var tag = _service._tag.GetById(id);
            if (tag == null || !tag.IsActive || tag.IsDeleted)
                return HttpNotFound();

            int breadcrumpIndex = 1;

            // قبلاً روی هر ProductTag یه لازی‌لود جدا برای item.Product می‌زد (N+1)، و بعدش
            // توی View هم Brand/رنگ‌ها جدا لازی‌لود می‌شدن. الان همه با یک کوئری میان.
            // (ترتیب OrderInSale قبلی بی‌اثر بود چون GetSortedProdutcs بی‌قید‌وشرط بعدش
            // صدا زده می‌شد و کل ترتیب رو عوض می‌کرد، پس همون‌جا حذف شده)
            var productTagsQuery = _service._productTag.GetActiveEntites(
                c => c.TagId == tag.Id && c.Product.IsActive && !c.Product.IsDeleted && c.Product.ParentId == null,
                new List<string> { "Product", "Product.Brand", "Product.Products" });

            int totalProductCount = productTagsQuery.Count();

            var productsQuery = _service._productService.GetSortedProductsQueryable(
                productTagsQuery.Select(pt => pt.Product), sort);

            int productInListCount = (int)(_productPagination);
            int skipProductCount = (int)(_productPagination * (pageId - 1));
            result.Products = productsQuery.Skip(skipProductCount).Take(productInListCount).ToList();
         //   result.brand = brand;
            result.SidebarBrands = _service._brand.GetActiveEntites(c => c.IsInSidebar).Take(10).ToList();
            result.SidebarProductGroups = _service._productGroup.GetActiveEntites(c => c.IsInSidebar).Take(10).ToList();

            result.PageItems = productHelper.GetPagination(totalProductCount, pageId);

            //if (string.IsNullOrEmpty(brand.TitleTag))
            //    ViewBag.Title = brand.Title + " | پادکالا";
            //else
            //    ViewBag.Title = brand.TitleTag;

            //if (string.IsNullOrEmpty(brand.MetaDescriptionTag))
            //    ViewBag.Description = "خرید " + brand.Title + " از وب سایت پادکالا. قیمت انواع محصولات " + brand.Title;
            //else
            //    ViewBag.Description = brand.MetaDescriptionTag;

            ViewBag.InstallmentEnabled = IsInstallmentEnabled();
            return View(result);
        }


        [HttpGet]
        [Route("product/{category}/{urlParam}")]
        public ActionResult Details(string category, string urlParam)
        {
            if (string.IsNullOrWhiteSpace(urlParam))
                return HttpNotFound();

            var product = _service._product.GetActiveEntites(
                p => p.UrlParam == urlParam && p.ParentId == null,
                new List<string> { "Brand", "ProductGroup" }).FirstOrDefault();
            if (product == null)
            {
                var legacy = category == null ? LegacyRedirects.FindByKeyword(System.Web.HttpContext.Current.Request, urlParam) : null;
                return legacy == null ? (ActionResult)HttpNotFound() : RedirectPermanent(legacy);
            }

            // آدرس قدیمی یا دسته‌ی اشتباه به آدرس اصلی محصول ریدایرکت می‌شه
            var groupSlug = product.ProductGroup?.UrlParam;
            if (!string.Equals(category ?? "", string.IsNullOrWhiteSpace(groupSlug) ? "" : groupSlug,
                    StringComparison.OrdinalIgnoreCase))
                return RedirectToNewUrl(BaseViewModelHelper.GetProductUrl(product));

            var children = _service._product.GetActiveEntites(p => p.ParentId == product.Id,
                new List<string> { "Color" })
                .OrderByDescending(variant => variant.IsAvailable && variant.Quantity > 0)
                .ThenByDescending(variant => variant.Quantity).ThenBy(variant => variant.Id).ToList();
            var userId = CurrentCustomerId();
            var result = new ProductDetailViewModel
            {
                Product = product,
                ChildProducts = children,
                ProductImages = GetProductImages(product, children),
                ProductSpecs = _service._productSpec.GetActiveEntites(p => p.ProductId == product.Id).ToList(),
                ProductComments = _service._productComment.GetActiveEntites(c => c.ProductId == product.Id)
                    .OrderByDescending(c => c.CreationDate).ToList(),
                RelatedProducts = _service._product.GetActiveEntites(
                    p => p.ParentId == null && p.ProductGroupId == product.ProductGroupId && p.Id != product.Id,
                    new List<string> { "Brand", "Products" })
                    .OrderByDescending(p => p.IsAvailable).ThenByDescending(p => p.Order).Take(10).ToList(),
                IsUserLikedProduct = userId.HasValue && _service._userProductLike.GetActiveEntites(
                    p => p.UserId == userId.Value && p.ProductId == product.Id).Any()
            };
            ViewBag.Description = product.SeoMetaDesc;
            ViewBag.Canonical = BaseViewModelHelper.GetProductUrl(product);
            ViewBag.InstallmentEnabled = IsInstallmentEnabled();
            return View("Details", result);
        }

        [HttpGet]
        [Route("search/{searchParam}")]
        [Route("Products/ListBySearch")]
        public ActionResult ListBySearch(string searchParam, string sort, int? pageId)
        {
            searchParam = searchParam?.Trim();
            if (string.IsNullOrEmpty(searchParam))
                return RedirectToAction("List");

            var products = _service._product.GetActiveEntites(
                p => p.ParentId == null && (p.Title.Contains(searchParam) || p.TitleEn.Contains(searchParam)
                    || p.Brand.Title.Contains(searchParam) || p.Brand.TitleEn.Contains(searchParam)),
                new List<string> { "Brand", "Products", "ProductGroup" });
            ViewBag.Title = "جستجو در پادکالا";
            ViewBag.CatalogHeading = searchParam;
            return View("List", BuildCatalog(products, sort, pageId));
        }

        private ProductListViewModel BuildCatalog(IQueryable<Product> products, string sort, int? pageId)
        {
            bool installment = IsInstallmentEnabled();
            ViewBag.InstallmentEnabled = installment;
            var query = Request.QueryString["query"]?.Trim();
            if (!string.IsNullOrEmpty(query))
                products = products.Where(p => p.Title.Contains(query) || p.TitleEn.Contains(query)
                    || p.Brand.Title.Contains(query) || p.Brand.TitleEn.Contains(query));
            if (long.TryParse(Request.QueryString["category"], out long groupId))
                products = products.Where(p => p.ProductGroupId == groupId || p.ProductGroup.ParentId == groupId
                    || p.ProductGroup.Parent.ParentId == groupId);
            if (Request.QueryString["available"] == "true")
                products = products.Where(p => p.IsAvailable && p.Quantity > 0);
            if (Request.QueryString["installment"] == "true" && !installment)
                products = products.Where(p => false);
            var price = products.Select(p => p.IsInPromotion ? p.DiscountAmount ?? p.Amount : p.Amount).Max() ?? 0;
            ViewBag.MaxCatalogPrice = Math.Max(9000000m, Math.Ceiling(price / 100000m) * 100000m);
            if (decimal.TryParse(Request.QueryString["price"], System.Globalization.NumberStyles.Number,
                    System.Globalization.CultureInfo.InvariantCulture, out decimal maxPrice) && maxPrice >= 0)
                products = products.Where(p => (p.IsInPromotion ? p.DiscountAmount ?? p.Amount : p.Amount) <= maxPrice);

            int total = products.Count();
            ViewBag.CatalogTotal = total;
            int lastPage = Math.Max(1, (int)Math.Ceiling(total / (double)_productPagination));
            int page = Math.Min(lastPage, Math.Max(1, pageId ?? 1));
            ViewBag.CanonicalPage = page;
            return new ProductListViewModel
            {
                Products = _service._productService.GetSortedProductsQueryable(products, sort)
                    .Skip((page - 1) * _productPagination).Take(_productPagination).ToList(),
                PageItems = new ProductHelper().GetPagination(total, page),
                SidebarProductGroups = _service._productGroup.GetActiveEntites(c => c.IsInSidebar).ToList()
            };
        }

        private long? CurrentCustomerId()
        {
            return User.Identity.IsAuthenticated && long.TryParse(User.Identity.Name, out long userId)
                ? (long?)userId : null;
        }

        public List<ProductImage> GetProductImages(Product product, List<Product> childProducts)
        {
            var activeImages = _service._productImage
                .GetActiveEntites(c => c.ProductId == product.Id)
                .ToList();

            // قبلاً product.Products (navigation) و بعد c.ProductImages برای هر رنگ جدا
            // لازی‌لود می‌شدن (N+1). الان از childProducts که قبلاً یک‌جا query شده استفاده
            // می‌کنیم و تصاویر همه‌ی رنگ‌ها رو با یک کوئری batched میاریم
            var childProductIds = childProducts.Select(c => c.Id).ToList();
            var childImages = childProductIds.Any()
                ? _service._productImage.GetActiveEntites(pi => childProductIds.Contains(pi.ProductId)).ToList()
                : new List<ProductImage>();

            return activeImages.Concat(childImages).ToList();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SubmitComment(string comment, string fullname, long productId, string phoneNumber)
        {
            fullname = fullname?.Trim();
            comment = comment?.Trim();
            phoneNumber = System.Text.RegularExpressions.Regex.Replace(phoneNumber ?? "", @"\s+", "");
            for (int digit = 0; digit < 10; digit++)
                phoneNumber = phoneNumber.Replace((char)('۰' + digit), (char)('0' + digit))
                    .Replace((char)('٠' + digit), (char)('0' + digit));

            if (string.IsNullOrWhiteSpace(fullname) || fullname.Length > 200 || comment == null
                || comment.Length < 10 || comment.Length > 4000
                || !System.Text.RegularExpressions.Regex.IsMatch(phoneNumber, @"^09[0-9]{9}$")
                || !_service._product.GetActiveEntites(p => p.Id == productId && p.ParentId == null).Any())
                return Json(new { success = false, message = "نام، شماره موبایل و متن دیدگاه را بررسی کنید." });

            var operation = _service._productComment.Add(new ProductComment
            {
                Name = fullname,
                Message = comment,
                ProductId = productId,
                PhoneNumber = phoneNumber,
                IsActive = false
            });
            return Json(new { success = operation.Success, message = operation.Success
                ? "دیدگاه ثبت شد و پس از تأیید نمایش داده می‌شود." : "ثبت دیدگاه انجام نشد." });
        }

        [HttpGet]
        public JsonResult FavoriteIds()
        {
            var userId = CurrentCustomerId();
            var ids = userId.HasValue
                ? _service._userProductLike.GetActiveEntites(p => p.UserId == userId.Value)
                    .Select(p => p.ProductId.ToString()).ToArray()
                : Array.Empty<string>();
            return Json(ids, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult LikeProduct(long productId, bool isLike)
        {
            var userId = CurrentCustomerId();
            if (!userId.HasValue)
                return Json("unAuthorized");

            if (!_service._product.GetActiveEntites(p => p.Id == productId && p.ParentId == null).Any())
                return Json("invalid");

            var existing = _service._userProductLike.GetActiveEntites(
                p => p.ProductId == productId && p.UserId == userId.Value).FirstOrDefault();
            if (isLike && existing == null)
                return Json(_service._userProductLike.Add(new UserProductLike
                {
                    IsActive = true, ProductId = productId, UserId = userId.Value
                }).Success ? "true" : "invalid");

            if (!isLike && existing != null)
                return Json(_service._userProductLike.Delete(existing).Success ? "true" : "invalid");

            return Json("true");
        }


        [Route("sale")]
        public ActionResult SaleList(int? pageId, string sort)
        {
            Helpers.ProductHelper productHelper = new Helpers.ProductHelper();
            pageId = Math.Max(1, Math.Min(int.MaxValue / _productPagination, pageId ?? 1));
            ViewBag.PageId = pageId;
            ViewBag.CanonicalPage = pageId;
            ProductListByBrandViewModel result = new ProductListByBrandViewModel();
            List<_BreadcrumpViewModel> Breadcrump = new List<_BreadcrumpViewModel>();

            // Brand/رنگ‌ها eager-load می‌شن (رفع N+1) و Skip/Take روی خودِ کوئری دیتابیس
            // اجرا می‌شه (نه بعد از لود کل محصولات فروش‌ویژه توی حافظه)
            var productsQuery = _service._product.GetActiveEntites(
                c => c.IsInPromotion == true && c.ParentId == null && c.IsAvailable && c.Quantity > 0,
                new List<string> { "Brand", "Products" });

            int totalProductCount = productsQuery.Count();

            productsQuery = !string.IsNullOrEmpty(sort)
                ? _service._productService.GetSortedProductsQueryable(productsQuery, sort)
                : productsQuery.OrderByDescending(c => c.OrderInSale).ThenByDescending(c => c.Order);

            int productInListCount = (int)(_productPagination);
            int skipProductCount = (int)(_productPagination * (pageId - 1));

            result.Products = productsQuery.Skip(skipProductCount).Take(productInListCount).ToList();
            //  result.brand = brand;
            result.SidebarBrands = _service._brand.GetActiveEntites(c => c.IsInSidebar).Take(10).ToList();
            result.SidebarProductGroups = _service._productGroup.GetActiveEntites(c => c.IsInSidebar).Take(10).ToList();

            result.PageItems = productHelper.GetPagination(totalProductCount, pageId);

            ViewBag.InstallmentEnabled = IsInstallmentEnabled();
            return View(result);
        }


        [Route("product-api/SubmitUnavailableForm")]
        [HttpPost]
        public ActionResult SubmitUnavailableForm(string mobile, long productId)
        {
            var existUnavailableForm = _service._unavailableProductForm.FirstOrDefault(uf => uf.PhoneNumber == mobile &&
            uf.ProductId == productId && uf.IsAnswered == false);
            if (existUnavailableForm == null)
            {
                UnavailableProductForm unavailableProductForm = new UnavailableProductForm();
                unavailableProductForm.PhoneNumber = mobile;
                unavailableProductForm.ProductId = productId;
                unavailableProductForm.IsAnswered = false;
                unavailableProductForm.IsActive = true;
                _service._unavailableProductForm.Add(unavailableProductForm);
                return Json("true");
            }
            return Json("existForm");
        }
    }
}
