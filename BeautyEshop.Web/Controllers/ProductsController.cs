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

        [Route("category/{*path}")]
        public ActionResult List(string path, string sort, int? pageId)
        {
            Helpers.ProductHelper productHelper = new Helpers.ProductHelper();
            if (pageId == null)
                pageId = 1;
            ViewBag.PageId = pageId;
            ProductListViewModel result = new ProductListViewModel();
            List<_BreadcrumpViewModel> Breadcrump = new List<_BreadcrumpViewModel>();
            // جدا کردن سطح‌های مختلف از مسیر URL
            var levels = path?.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries) ?? Array.Empty<string>();
            IQueryable<Product> products = null;
            ProductGroup productGroup = new ProductGroup();
            // تعداد سطوح قابل قبول بین 1 تا 3 است
            if (levels.Length < 1 || levels.Length > 3)
                return View(result);

            // دریافت گروه‌های محصول برای هر سطح - قبلاً با GetActiveEntites() کل جدول
            // ProductGroups لود می‌شد به حافظه و بعد توش فیلتر می‌شد؛ الان مستقیم یه WHERE
            // توی دیتابیس اجرا می‌شه
            var productGroups = levels
                .Select(urlParam => _service._productGroup
                    .FirstOrDefault(c => c.UrlParam == urlParam && c.IsActive))
                .ToList();





            int breadcrumpIndex = 1;
            foreach (var productGroupItem in productGroups)
            {

                if (productGroupItem == null)
                    return HttpNotFound();
                //return HttpNotFound();
                bool isLast = false;
                string url = "";
                switch (breadcrumpIndex)
                {
                    case 1:
                        //if (productGroupItem.ParentId != null)
                        //{
                        //    return RedirectPermanent(
                        //        $"/category/{productGroupItem.Parent.UrlParam}/{productGroupItem.UrlParam}");
                        //}
                        url = $"/category/{productGroupItem.UrlParam}";
                        break;
                    case 2:
                        //if (productGroupItem.Parent.ParentId != null)
                        //{
                        //    return RedirectPermanent(
                        //        $"/category/{productGroupItem.Parent.Parent.UrlParam}/{productGroupItem.Parent.UrlParam}/{productGroupItem.UrlParam}");
                        //}
                        url = $"/category/{productGroupItem.Parent.UrlParam}/{productGroupItem.UrlParam}";
                        break;
                    case 3:
                        url = $"/category/{productGroupItem.Parent.Parent.UrlParam}/{productGroupItem.Parent.UrlParam}/{productGroupItem.UrlParam}";
                        break;
                }

                if (breadcrumpIndex == productGroups.Count)
                    isLast = true;

                Breadcrump.Add(new _BreadcrumpViewModel()
                {
                    Id = productGroupItem.Id,
                    Title = productGroupItem.Title,
                    Url = url,
                    IsLast = isLast,
                    Priority = breadcrumpIndex
                });
                breadcrumpIndex++;
            }

            // بررسی معتبر بودن گروه‌های محصول
            if (productGroups.Any(g => g == null))
                return View(result);

            // بررسی رابطه پدر و فرزندی بین سطوح
            for (int i = 1; i < productGroups.Count; i++)
            {
                if (productGroups[i].ParentId != productGroups[i - 1].Id)
                    return HttpNotFound();


            }



            //string url = "/category/";

            // دریافت محصولات بر اساس سطح
            switch (levels.Length)
            {
                case 3:
                    products = _service._productService.GetProductListLvl3(productGroups[2].Id);
                    productGroup = productGroups[2];
                    break;
                case 2:
                    products = _service._productService.GetProductListLvl2(productGroups[1].Id);
                    productGroup = productGroups[1];
                    break;
                case 1:
                    products = _service._productService.GetProductListLvl1(productGroups[0].Id);
                    productGroup = productGroups[0];
                    break;
            }

            if (productGroup.ParentId != null)
            {
                if (levels.Length == 1)
                {
                    if (productGroup.Parent.ParentId != null)
                        return RedirectPermanent(
                            $"/category/{productGroup.Parent.Parent.UrlParam}/{productGroup.Parent.UrlParam}/{productGroup.UrlParam}");
                    else
                        return RedirectPermanent(
                            $"/category/{productGroup.Parent.UrlParam}/{productGroup.UrlParam}");
                }
            }


            // تعداد کل قبل از Sort/Skip/Take گرفته می‌شه (یه SELECT COUNT(*) ساده روی
            // دیتابیس)، چون بعد از Take دیگه تعداد واقعی محصولات دسته رو نشون نمی‌ده
            int totalProductCount = products.Count();

            products = _service._productService.GetSortedProductsQueryable(products, sort);
            int productInListCount = (int)(_productPagination);
            int skipProductCount = (int)(_productPagination * (pageId - 1));
            // Skip/Take روی خودِ IQueryable اجرا می‌شه، یعنی فقط همین صفحه از دیتابیس لود
            // می‌شه (نه کل محصولات دسته) و Brand/رنگ‌ها هم به لطف Include توی
            // GetProductListLvlX دیگه لازی‌لود جداگونه نمی‌خوان
            result.Products = products.Skip(skipProductCount).Take(productInListCount).ToList();
            result.ProductGroup = productGroup;
            result.Breadcrump = Breadcrump;
            result.SidebarBrands = _service._brand.GetActiveEntites(c => c.IsInSidebar).Take(10).ToList();
            result.SidebarProductGroups = _service._productGroup.GetActiveEntites(c => c.IsInSidebar).Take(10).ToList();

            result.PageItems = productHelper.GetPagination(totalProductCount, pageId);
            if (string.IsNullOrEmpty(productGroup.TitleTag))
                ViewBag.Title = productGroup.Title + " | ژین بیوتی";
            else
                ViewBag.Title = productGroup.TitleTag;

            if (string.IsNullOrEmpty(productGroup.MetaDescriptionTag))
                ViewBag.Description = "خرید " + productGroup.Title + " از وب سایت ژین بیوتی. قیمت انواع محصولات " + productGroup.Title;
            else
                ViewBag.Description = productGroup.MetaDescriptionTag;
            ViewBag.Canonical = $"https://zheenbeauty.com/category/{path}";
            if (result.Products.Any())
                ViewBag.ogImage = $"https://zheenbeauty.com{result.Products.FirstOrDefault().ImageUrl}";
            return View(result);
        }

        [Route("brand/{urlParam}")]
        public ActionResult ListByBrand(string urlParam, string sort, int? pageId)
        {
            Helpers.ProductHelper productHelper = new Helpers.ProductHelper();
            if (pageId == null)
                pageId = 1;
            ViewBag.PageId = pageId;
            ProductListByBrandViewModel result = new ProductListByBrandViewModel();
            List<_BreadcrumpViewModel> Breadcrump = new List<_BreadcrumpViewModel>();
            Brand oBrand = new Brand();



            var brand = _service._brand.GetActiveEntites(c => c.UrlParam == urlParam).FirstOrDefault();
            if (brand == null)
                return HttpNotFound();

            int breadcrumpIndex = 1;


            // Brand/رنگ‌ها eager-load می‌شن (رفع N+1) و Skip/Take روی خودِ کوئری دیتابیس
            // اجرا می‌شه (نه بعد از لود کل محصولات این برند توی حافظه)
            var productsQuery = _service._product.GetActiveEntites(
                c => c.BrandId == brand.Id && c.ParentId == null,
                new List<string> { "Brand", "Products" });

            int totalProductCount = productsQuery.Count();
            productsQuery = _service._productService.GetSortedProductsQueryable(productsQuery, sort);

            int productInListCount = (int)(_productPagination);
            int skipProductCount = (int)(_productPagination * (pageId - 1));
            result.Products = productsQuery.Skip(skipProductCount).Take(productInListCount).ToList();
            result.brand = brand;
            result.SidebarBrands = _service._brand.GetActiveEntites(c => c.IsInSidebar).Take(10).ToList();
            result.SidebarProductGroups = _service._productGroup.GetActiveEntites(c => c.IsInSidebar).Take(10).ToList();

            result.PageItems = productHelper.GetPagination(totalProductCount, pageId);

            if (string.IsNullOrEmpty(brand.TitleTag))
                ViewBag.Title = brand.Title + " | ژین بیوتی";
            else
                ViewBag.Title = brand.TitleTag;

            if (string.IsNullOrEmpty(brand.MetaDescriptionTag))
                ViewBag.Description = "خرید " + brand.Title + " از وب سایت ژین بیوتی. قیمت انواع محصولات " + brand.Title;
            else
                ViewBag.Description = brand.MetaDescriptionTag;

            return View(result);
        }


        [Route("tag/{id:long}")]
        public ActionResult ListByTag(long id, string sort, int? pageId)
        {
            Helpers.ProductHelper productHelper = new Helpers.ProductHelper();
            if (pageId == null)
                pageId = 1;
            ViewBag.PageId = pageId;
            ProductListByBrandViewModel result = new ProductListByBrandViewModel();
            List<_BreadcrumpViewModel> Breadcrump = new List<_BreadcrumpViewModel>();
            Brand oBrand = new Brand();



            var tag = _service._tag.GetById(id);
            if (tag == null)
                return HttpNotFound();

            int breadcrumpIndex = 1;

            // قبلاً روی هر ProductTag یه لازی‌لود جدا برای item.Product می‌زد (N+1)، و بعدش
            // توی View هم Brand/رنگ‌ها جدا لازی‌لود می‌شدن. الان همه با یک کوئری میان.
            // (ترتیب OrderInSale قبلی بی‌اثر بود چون GetSortedProdutcs بی‌قید‌وشرط بعدش
            // صدا زده می‌شد و کل ترتیب رو عوض می‌کرد، پس همون‌جا حذف شده)
            var productTagsQuery = _service._productTag.GetActiveEntites(
                c => c.TagId == tag.Id,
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
            //    ViewBag.Title = brand.Title + " | ژین بیوتی";
            //else
            //    ViewBag.Title = brand.TitleTag;

            //if (string.IsNullOrEmpty(brand.MetaDescriptionTag))
            //    ViewBag.Description = "خرید " + brand.Title + " از وب سایت ژین بیوتی. قیمت انواع محصولات " + brand.Title;
            //else
            //    ViewBag.Description = brand.MetaDescriptionTag;

            return View(result);
        }


        [Route("product/{urlParam}")]
        public ActionResult Details(string urlParam)
        {
            ProductDetailViewModel result = new ProductDetailViewModel();

            // Brand/ProductGroup و زنجیره‌ی دسته‌بندی (تا دو سطح بالاتر) یکجا eager-load
            // می‌شن تا پایین‌تر (توی breadcrumb و View) دیگه لازی‌لود جداگونه نخوان
            var product = _service._product.GetActiveEntites(
                c => c.UrlParam == urlParam,
                new List<string> { "Brand", "ProductGroup", "ProductGroup.Parent", "ProductGroup.Parent.Parent" })
                .FirstOrDefault();
            if (product == null)
            {
                //return new HttpNotFoundResult();
                return HttpNotFound();

            }
            //start user product visit log
            try
            {
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;

                    string name = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;

                    long userId = Int64.Parse(name);
                    var user = _service._user.GetById(userId);
                    if (user != null)
                    {
                        if (user.SecurityRole == SecurityRole.Customer)
                        {
                            UsersProductVisit usersProductVisit = new UsersProductVisit();
                            usersProductVisit.ProductId = product.Id;
                            usersProductVisit.UserId = userId;
                            usersProductVisit.Ip = Request.UserHostAddress;
                            _service._usersProductVisit.Add(usersProductVisit);
                        }
                    }
                }
                else
                {
                    UsersProductVisit usersProductVisit = new UsersProductVisit();
                    usersProductVisit.ProductId = product.Id;
                    usersProductVisit.UserId = null;
                    usersProductVisit.Ip = Request.UserHostAddress;
                    _service._usersProductVisit.Add(usersProductVisit);
                }
            }
            catch (Exception)
            {

            }
            //end user product visit log
            product.Visit = product.Visit + 1;
            _service._product.Update(product);

            List<_BreadcrumpViewModel> Breadcrump = new List<_BreadcrumpViewModel>();
            List<ProductGroup> productGroups = new List<ProductGroup>();
            ProductGroup parentProductGroup = new ProductGroup();
            ProductGroup grandParentProductGroup = new ProductGroup();
            // قبلاً اینجا دوباره از دیتابیس با UrlParam جستجو می‌شد، درحالی‌که خودِ
            // product.ProductGroup (که الان eager-load شده) دقیقاً همون entity رو داره.
            // همینطور parent/grandparent هم چون توی Include بالا اومدن، دیگه کوئری جدا نمی‌خوان
            var currentProductGroup = product.ProductGroup;
            productGroups.Add(currentProductGroup);
            if (currentProductGroup != null)
            {
                if (currentProductGroup.ParentId != null)
                {
                    parentProductGroup = currentProductGroup.Parent;
                    productGroups.Add(parentProductGroup);
                    if (parentProductGroup.ParentId != null)
                    {
                        grandParentProductGroup = parentProductGroup.Parent;
                        productGroups.Add(grandParentProductGroup);
                    }
                }
            }

            foreach (var productGroupItem in productGroups)
            {
                bool isLast = false;
                string url = "";
                int breadcrumpIndex = 0;
                if (productGroupItem.ParentId == null)
                    breadcrumpIndex = 1;
                else if (productGroupItem.Parent.ParentId == null)
                    breadcrumpIndex = 2;
                else
                    breadcrumpIndex = 3;
                switch (breadcrumpIndex)
                {
                    case 1:
                        url = $"/category/{productGroupItem.UrlParam}";
                        break;
                    case 2:
                        url = $"/category/{productGroupItem.Parent.UrlParam}/{productGroupItem.UrlParam}";
                        break;
                    case 3:
                        url = $"/category/{productGroupItem.Parent.Parent.UrlParam}/{productGroupItem.Parent.UrlParam}/{productGroupItem.UrlParam}";
                        break;
                }

                if (breadcrumpIndex == productGroups.Count)
                    isLast = true;

                Breadcrump.Add(new _BreadcrumpViewModel()
                {
                    Id = productGroupItem.Id,
                    Title = productGroupItem.Title,
                    Url = url,
                    IsLast = isLast,
                    Priority = breadcrumpIndex
                });
                breadcrumpIndex++;
            }

            var relatedProducts = GetRelatedProducts(product);
            var productSpecs = _service._productSpec.GetActiveEntites(c => c.ProductId == product.Id).ToList();
            var childProducts = _service._product
                .GetActiveEntites(p => p.ParentId == product.Id, new List<string> { "Color" })
                .OrderByDescending(c => c.Quantity).ToList();
            result.Product = product;
            result.Breadcrump = Breadcrump;
            result.RelatedProducts = relatedProducts;
            result.ProductSpecs = productSpecs;
            result.ChildProducts = childProducts;
            //result.ProductImages = _service._productImage.GetActiveEntites(c => c.ProductId == product.Id).ToList();
            result.ProductImages = GetProductImages(product, childProducts);
            result.ProductComments = _service._productComment
                .GetActiveEntites(c => c.ProductId == product.Id && c.IsActive && c.IsDeleted == false)
                .OrderByDescending(c => c.CreationDate).ToList();
            result.TodayProduct = GetTodayProduct();
            if (User.Identity.IsAuthenticated)
            {
                var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                string role = identity.FindFirst(System.Security.Claims.ClaimTypes.Role).Value;
                string id = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                long userId = Int64.Parse(id);
                var userLikeProduct = _service._userProductLike.FirstOrDefault(up => up.UserId == userId && up.ProductId == product.Id);
                if (userLikeProduct != null)
                    result.IsUserLikedProduct = true;
                else
                    result.IsUserLikedProduct = false;
            }
            else
            {
                result.IsUserLikedProduct = false;
            }
            if (string.IsNullOrEmpty(product.SeoTitleTag))
                ViewBag.Title = product.Title + " | ژین بیوتی";
            else
                ViewBag.Title = product.SeoTitleTag;

            if (string.IsNullOrEmpty(product.SeoMetaDesc))
                ViewBag.Description = product.Title + " خرید محصولات " + product.Brand.Title + " از وب سایت ژین بیوتی. مشاهده قیمت " + product.Title + "، ویژگی ها و نحوه مصرف" + " | ژین بیوتی";
            else
                ViewBag.Description = product.SeoMetaDesc;

            result.Video = _service._video.GetActiveEntites(c => c.ProductId == product.Id).FirstOrDefault();
            return View(result);
        }

        private static readonly List<string> RelatedProductsIncludes = new List<string> { "Brand", "Products" };

        public List<Product> GetRelatedProducts(Product currentProduct)
        {
            // Brand/رنگ‌ها eager-load می‌شن تا اسلایدر «محصولات مشابه» برای هرکدوم از این
            // ۱۰ محصول جدا کوئری لازی‌لود نزنه
            List<Product> result = _service._product
                .GetActiveEntites(p =>
                    p.ParentId == null && p.ProductGroupId == currentProduct.ProductGroupId && p.Id != currentProduct.Id&&p.IsAvailable,
                    RelatedProductsIncludes)
                .OrderByDescending(p => p.Order).Take(10).ToList();

            if (result.Count() < 10)
            {
                List<Product> secondList = _service._product
                    .GetActiveEntites(p =>
                        p.ParentId == null && p.ProductGroup.ParentId == currentProduct.ProductGroup.ParentId
                                           && p.ProductGroupId != currentProduct.ProductGroupId
                                           && p.Id != currentProduct.Id && p.IsAvailable,
                        RelatedProductsIncludes)
                    .OrderByDescending(p => p.Order).Take(10 - result.Count()).ToList();

                foreach (var product in secondList)
                {
                    result.Add(product);
                }
            }

            return result;
        }
        public Product GetTodayProduct()
        {
            var setting = _service._settingValue.GetActiveEntites(c => c.Key == "today-product").FirstOrDefault();

            long productId = 72;

            if (setting != null)
            {
                productId = Int64.Parse(setting.Value);
            }

            return _service._product.GetById(productId);

        }
        [Route("search/{searchParam}")]
        public ActionResult ListBySearch(string searchParam, string sort, int? pageId)
        {
            ViewBag.Canonical = $"/search/{searchParam}";
            Helpers.ProductHelper productHelper = new Helpers.ProductHelper();
            if (pageId == null)
                pageId = 1;
            ViewBag.PageId = pageId;
            ProductListViewModel result = new ProductListViewModel();
            var products = _service._productService.GetProductListBySearch(searchParam);
            int productInListCount = (int)(_productPagination * pageId);
            int skipProductCount = (int)(_productPagination * (pageId - 1));
            products = _service._productService.GetSortedProdutcs(products, sort);
            result.Products = products.Skip(skipProductCount).Take(productInListCount).ToList();
            result.SidebarBrands = _service._brand.GetActiveEntites(c => c.IsInSidebar).Take(10).ToList();
            result.SidebarProductGroups = _service._productGroup.GetActiveEntites(c => c.IsInSidebar).Take(10).ToList();

            result.PageItems = productHelper.GetPagination(products.Count, pageId);
            ViewBag.SearchMode = $"{searchParam}";
            ViewBag.Title = "جستجو در ژین";
            ViewBag.Canonical = $"https://zheenbeauty.com/search";
            TempData["search"] = "search";
            return View("List", result);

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
        public ActionResult SubmitComment(string comment, string fullname, long productId, string email, string phoneNumber)
        {
            ProductComment productComment = new ProductComment();
            productComment.Name = fullname;
            productComment.Message = comment;
            productComment.ProductId = productId;
            productComment.PhoneNumber = phoneNumber;
            productComment.Email = email;
            _service._productComment.Add(productComment);
            return Json("true", JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public JsonResult LikeProduct(long productId, bool isLike)
        {
            if (User.Identity.IsAuthenticated)
            {
                var product = _service._product.GetById(productId);
                var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                string role = identity.FindFirst(System.Security.Claims.ClaimTypes.Role).Value;
                string id = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                long userId = Int64.Parse(id);
                if (isLike == true)
                {

                    var userProductLike = _service._userProductLike.FirstOrDefault(up => up.ProductId == productId && up.UserId == userId);
                    if (userProductLike != null)
                    {
                        _service._userProductLike.Delete(userProductLike);

                    }
                    if (product.Like == null)
                        product.Like = 0;
                    else
                        product.Like--;
                    _service._product.Update(product);

                }
                else
                {
                    UserProductLike userProductLike = new UserProductLike();
                    userProductLike.IsActive = true;
                    userProductLike.UserId = userId;
                    userProductLike.ProductId = productId;
                    _service._userProductLike.Add(userProductLike);
                    if (product.Like == null)
                        product.Like = 1;
                    else
                        product.Like++;
                    _service._product.Update(product);
                }
                return Json("true");
            }
            else
            {
                return Json("unAuthorized");
            }
        }



        [Route("sale")]
        public ActionResult SaleList(int? pageId, string sort)
        {
            Helpers.ProductHelper productHelper = new Helpers.ProductHelper();
            if (pageId == null)
                pageId = 1;
            ViewBag.PageId = pageId;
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
