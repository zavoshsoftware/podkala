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

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class BrandsController : BaseAdminController
    {

        public BrandsController(ServiceCollections service) : base(service)
        {
        }




        // GET: Admin/Brands
        public ActionResult Index()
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
            return View(_service._brand.GetAll().OrderByDescending(a => a.CreationDate).ToList());
        }

        // GET: Admin/Brands/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Brand brand = _service._brand.GetById(id.Value);
            if (brand == null)
            {
                return HttpNotFound();
            }
            return View(brand);
        }

        // GET: Admin/Brands/Create
        public ActionResult Create()
        {
            ViewBag.BrandGroupId = new SelectList(_service._brandGroup.GetAll(), "Id", "Title");
            return View();
        }

        // POST: Admin/Brands/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Brand brand, HttpPostedFileBase fileupload_ImageUrl)
        {
            if (ModelState.IsValid)
            {

                #region Upload and resize image if needed
                if (fileupload_ImageUrl != null)
                {
                    string filename = Path.GetFileName(fileupload_ImageUrl.FileName);
                    string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                         + Path.GetExtension(filename);

                    string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/Brand"));
                    Directory.CreateDirectory(uploadsPath);

                    string newFilenameUrl = Path.Combine("/Uploads/Brand", newFilename);
                    string physicalFilename = Path.Combine(uploadsPath, newFilename);

                    fileupload_ImageUrl.SaveAs(physicalFilename);
                    brand.ImageUrl = newFilenameUrl;
                }
                #endregion
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    brand.CreatorUserId = Convert.ToInt64(idString);
                }
                _service._brand.Add(brand);

                return RedirectToAction("Index");
            }

            ViewBag.BrandGroupId = new SelectList(_service._brandGroup.GetAll(), "Id", "Title");
            return View(brand);
        }

        // GET: Admin/Brands/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Brand brand = _service._brand.GetById(id.Value);
            if (brand == null)
            {
                return HttpNotFound();
            }
            ViewBag.BrandGroupId = new SelectList(_service._brandGroup.GetAll(), "Id", "Title", brand.BrandGroupId);
            return View(brand);
        }

        // POST: Admin/Brands/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Brand brand, HttpPostedFileBase fileupload_ImageUrl)
        {
            if (ModelState.IsValid)
            {
                #region Upload and resize image if needed
                if (fileupload_ImageUrl != null)
                {
                    string filename = Path.GetFileName(fileupload_ImageUrl.FileName);
                    string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                         + Path.GetExtension(filename);

                    string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/Brand"));
                    Directory.CreateDirectory(uploadsPath);

                    string newFilenameUrl = Path.Combine("/Uploads/Brand", newFilename);
                    string physicalFilename = Path.Combine(uploadsPath, newFilename);

                    fileupload_ImageUrl.SaveAs(physicalFilename);
                    brand.ImageUrl = newFilenameUrl;
                }
                #endregion
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    brand.LastModifierUserId = Convert.ToInt64(idString);
                    brand.SitemapLastModified = DateTime.Now;
                }
                _service._brand.Update(brand);

                return RedirectToAction("Index");
            }
            ViewBag.BrandGroupId = new SelectList(_service._brandGroup.GetAll(), "Id", "Title", brand.BrandGroupId);
            return View(brand);
        }

        // GET: Admin/Brands/Delete/5
        public ActionResult Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Brand brand = _service._brand.GetById(id.Value);
            if (brand == null)
            {
                return HttpNotFound();
            }
            return View(brand);
        }

        // POST: Admin/Brands/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
            Brand brand = _service._brand.GetById(id.Value);
            _service._brand.Delete(brand);

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _service._brand.Dispose();
            }
            base.Dispose(disposing);
        }
        public ActionResult DeleteImageUrl(long id)
        {
            var brand = _service._brand.GetById(id);
            brand.ImageUrl = null;
            _service._brand.Update(brand);
            return Json("success", JsonRequestBehavior.AllowGet);
        }
    }
}
