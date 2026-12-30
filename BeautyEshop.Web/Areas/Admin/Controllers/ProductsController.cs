using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using Service.IService;
using BeautyEshop.Models;
using System.Net;
using System.Web;
using System.Web.Mvc;
using BeautyEshop.Models;
using BeautyEshop.Models.Entities.Product;
using System.IO;
using Services.Dto;
using BeautyEshop.Web.Helpers;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class ProductsController : BaseAdminController
    {

        public ProductsController(ServiceCollections service) : base(service)
        {
        }




        // GET: Admin/Products
        public ActionResult Index()
        {
            if (HttpContext.User.Identity.IsAuthenticated)
            {
                var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                // string role = identity.FindFirst(System.Security.Claims.ClaimTypes.Role).Value;
                if (identity.Name == "5")
                {
                    return Redirect("/accounts/LogOff");
                }
            }
            var products = _service._product.GetAll(x => !x.ParentId.HasValue).OrderByDescending(c => c.CreationDate);
            return View(products.ToList());
        }

        // GET: Admin/Products/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = _service._product.GetById(id.Value);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // GET: Admin/Products/Create
        public ActionResult Create()
        {
            ViewBag.BrandId = new SelectList(_service._brand.GetAll(), "Id", "Title");
            ViewBag.ColorId = new SelectList(_service._color.GetAll().OrderBy(c => c.Code), "Id", "Code");
            ViewBag.ProductGroupId = new SelectList(_service._productGroup.GetAll(), "Id", "Title");
            ViewBag.IsEdit = false;
            return View();
        }


        // POST: Admin/Products/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Product product, List<ProductChildDto> children, HttpPostedFileBase fileupload_ImageUrl, HttpPostedFileBase fileupload_SecondImageUrl)
        {
            // بارکد خالی تکراری حساب نمی‌شه
            bool IsAnyProductWithBarcode = !string.IsNullOrWhiteSpace(product.Barcode)
                && _service._product.Any(p => p.Barcode == product.Barcode);
            if (IsAnyProductWithBarcode)
            {
                ModelState.AddModelError("Barcode", "محصول با بارکد تکراری نمیتواند ثبت شود");
                ViewBag.BrandId = new SelectList(_service._brand.GetAll(), "Id", "Title");
                ViewBag.ColorId = new SelectList(_service._color.GetAll().OrderBy(c => c.Code), "Id", "Title");
                ViewBag.ParentId = new SelectList(_service._product.GetAll(x => !x.ParentId.HasValue), "Id", "Title", product.ParentId);
                ViewBag.ProductGroupId = new SelectList(_service._productGroup.GetAll(), "Id", "Title");
                ViewBag.IsEdit = false;
                return View(product);
            }

            if (ModelState.IsValid)
            {
                if (fileupload_ImageUrl != null && fileupload_ImageUrl.ContentLength > 0)
                    ImageHelper.SaveProductImages(fileupload_ImageUrl, product);

                if (fileupload_SecondImageUrl != null && fileupload_SecondImageUrl.ContentLength > 0)
                    ImageHelper.SaveSecondProductImages(fileupload_SecondImageUrl, product);
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    product.CreatorUserId = Convert.ToInt64(idString);
                }

                product.UrlParam = GetUrlParam(product.TitleEn.ToLower());
                product.Visit = 0;
                _service._product.Add(product);

              
                //create children and assign quantity of all the childs to main product
                int parentQuantity = 0;

                foreach (var child in children)
                {
                    var isProductWithSameColor = _service._product.Any(p => p.ColorId != null && p.ColorId == child.ChildColorId && p.ParentId == product.Id);
                    if (!isProductWithSameColor)
                    {
                        Product newProduct = new Product();
                        newProduct.ParentId = product.Id;
                        newProduct.BrandId = product.BrandId;
                        newProduct.Amount = child.ChildAmount;
                        newProduct.Barcode = child.ChildBarcode;
                        newProduct.ColorId = child.ChildColorId;
                        newProduct.DiscountAmount = child.ChildDiscountAmount;
                        newProduct.Quantity = child.ChildQuantity;
                        newProduct.Visit = 0;
                        newProduct.ProductGroupId = product.ProductGroupId;
                        newProduct.Title = product.Title;
                        newProduct.TitleEn = product.TitleEn;
                        newProduct.Size = product.Size;
                        newProduct.Order = product.Order + 1;
                        newProduct.IsActive = product.IsActive;
                        if (child.ChildDiscountAmount != null && child.ChildDiscountAmount > 0 && product.IsInPromotion == true)
                        {
                            newProduct.IsInPromotion = true;
                        }
                        else
                        {
                            newProduct.IsInPromotion = false;
                        };
                        if (newProduct.Quantity > 0)
                        {
                            newProduct.IsAvailable = true;
                        }
                        else
                        {
                            newProduct.IsAvailable = false;
                        }
                        newProduct.PurchasePrice = product.PurchasePrice;
                        _service._product.Add(newProduct);
                        parentQuantity += child.ChildQuantity;
                    }
                }
                product.Quantity = parentQuantity;
                _service._product.Update(product);


                //update brand sitemap
                if (product.BrandId != null)
                {
                    var brand = _service._brand.GetById(product.BrandId.Value);
                    if (brand != null)
                    {
                        brand.SitemapLastModified = DateTime.Now;
                        _service._brand.Update(brand);
                    }
                }

                //update ProductGroup sitemap
                if (product.ProductGroupId != null)
                {
                    var productGroup = _service._productGroup.GetById(product.ProductGroupId.Value);
                    if (productGroup != null)
                    {
                        productGroup.SitemapLastModified = DateTime.Now;
                        _service._productGroup.Update(productGroup);
                    }
                }

                return RedirectToAction("Index", new { @parentId = product.ParentId });
            }


            ViewBag.BrandId = new SelectList(_service._brand.GetAll(), "Id", "Title");



            ViewBag.ColorId = new SelectList(_service._color.GetAll().OrderBy(c => c.Code), "Id", "Code");



            ViewBag.ParentId = new SelectList(_service._product.GetAll(x => !x.ParentId.HasValue), "Id", "Title", product.ParentId);



            ViewBag.ProductGroupId = new SelectList(_service._productGroup.GetAll(), "Id", "Title");

            ViewBag.IsEdit = false;
            return View(product);
        }

        // GET: Admin/Products/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Get parent product
            Product product = _service._product.GetById(id.Value);
            if (product == null)
            {
                return HttpNotFound();
            }

            // Get child products associated with the parent product
            var productChildren = _service._productService.GetProductChildrenByParentId(id.Value);

            var productChildrenDto = productChildren.Select(child => new ProductChildDto
            {
                ChildId = child.Id,
                ChildColorId = child.ColorId,
                ChildQuantity = (int)child.Quantity,
                ChildAmount = child.Amount,
                ChildDiscountAmount = child.DiscountAmount
                ,
                ChildBarcode = child.Barcode
            }).ToList();

            // Pass child DTOs to the view
            ViewBag.ProductChildren = productChildrenDto;

            // Populate dropdowns
            ViewBag.BrandId = new SelectList(_service._brand.GetAll(), "Id", "Title", product.BrandId);
            ViewBag.ColorId = new SelectList(_service._color.GetAll().OrderBy(c => c.Code), "Id", "Code");
            ViewBag.ParentId = new SelectList(_service._product.GetAll(x => !x.ParentId.HasValue), "Id", "Title", product.ParentId);
            ViewBag.ProductGroupId = new SelectList(_service._productGroup.GetAll(), "Id", "Title", product.ProductGroupId);
            ViewBag.IsEdit = true;
            return View(product);
        }

        // POST: Admin/Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Product product, List<ProductChildDto> children, HttpPostedFileBase fileupload_ImageUrl, HttpPostedFileBase fileupload_SecondImageUrl)
        {
            var productChildren = _service._productService.GetProductChildrenByParentId(product.Id);
            bool IsAnyProductWithBarcode = !string.IsNullOrWhiteSpace(product.Barcode)
                && _service._product.Any(p => p.Barcode == product.Barcode && p.Id != product.Id && p.ParentId == null);
            if (IsAnyProductWithBarcode)
            {
                ModelState.AddModelError("Barcode", "محصول با بارکد تکراری نمیتواند ثبت شود");
                ViewBag.BrandId = new SelectList(_service._brand.GetAll(), "Id", "Title");
                ViewBag.ColorId = new SelectList(_service._color.GetAll().OrderBy(c => c.Code), "Id", "Code");
                ViewBag.ParentId = new SelectList(_service._product.GetAll(x => !x.ParentId.HasValue), "Id", "Title", product.ParentId);
                ViewBag.ProductGroupId = new SelectList(_service._productGroup.GetAll(), "Id", "Title");
                ViewBag.IsEdit = true;
                return View(product);
            }
            if (productChildren.Count <= 0 && children.Count <= 0)
            {
                ModelState.AddModelError(string.Empty, "لطفا حداقل یک محصول زیرمجموعه اضافه کنید");
                ViewBag.BrandId = new SelectList(_service._brand.GetAll(), "Id", "Title");
                ViewBag.ColorId = new SelectList(_service._color.GetAll().OrderBy(c => c.Code), "Id", "Code");
                ViewBag.ParentId = new SelectList(_service._product.GetAll(x => !x.ParentId.HasValue), "Id", "Title", product.ParentId);
                ViewBag.ProductGroupId = new SelectList(_service._productGroup.GetAll(), "Id", "Title");
                ViewBag.IsEdit = true;
                return View(product);

            }


            if (ModelState.IsValid)
            {
                if (fileupload_ImageUrl != null && fileupload_ImageUrl.ContentLength > 0)
                    ImageHelper.SaveProductImages(fileupload_ImageUrl, product);

                if (fileupload_SecondImageUrl != null && fileupload_SecondImageUrl.ContentLength > 0)
                    ImageHelper.SaveSecondProductImages(fileupload_SecondImageUrl, product);
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    product.LastModifierUserId = Convert.ToInt64(idString);
                    product.SitemapLastModified=DateTime.Now;
                    
                }
                _service._product.Update(product);
                //1: check if there is any child which is not exist in children now and delete it
                var existingProductIds = productChildren.Select(p => p.Id).ToList();
                var newProductIds = children.Select(c => c.ChildId).ToList();
                var productsToDelete = productChildren.Where(p => !newProductIds.Contains(p.Id)).ToList();
                foreach (var productToDelete in productsToDelete)
                {
                    _service._product.Delete(productToDelete.Id);
                }
                if (children != null && children.Count > 0)
                {
                    //create children and assign quantity of all the childs to main product
                    int parentQuantity = 0;
                    foreach (var child in children)
                    {

                        //2:now foreach on new list and check if it is old value and edit it or it is new value and add it
                        if (child.ChildId != null)
                        {
                            var oldChildProduct = _service._product.FirstOrDefault(p => p.Id == child.ChildId);
                            oldChildProduct.BrandId = product.BrandId;
                            oldChildProduct.Amount = child.ChildAmount;
                            oldChildProduct.Barcode = child.ChildBarcode;
                            oldChildProduct.ColorId = child.ChildColorId;
                            oldChildProduct.DiscountAmount = child.ChildDiscountAmount;
                            oldChildProduct.IsInPromotion = child.ChildDiscountAmount != null &&
                                child.ChildDiscountAmount>0 && product.IsInPromotion == true ? true : false;
                            oldChildProduct.IsActive = product.IsActive;
                            oldChildProduct.Order = product.Order + 1;
                            oldChildProduct.Title = product.Title;
                            oldChildProduct.Size = product.Size;
                            oldChildProduct.IsAvailable = child.ChildQuantity > 0 ? true : false;
                            oldChildProduct.Quantity = child.ChildQuantity;
                            oldChildProduct.PurchasePrice = product.PurchasePrice;
                            _service._product.Update(oldChildProduct);
                            parentQuantity += child.ChildQuantity;
                        }
                        else
                        {
                            var isProductWithSameColor = _service._product.Any(p => p.ColorId != null && p.ColorId == child.ChildColorId && p.ParentId == product.Id);
                            if (!isProductWithSameColor)
                            {
                                Product newProduct = new Product();
                                newProduct.ParentId = product.Id;
                                newProduct.BrandId = product.BrandId;
                                newProduct.Amount = child.ChildAmount;
                                newProduct.Barcode = child.ChildBarcode;
                                newProduct.ColorId = child.ChildColorId;
                                newProduct.DiscountAmount = child.ChildDiscountAmount;
                                newProduct.Quantity = child.ChildQuantity;
                                newProduct.Visit = 0;
                                newProduct.ProductGroupId = product.ProductGroupId;
                                newProduct.Title = product.Title;
                                newProduct.TitleEn = product.TitleEn;
                                newProduct.Order = product.Order + 1;
                                newProduct.IsActive = product.IsActive;
                                newProduct.Size = product.Size;
                                if (child.ChildDiscountAmount != null && child.ChildDiscountAmount > 0 && product.IsInPromotion == true)
                                {
                                    newProduct.IsInPromotion = true;
                                }
                                else
                                {
                                    newProduct.IsInPromotion = false;
                                };
                                if (newProduct.Quantity > 0)
                                {
                                    newProduct.IsAvailable = true;
                                }
                                else
                                {
                                    newProduct.IsAvailable = false;
                                }
                                newProduct.PurchasePrice = product.PurchasePrice;
                                _service._product.Add(newProduct);
                                parentQuantity += child.ChildQuantity;
                            }
                        }
                    }
                    product.Quantity = parentQuantity;
                    _service._product.Update(product);
                }
                return RedirectToAction("Index", new { @parentId = product.ParentId });
            }
            ViewBag.BrandId = new SelectList(_service._brand.GetAll(), "Id", "Title", product.BrandId);
            ViewBag.ColorId = new SelectList(_service._color.GetAll().OrderBy(c => c.Code), "Id", "Code", product.ColorId);
            ViewBag.ParentId = new SelectList(_service._product.GetAll(x => !x.ParentId.HasValue), "Id", "Title", product.ParentId);
            ViewBag.ProductGroupId = new SelectList(_service._productGroup.GetAll(), "Id", "Title", product.ProductGroupId);
            ViewBag.IsEdit = true;


            var productChildrenDto = productChildren.Select(child => new ProductChildDto
            {
                ChildId = child.Id,
                ChildColorId = child.ColorId,
                ChildQuantity = (int)child.Quantity,
                ChildAmount = child.Amount,
                ChildDiscountAmount = child.DiscountAmount
                ,
                ChildBarcode = child.Barcode
            }).ToList();

            // Pass child DTOs to the view
            ViewBag.ProductChildren = productChildrenDto;
            return View(product);
        }

        public ActionResult ConvertProductImagesToWebp()
        {
            try
            {
                var products = _service._product.GetAll(p =>
                    p.IsActive && !p.IsDeleted &&
                    (!string.IsNullOrEmpty(p.ImageUrl) || !string.IsNullOrEmpty(p.SecondImageUrl)))
                    .ToList();

                var convertedProducts = 0;
                var convertedGalleryImages = 0;

                foreach (var product in products)
                {
                    if (ImageHelper.ConvertProductImages(product))
                    {
                        _service._product.Update(product);
                        convertedProducts++;
                    }

                    var productImages = _service._productImage.GetAll(image =>
                        image.ProductId == product.Id && image.IsActive && !image.IsDeleted &&
                        !string.IsNullOrEmpty(image.ImageUrl)).ToList();

                    foreach (var productImage in productImages)
                    {
                        if (!ImageHelper.ConvertProductImage(productImage))
                            continue;

                        _service._productImage.Update(productImage);
                        convertedGalleryImages++;
                    }
                }

                return Content(string.Format(
                    "successful - products: {0}, gallery images: {1}",
                    convertedProducts, convertedGalleryImages));
            }
            catch (Exception ex)
            {
                return Content("error: " +
                    (ex.InnerException != null ? ex.InnerException.Message : ex.Message));
            }
        }

        // GET: Admin/Products/Delete/5
        public ActionResult Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = _service._product.GetById(id.Value);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // POST: Admin/Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
            Product product = _service._product.GetById(id.Value);
            //delete childs first
            var children = _service._product.GetAll(c => c.ParentId == id);
            foreach (var child in children)
            {
                _service._product.Delete(child);
            }
            _service._product.Delete(product);

            return RedirectToAction("Index", new { @parentId = product.ParentId });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _service._product.Dispose();
            }
            base.Dispose(disposing);
        }

        public ActionResult DeleteImageUrl(long id)
        {
            var product = _service._product.GetById(id);
            product.ImageUrl = null;
            product.TabletImageUrl = null;
            product.MobileImageUrl = null;
            _service._product.Update(product);
            return Json("success", JsonRequestBehavior.AllowGet);
        }
        public ActionResult DeleteSecondImageUrl(long id)
        {
            var product = _service._product.GetById(id);
            product.SecondImageUrl = null;
            product.TabletSecondImageUrl = null;
            product.MobileSecondImageUrl = null;
            _service._product.Update(product);
            return Json("success", JsonRequestBehavior.AllowGet);
        }


        public ActionResult RenderChildPanel()
        {
            ViewBag.ColorId = new SelectList(_service._color.GetAll().OrderBy(c => c.Code), "Id", "Title");
            var childPanel = new ProductChildDto();
            return PartialView("_ProductChildrenPartial", childPanel);
        }

        public string GetUrlParam(string title)
        {
            title = ReplaceCharachter(title, '@');
            title = ReplaceCharachter(title, '#');
            title = ReplaceCharachter(title, '$');
            title = ReplaceCharachter(title, '&');
            title = ReplaceCharachter(title, '^');
            title = ReplaceCharachter(title, '/');
            title = ReplaceCharachter(title, ']');
            title = ReplaceCharachter(title, '[');
            title = ReplaceCharachter(title, '%');
            title = ReplaceCharachter(title, '?');
            title = ReplaceCharachter(title, '؟');
            title = ReplaceCharachter(title, '!');

            return title.Replace(' ', '-');
        }
        public string ReplaceCharachter(string title, char charachter)
        {
            if (title.Contains(charachter))
                return title.Replace(charachter, '-');
            return title;
        }


        public ActionResult PriceIncreaseByBrand()
        {
            ViewBag.BrandId = new SelectList(_service._brand.GetAll(), "Id", "Title");
            return View();
        }
        [HttpPost]
        public ActionResult PriceIncreaseByBrand(List<long?> brands, string increasePercent)
        {
            if (brands != null && brands.Count > 0 && !string.IsNullOrEmpty(increasePercent))
            {
                if (increasePercent.EndsWith("%"))
                {
                    string numberPart = increasePercent.TrimEnd('%');

                    if (decimal.TryParse(numberPart, out decimal percentValue))
                    {
                        if (percentValue >= 0 && percentValue <= 100)
                        {
                            var products = _service._product.GetAll(p => brands.Contains(p.BrandId)).ToList();
                            if (products != null && products.Count > 0)
                            {
                                foreach (var product in products)
                                {
                                    product.Amount += (product.Amount * percentValue) / 100;
                                    if (product.IsInPromotion && product.DiscountAmount != null && product.DiscountAmount > 0)
                                    {
                                        product.DiscountAmount += (product.DiscountAmount * percentValue) / 100;
                                        product.DiscountPercent = (product.DiscountAmount / product.Amount) * 100;
                                    }
                                    _service._product.Update(product);
                                }
                            }
                            return Json("success");
                        }
                        else
                        {
                            return Json("false");
                        }
                    }
                    else
                    {
                        return Json("false");
                    }
                }
                else
                {
                    return Json("false");
                }
            }
            return Json("false");
        }
        [HttpPost]
        public JsonResult CheckChildBarcodes(List<ProductChildDto> children)
        {
            foreach (var child in (children ?? new List<ProductChildDto>()).Where(c => !string.IsNullOrWhiteSpace(c.ChildBarcode)))
            {
                var isDuplicate = _service._product.Any(pc =>
                    pc.ParentId != null &&
                    pc.Barcode == child.ChildBarcode &&
                    (child.ChildId == null || pc.Id != child.ChildId)
                );

                if (isDuplicate)
                {
                    return Json(new { success = false });
                }
            }


            return Json(new { success = true });
        }

        public ActionResult GenerateMissingThumbnails()
        {
            string uploadsPath = Server.MapPath("~/Uploads/ProductImages");
            string thumbnailsPath = Path.Combine(uploadsPath, "Thumbnails");
            Directory.CreateDirectory(thumbnailsPath);

            var imageFiles = Directory.GetFiles(uploadsPath)
                .Where(f => !f.ToLower().Contains("thumbnails") &&
                            (f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                             f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                             f.EndsWith(".png", StringComparison.OrdinalIgnoreCase)));

            int createdCount = 0;
            int skippedCount = 0;

            foreach (var imagePath in imageFiles)
            {
                string fileName = Path.GetFileName(imagePath);
                string thumbPath = Path.Combine(thumbnailsPath,  fileName);

                if (System.IO.File.Exists(thumbPath))
                    continue;

                try
                {
                    using (var fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                    using (var originalImage = System.Drawing.Image.FromStream(fs))
                    {
                        int thumbWidth = 150;
                        int thumbHeight = 150;

                        using (var thumbnail = new Bitmap(thumbWidth, thumbHeight))
                        using (var graphics = Graphics.FromImage(thumbnail))
                        {
                            graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                            graphics.DrawImage(originalImage, 0, 0, thumbWidth, thumbHeight);
                            thumbnail.Save(thumbPath, System.Drawing.Imaging.ImageFormat.Jpeg);
                            createdCount++;
                        }
                    }
                }
                catch (Exception ex)
                {
                    // فایل مشکل‌دار، رد شود
                    skippedCount++;
                    continue;
                }
            }

            ViewBag.Message = $"تعداد {createdCount} thumbnail ساخته شد. {skippedCount} فایل رد شد.";
            return View();
        }
    }
}
