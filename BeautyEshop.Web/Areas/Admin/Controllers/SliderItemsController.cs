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
using BeautyEshop.Models.Entities.Content;
using System.IO;
using System.Web.UI.WebControls;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class SliderItemsController : BaseAdminController
    {

          public SliderItemsController(ServiceCollections service) : base(service)
        {
        }

     
          
         
        // GET: Admin/SliderItems
        public ActionResult Index()
        {
            return View( _service._sliderItem.GetAll().OrderByDescending(a=>a.CreationDate).ToList());
        }
         
        public ActionResult Create()
        { 
               return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SliderItem sliderItem , HttpPostedFileBase fileupload_ImageUrl , HttpPostedFileBase fileupload_MobileImageUrl)
        {
            if (ModelState.IsValid)
            {
                if (fileupload_ImageUrl != null)
                {
                    string filename = Path.GetFileName(fileupload_ImageUrl.FileName);
                    string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                         + Path.GetExtension(filename);

                    string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/SliderItem"));
                    Directory.CreateDirectory(uploadsPath);

                    string newFilenameUrl = Path.Combine("/Uploads/SliderItem", newFilename);
                    string physicalFilename = Path.Combine(uploadsPath, newFilename);

                    fileupload_ImageUrl.SaveAs(physicalFilename);
                    sliderItem.ImageUrl = newFilenameUrl;
                }
                if (fileupload_MobileImageUrl != null)
                {
                    string filename = Path.GetFileName(fileupload_MobileImageUrl.FileName);
                    string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                         + Path.GetExtension(filename);

                    string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/SliderItem"));
                    Directory.CreateDirectory(uploadsPath);

                    string newFilenameUrl = Path.Combine("/Uploads/SliderItem", newFilename);
                    string physicalFilename = Path.Combine(uploadsPath, newFilename);

                    fileupload_MobileImageUrl.SaveAs(physicalFilename);
                    sliderItem.MobileImageUrl = newFilenameUrl;
                }
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    sliderItem.CreatorUserId = Convert.ToInt64(idString);
                }

                _service._sliderItem.Add(sliderItem);
 
                return RedirectToAction("Index");
            }

              return View(sliderItem);
        }

        // GET: Admin/SliderItems/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
              SliderItem sliderItem =  _service._sliderItem.GetById(id.Value);
            if (sliderItem == null)
            {
                return HttpNotFound();
            }
            return View(sliderItem);
        }

        // POST: Admin/SliderItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SliderItem sliderItem , HttpPostedFileBase fileupload_ImageUrl , HttpPostedFileBase fileupload_MobileImageUrl)
        {
            if (ModelState.IsValid)
            {
                if (fileupload_ImageUrl != null)
                {
                    string filename = Path.GetFileName(fileupload_ImageUrl.FileName);
                    string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                         + Path.GetExtension(filename);

                    string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/SliderItem"));
                    Directory.CreateDirectory(uploadsPath);

                    string newFilenameUrl = Path.Combine("/Uploads/SliderItem", newFilename);
                    string physicalFilename = Path.Combine(uploadsPath, newFilename);

                    fileupload_ImageUrl.SaveAs(physicalFilename);
                    sliderItem.ImageUrl = newFilenameUrl;
                }
                if (fileupload_MobileImageUrl != null)
                {
                    string filename = Path.GetFileName(fileupload_MobileImageUrl.FileName);
                    string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                         + Path.GetExtension(filename);

                    string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/SliderItem"));
                    Directory.CreateDirectory(uploadsPath);

                    string newFilenameUrl = Path.Combine("/Uploads/SliderItem", newFilename);
                    string physicalFilename = Path.Combine(uploadsPath, newFilename);

                    fileupload_MobileImageUrl.SaveAs(physicalFilename);
                    sliderItem.MobileImageUrl = newFilenameUrl;
                }
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    sliderItem.LastModifierUserId = Convert.ToInt64(idString);
                }
                _service._sliderItem.Update(sliderItem);
 
                return RedirectToAction("Index");
            }
            return View(sliderItem);
        }

        // GET: Admin/SliderItems/Delete/5
        public ActionResult Delete(long? id)
        {   
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               SliderItem sliderItem =  _service._sliderItem.GetById(id.Value);
            if (sliderItem == null)
            {
                return HttpNotFound();
            }
            return View(sliderItem);
        }

        // POST: Admin/SliderItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
                SliderItem sliderItem =  _service._sliderItem.GetById(id.Value);
		       _service._sliderItem.Delete(sliderItem);
 
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                 _service._sliderItem.Dispose();
            }
            base.Dispose(disposing);
        }
        public ActionResult DeleteImageUrl(long id)
        {
            var sliderItem = _service._sliderItem.GetById(id);
            sliderItem.ImageUrl = null;
            _service._sliderItem.Update(sliderItem);
            return Json("success", JsonRequestBehavior.AllowGet);
        }
        public ActionResult DeleteMobileImageUrl(long id)
        {
            var sliderItem = _service._sliderItem.GetById(id);
            sliderItem.MobileImageUrl = null;
            _service._sliderItem.Update(sliderItem);
            return Json("success", JsonRequestBehavior.AllowGet);
        }
    }
}
