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
using System.Drawing.Drawing2D;
using System.IO;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class ColorsController : BaseAdminController
    {

          public ColorsController(ServiceCollections service) : base(service)
        {
        }

     
          
         
        // GET: Admin/Colors
        public ActionResult Index()
        {
            return View( _service._color.GetAll().OrderByDescending(a=>a.CreationDate).ToList());
        }

  
        public ActionResult Create()
        { 
               return View();
        }

        // POST: Admin/Colors/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Color color, HttpPostedFileBase fileupload_ImageUrl)
        {
            if (ModelState.IsValid)
            {
                #region Upload and resize image if needed
                if (fileupload_ImageUrl != null)
                {
                    string filename = Path.GetFileName(fileupload_ImageUrl.FileName);
                    string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                         + Path.GetExtension(filename);

                    string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/ProductColor"));
                    Directory.CreateDirectory(uploadsPath);

                    string newFilenameUrl = Path.Combine("/Uploads/ProductColor", newFilename);
                    string physicalFilename = Path.Combine(uploadsPath, newFilename);

                    fileupload_ImageUrl.SaveAs(physicalFilename);
                    color.ImageUrl = newFilenameUrl;
                }
                #endregion
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    color.CreatorUserId = Convert.ToInt64(idString);
                }
                _service._color.Add(color);
 
                return RedirectToAction("Index");
            }

              return View(color);
        }

        // GET: Admin/Colors/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
              Color color =  _service._color.GetById(id.Value);
            if (color == null)
            {
                return HttpNotFound();
            }
            return View(color);
        }

        // POST: Admin/Colors/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Color color, HttpPostedFileBase fileupload_ImageUrl)
        {
            if (ModelState.IsValid)
            {
                #region Upload and resize image if needed
                if (fileupload_ImageUrl != null)
                {
                    string filename = Path.GetFileName(fileupload_ImageUrl.FileName);
                    string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                         + Path.GetExtension(filename);

                    string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/ProductColor"));
                    Directory.CreateDirectory(uploadsPath);

                    string newFilenameUrl = Path.Combine("/Uploads/ProductColor", newFilename);
                    string physicalFilename = Path.Combine(uploadsPath, newFilename);

                    fileupload_ImageUrl.SaveAs(physicalFilename);
                    color.ImageUrl = newFilenameUrl;
                }
                #endregion

                _service._color.Update(color);
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    color.LastModifierUserId = Convert.ToInt64(idString);
                }
                return RedirectToAction("Index");
            }
            return View(color);
        }

        // GET: Admin/Colors/Delete/5
        public ActionResult Delete(long? id)
        {   
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               Color color =  _service._color.GetById(id.Value);
            if (color == null)
            {
                return HttpNotFound();
            }
            return View(color);
        }

        // POST: Admin/Colors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
                Color color =  _service._color.GetById(id.Value);
		       _service._color.Delete(color);
 
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                 _service._color.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
