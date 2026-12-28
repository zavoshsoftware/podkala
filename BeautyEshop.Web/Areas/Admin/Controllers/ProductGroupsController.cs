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
using BeautyEshop.Models.Entities.Blog;
using System.IO;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class ProductGroupsController : BaseAdminController
    {

          public ProductGroupsController(ServiceCollections service) : base(service)
        {
        }




        // GET: Admin/ProductGroups
        public ActionResult Index(long? id)
        {
            if (HttpContext.User.Identity.IsAuthenticated)
            {
                var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                // string role = identity.FindFirst(System.Security.Claims.ClaimTypes.Role).Value;
                //if (identity.Name == "5")
                //{
                //  return  Redirect("/accounts/LogOff");
                //}
            }
            var productCategories = new List<ProductGroup>();

            if (id == null)
            {
                productCategories = _service._productGroup.GetAll(a => a.ParentId == null)
                    .OrderBy(a => a.Order)
                    .ToList();
                ViewBag.Title = "مدیریت گروه محصولات";
                ViewBag.IsMaster = true;
                ViewBag.IsRootCategory = true;  // Indicates root category view
            }
            else
            {
                ViewBag.IsMaster = false;
                var currentParentCategory = _service._productGroup.GetById(id.Value);  // Current category
                if (currentParentCategory == null)
                {
                    // Handle the case where no category matches the provided ID
                    return HttpNotFound("Category not found.");
                }

                productCategories = _service._productGroup.GetAll(a => a.ParentId == id)
                    .OrderBy(a => a.Order)
                    .ToList();

                ViewBag.CurrentTitle = currentParentCategory.Title;
                ViewBag.CurrentId = currentParentCategory.Id;

                if (currentParentCategory.ParentId.HasValue)
                {
                    var parentCategory = _service._productGroup.GetById(currentParentCategory.ParentId.Value);  // Parent category
                    if (parentCategory != null)
                    {
                        ViewBag.ParentTitle = currentParentCategory.Title;
                        ViewBag.ParentId = currentParentCategory.Id;
                        ViewBag.Title = $"مدیریت زیر گروه محصولات {currentParentCategory.Title}";

                        if (parentCategory.ParentId.HasValue)
                        {
                            var grandParentCategory = _service._productGroup.GetById(parentCategory.ParentId.Value);
                            if (grandParentCategory != null)
                            {
                                ViewBag.GrandParentTitle = grandParentCategory.Title;
                                ViewBag.GrandParentId = grandParentCategory.Id;
                            }
                        }
                    }
                    else
                    {
                        // Handle the case where parent ID is set but the parent category does not exist
                        ViewBag.Title = "Parent category not found.";
                    }
                }
                else
                {
                    // Handle the case where the current category is a top-level category
                    ViewBag.IsRootCategory = true;
                    ViewBag.RootTitle = currentParentCategory.Title;
                    ViewBag.Title = "مدیریت گروه محصولات";
                    ViewBag.ParentId = currentParentCategory.Id;
                }
            }

            return View(productCategories);
        }

        // GET: Admin/ProductGroups/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ProductGroup productGroup =  _service._productGroup.GetById(id.Value);
            if (productGroup == null)
            {
                return HttpNotFound();
            }
            return View(productGroup);
        }

        // GET: Admin/ProductGroups/Create
        public ActionResult Create(long? parentId)
        {

            ViewBag.Title = parentId == null ? "افزودن گروه محصول" : $"افزودن زیر گروه به گروه {_service._productGroup.GetById(parentId ?? 0)?.Title ?? ""}";

            if (parentId == null)
                ViewBag.GroupLevel = 1;
            else if (_service._productGroup.FirstOrDefault(p => p.Id == parentId).Parent != null)
                ViewBag.GroupLevel = 2;
            else
                ViewBag.GroupLevel = 3;
            ViewBag.ParentId = new SelectList(_service._productGroup.GetAll(), "Id", "Title", parentId);
            ViewBag.MainBannerColorId = new SelectList(_service._color.GetAll(), "Id", "Title");
            ViewBag.PopularCategoryColorId = new SelectList(_service._color.GetAll(), "Id", "Title");

            return View(new ProductGroup()
            {

            });
        }

        // POST: Admin/ProductGroups/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductGroup productGroup , HttpPostedFileBase fileupload_ImageUrl , HttpPostedFileBase fileupload_SizeGuideImageUrl)
        {
            if (ModelState.IsValid)
            {
                #region Upload and resize image if needed
                if (fileupload_ImageUrl != null)
                {
                    string filename = Path.GetFileName(fileupload_ImageUrl.FileName);
                    string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                         + Path.GetExtension(filename);

                    string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/ProductGroup"));
                    Directory.CreateDirectory(uploadsPath);

                    string newFilenameUrl = Path.Combine("/Uploads/ProductGroup", newFilename);
                    string physicalFilename = Path.Combine(uploadsPath, newFilename);

                    fileupload_ImageUrl.SaveAs(physicalFilename);
                    productGroup.ImageUrl = newFilenameUrl;
                }
                #endregion
                #region Upload and resize image if needed
                if (fileupload_SizeGuideImageUrl != null)
                {
                    string filename = Path.GetFileName(fileupload_SizeGuideImageUrl.FileName);
                    string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                         + Path.GetExtension(filename);

                    string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/ProductGroup"));
                    Directory.CreateDirectory(uploadsPath);

                    string newFilenameUrl = Path.Combine("/Uploads/ProductGroup", newFilename);
                    string physicalFilename = Path.Combine(uploadsPath, newFilename);

                    fileupload_SizeGuideImageUrl.SaveAs(physicalFilename);
                    productGroup.SizeGuideImageUrl = newFilenameUrl;
                }
                #endregion
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    productGroup.CreatorUserId = Convert.ToInt64(idString);
                }
                _service._productGroup.Add(productGroup);

                if (!productGroup.ParentId.HasValue)
                    return RedirectToAction("Index");
                else
                    return RedirectToAction("Index", new { id = productGroup.ParentId.Value });
            }


            ViewBag.ParentId = new SelectList(_service._productGroup.GetAll(), "Id", "Title", productGroup.ParentId);


            return View(productGroup);
        }

        // GET: Admin/ProductGroups/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
              ProductGroup productGroup =  _service._productGroup.GetById(id.Value);
            if (productGroup == null)
            {
                return HttpNotFound();
            }
            ViewBag.ParentId = new SelectList(_service._productGroup.GetAll(), "Id", "Title", productGroup.ParentId);
            return View(productGroup);
        }

        // POST: Admin/ProductGroups/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProductGroup productGroup , HttpPostedFileBase fileupload_ImageUrl , HttpPostedFileBase fileupload_SizeGuideImageUrl)
        {
            if (ModelState.IsValid)
            {
                #region Upload and resize image if needed
                if (fileupload_ImageUrl != null)
                {
                    string filename = Path.GetFileName(fileupload_ImageUrl.FileName);
                    string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                         + Path.GetExtension(filename);

                    string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/ProductGroup"));
                    Directory.CreateDirectory(uploadsPath);

                    string newFilenameUrl = Path.Combine("/Uploads/ProductGroup", newFilename);
                    string physicalFilename = Path.Combine(uploadsPath, newFilename);

                    fileupload_ImageUrl.SaveAs(physicalFilename);
                    productGroup.ImageUrl = newFilenameUrl;
                }
                #endregion
                #region Upload and resize image if needed
                if (fileupload_SizeGuideImageUrl != null)
                {
                    string filename = Path.GetFileName(fileupload_SizeGuideImageUrl.FileName);
                    string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                         + Path.GetExtension(filename);

                    string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/ProductGroup"));
                    Directory.CreateDirectory(uploadsPath);

                    string newFilenameUrl = Path.Combine("/Uploads/ProductGroup", newFilename);
                    string physicalFilename = Path.Combine(uploadsPath, newFilename);

                    fileupload_SizeGuideImageUrl.SaveAs(physicalFilename);
                    productGroup.SizeGuideImageUrl = newFilenameUrl;
                }
                #endregion
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    productGroup.LastModifierUserId = Convert.ToInt64(idString);
                    productGroup.SitemapLastModified=DateTime.Now;
                }
                _service._productGroup.Update(productGroup);

                if (!productGroup.ParentId.HasValue)
                    return RedirectToAction("Index");
                else
                    return RedirectToAction("Index", new { id = productGroup.ParentId.Value });
            }
            ViewBag.ParentId = new SelectList(_service._productGroup.GetAll(), "Id", "Title", productGroup.ParentId);
            return View(productGroup);
        }

        // GET: Admin/ProductGroups/Delete/5
        public ActionResult Delete(long? id)
        {   
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               ProductGroup productGroup =  _service._productGroup.GetById(id.Value);
            if (productGroup == null)
            {
                return HttpNotFound();
            }
            return View(productGroup);
        }

        // POST: Admin/ProductGroups/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
                ProductGroup productGroup =  _service._productGroup.GetById(id.Value);
		       _service._productGroup.Delete(productGroup);

            if (!productGroup.ParentId.HasValue)
                return RedirectToAction("Index");
            else
                return RedirectToAction("Index", new { id = productGroup.ParentId.Value });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                 _service._productGroup.Dispose();
            }
            base.Dispose(disposing);
        }

        public ActionResult DeleteImageUrl(long id)
        {
            var productGroup = _service._productGroup.GetById(id);
            productGroup.ImageUrl = null;
            _service._productGroup.Update(productGroup);
            return Json("success", JsonRequestBehavior.AllowGet);
        }
        public ActionResult DeleteSizeGuideImageUrl(long id)
        {
            var productGroup = _service._productGroup.GetById(id);
            productGroup.SizeGuideImageUrl = null;
            _service._productGroup.Update(productGroup);
            return Json("success", JsonRequestBehavior.AllowGet);
        }
    }
}
