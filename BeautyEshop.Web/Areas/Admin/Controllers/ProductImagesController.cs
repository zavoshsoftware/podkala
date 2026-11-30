using System;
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
using BeautyEshop.Models.Entities.Product;
using System.IO;
using System.Drawing;
using BeautyEshop.Web.Helpers;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class ProductImagesController : BaseAdminController
    {

        public ProductImagesController(ServiceCollections service) : base(service)
        {
        }




        // GET: Admin/ProductImages
        public ActionResult Index(long? productId)
        {
            ViewBag.ProductId = productId;
            productId = productId ?? 0;
            var productImages = _service._productImage.GetAll(p => p.ProductId == productId || (p.Product != null && p.Product.ParentId == productId)).OrderBy(p => p.Order);
            return View(productImages.ToList());
        }
        // GET: Admin/ProductImages/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ProductImage productImage = _service._productImage.GetById(id.Value);
            if (productImage == null)
            {
                return HttpNotFound();
            }
            return View(productImage);
        }

        // GET: Admin/ProductImages/Create
        public ActionResult Create(long? productId)
        {
            ViewBag.ProductId = new SelectList(_service._product.GetAll(p => p.ParentId == null), "Id", "Title", productId);
            var products = _service._product.GetAll(p => p.ParentId == productId).ToList();
            if (products.Any())
            {
                var colorIds = products.Where(p => p.ColorId.HasValue)
                                       .Select(p => p.ColorId.Value)
                                       .Distinct()
                                       .ToList();


                var colors = _service._color.GetAll(c => colorIds.Contains(c.Id)).OrderBy(c => c.Code).ToList();


                ViewBag.ColorId = new SelectList(colors, "Id", "Code");
            }
            else
            {
                ViewBag.ColorId = new SelectList(Enumerable.Empty<SelectListItem>(), "Id", "Code");
            }
            return View();
        }

        // POST: Admin/ProductImages/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductImage productImage, HttpPostedFileBase fileupload_ImageUrl, long? ColorId)
        {
            if (ModelState.IsValid)
            {
                long? _productId = 0;
                if (ColorId != null)
                {
                    var product = _service._product.FirstOrDefault(p => p.Id == productImage.ProductId && p.ColorId == ColorId);
                    if (product != null)
                    {
                        productImage.ProductId = product.Id;
                        _productId = product.ParentId;
                    }
                }
                else
                {
                    var product =
                        _service._product.FirstOrDefault(p =>
                            p.Id == productImage.ProductId && p.ColorId == null && p.ParentId != null);
                    if (product != null)
                    {
                        productImage.ProductId = product.Id;
                        _productId = product.ParentId;

                    }
                    else
                    {
                        var parentProduct =
                        _service._product.FirstOrDefault(p =>
                            p.Id == productImage.ProductId && p.ColorId == null && p.ParentId == null);
                        if (parentProduct != null)
                        {
                            productImage.ProductId = parentProduct.Id;
                            _productId = parentProduct.Id;
                        }
                    }
                }

                if (fileupload_ImageUrl != null && fileupload_ImageUrl.ContentLength > 0)
                    ImageHelper.SaveProductImage(fileupload_ImageUrl, productImage);

                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    productImage.CreatorUserId = Convert.ToInt64(idString);
                }
                _service._productImage.Add(productImage);

                return RedirectToAction("Index", new { productId = _productId });
            }


            ViewBag.ProductId = new SelectList(_service._product.GetAll(), "Id", "Title", productImage.ProductId);
            long? productId = null;
            var newProduct = _service._product.GetById(productImage.ProductId);
            if (newProduct.ParentId == null)
                productId = productImage.ProductId;
            else
                productId = newProduct.ParentId;
            ViewBag.ProductId = new SelectList(_service._product.GetAll(), "Id", "Title", productId);
            var products = _service._product.GetAll(p => p.ParentId == productId).ToList();
            if (products.Any())
            {
                var colorIds = products.Where(p => p.ColorId.HasValue)
                                       .Select(p => p.ColorId.Value)
                                       .Distinct()
                                       .ToList();


                var colors = _service._color.GetAll(c => colorIds.Contains(c.Id)).OrderBy(c => c.Code).ToList();

                var selectedColorId = newProduct?.ColorId;
                ViewBag.ColorId = new SelectList(colors, "Id", "Code", selectedColorId);
            }
            else
            {
                ViewBag.ColorId = new SelectList(Enumerable.Empty<SelectListItem>(), "Id", "Code");
            }
            return RedirectToAction("Create", new { productId = productImage.ProductId });
        }

        // GET: Admin/ProductImages/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ProductImage productImage = _service._productImage.GetById(id.Value);
            if (productImage == null)
            {
                return HttpNotFound();
            }
            long? productId = null;
            var newProduct = _service._product.GetById(productImage.ProductId);
            if (newProduct.ParentId == null)
                productId = productImage.ProductId;
            else
                productId = newProduct.ParentId;
            ViewBag.ProductId = new SelectList(_service._product.GetAll(), "Id", "Title", productId);
            var products = _service._product.GetAll(p => p.ParentId == productId).ToList();
            if (products.Any())
            {
                var colorIds = products.Where(p => p.ColorId.HasValue)
                                       .Select(p => p.ColorId.Value)
                                       .Distinct()
                                       .ToList();


                var colors = _service._color.GetAll(c => colorIds.Contains(c.Id)).OrderBy(c => c.Code).ToList();

                var selectedColorId = newProduct?.ColorId;
                ViewBag.ColorId = new SelectList(colors, "Id", "Code", selectedColorId);
            }
            else
            {
                ViewBag.ColorId = new SelectList(Enumerable.Empty<SelectListItem>(), "Id", "Code");
            }
            return View(productImage);
        }

        // POST: Admin/ProductImages/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProductImage productImage, HttpPostedFileBase fileupload_ImageUrl, long? ColorId)
        {
            if (ModelState.IsValid)
            {
                long _productId = 0;
                if (ColorId != null)
                {
                    var product = _service._product.FirstOrDefault(p => p.ParentId == productImage.ProductId && p.ColorId == ColorId);
                    if (product != null)
                    {
                        productImage.ProductId = product.Id;
                        if (product.ParentId != null)
                            _productId = (long)product.ParentId;
                        else
                            _productId = product.Id;
                    }
                }
                else
                {
                    var product = _service._product.FirstOrDefault(p => p.ParentId == productImage.ProductId && p.ColorId == null);
                    if (product != null)
                    {
                        productImage.ProductId = product.Id;
                        if (product.ParentId != null)
                            _productId = (long)product.ParentId;
                        else
                            _productId = product.Id;
                    }
                }
                if (fileupload_ImageUrl != null && fileupload_ImageUrl.ContentLength > 0)
                    ImageHelper.SaveProductImage(fileupload_ImageUrl, productImage);


                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    productImage.LastModifierUserId = Convert.ToInt64(idString);
                }

                _service._productImage.Update(productImage);

                return RedirectToAction("Index", new { productId = _productId });
            }
            long? productId = null;
            var newProduct = _service._product.GetById(productImage.ProductId);
            if (newProduct.ParentId == null)
                productId = productImage.ProductId;
            else
                productId = newProduct.ParentId;
            ViewBag.ProductId = new SelectList(_service._product.GetAll(), "Id", "Title", productId);
            var products = _service._product.GetAll(p => p.ParentId == productId).ToList();
            if (products.Any())
            {
                var colorIds = products.Where(p => p.ColorId.HasValue)
                                       .Select(p => p.ColorId.Value)
                                       .Distinct()
                                       .ToList();


                var colors = _service._color.GetAll(c => colorIds.Contains(c.Id)).OrderBy(c => c.Code).ToList();

                var selectedColorId = newProduct?.ColorId;
                ViewBag.ColorId = new SelectList(colors, "Id", "Code", selectedColorId);
            }
            else
            {
                ViewBag.ColorId = new SelectList(Enumerable.Empty<SelectListItem>(), "Id", "Code");
            }
            return View(productImage);
        }

        // GET: Admin/ProductImages/Delete/5
        public ActionResult Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ProductImage productImage = _service._productImage.GetById(id.Value);
            if (productImage == null)
            {
                return HttpNotFound();
            }
            return View(productImage);
        }

        // POST: Admin/ProductImages/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
            ProductImage productImage = _service._productImage.GetById(id.Value);
            var product = _service._product.GetById(productImage.ProductId);
            long _productId = 0;
            if (product.ParentId != null)
                _productId = (long)product.ParentId;
            else
                _productId = product.Id;
            _service._productImage.Delete(productImage);

            return RedirectToAction("Index", new { productId = _productId });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _service._productImage.Dispose();
            }
            base.Dispose(disposing);
        }


        public ActionResult DeleteImageUrl(long id)
        {
            var productImage = _service._productImage.GetById(id);
            productImage.ImageUrl = null;
            productImage.TabletImageUrl = null;
            productImage.MobileImageUrl = null;
            _service._productImage.Update(productImage);
            return Json("success", JsonRequestBehavior.AllowGet);
        }



        public ActionResult ConvertProductImagesToWebp()
        {
            try
            {

                var productImages = _service._productImage.GetAll(image =>
                        image.IsActive && !image.IsDeleted &&
                        !string.IsNullOrEmpty(image.ImageUrl) && (string.IsNullOrEmpty(image.TabletImageUrl) || string.IsNullOrEmpty(image.MobileImageUrl))).ToList();
                var convertedProducts = 0;
                var convertedGalleryImages = 0;

                foreach (var productImage in productImages)
                {

                    if (!ImageHelper.ConvertProductImage(productImage))
                        continue;

                    _service._productImage.Update(productImage);
                    convertedGalleryImages++;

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
    }
}
