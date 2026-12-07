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
using BeautyEshop.Models.Entities.Blog;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class TextItemsController : BaseAdminController
    {

          public TextItemsController(ServiceCollections service) : base(service)
        {
        }

     
          
         
        // GET: Admin/TextItems
        public ActionResult Index()
        {
 
           var textItems = _service._textItem.GetAll();
            return View(textItems.ToList());
        }

        // GET: Admin/TextItems/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TextItem textItem =  _service._textItem.GetById(id.Value);
            if (textItem == null)
            {
                return HttpNotFound();
            }
            return View(textItem);
        }

        // GET: Admin/TextItems/Create
        public ActionResult Create()
        { 
     
 ViewBag.TextTypeId  = new SelectList(_service._textType.GetAll(), "Id", "Title");

            return View();
        }

        // POST: Admin/TextItems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(TextItem textItem ,HttpPostedFileBase fileupload_ImageUrl)
        {
            if (ModelState.IsValid)
            {
                if (fileupload_ImageUrl != null)
                {
                    string filename = Path.GetFileName(fileupload_ImageUrl.FileName);
                    string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                         + Path.GetExtension(filename);

                    string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/TextItem"));
                    Directory.CreateDirectory(uploadsPath);

                    string newFilenameUrl = Path.Combine("/Uploads/TextItem", newFilename);
                    string physicalFilename = Path.Combine(uploadsPath, newFilename);

                    fileupload_ImageUrl.SaveAs(physicalFilename);
                    textItem.ImageUrl = newFilenameUrl;
                }
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    textItem.CreatorUserId = Convert.ToInt64(idString);
                }
                _service._textItem.Add(textItem);
 
                return RedirectToAction("Index");
            }

    
 ViewBag.TextTypeId  = new SelectList(_service._textType.GetAll(), "Id", "Title");


            return View(textItem);
        }

        // GET: Admin/TextItems/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
              TextItem textItem =  _service._textItem.GetById(id.Value);
            if (textItem == null)
            {
                return HttpNotFound();
            }
            ViewBag.TextTypeId = new SelectList( _service._textType.GetAll(), "Id", "Title", textItem.TextTypeId);
            return View(textItem);
        }

        // POST: Admin/TextItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(TextItem textItem, HttpPostedFileBase fileupload_ImageUrl)
        {
            if (ModelState.IsValid)
            {
                if (fileupload_ImageUrl != null)
                {
                    string filename = Path.GetFileName(fileupload_ImageUrl.FileName);
                    string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                         + Path.GetExtension(filename);

                    string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/TextItem"));
                    Directory.CreateDirectory(uploadsPath);

                    string newFilenameUrl = Path.Combine("/Uploads/TextItem", newFilename);
                    string physicalFilename = Path.Combine(uploadsPath, newFilename);

                    fileupload_ImageUrl.SaveAs(physicalFilename);
                    textItem.ImageUrl = newFilenameUrl;
                }
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    textItem.LastModifierUserId = Convert.ToInt64(idString);
                }
                _service._textItem.Update(textItem);
 
                return RedirectToAction("Index");
            }
            ViewBag.TextTypeId = new SelectList( _service._textType.GetAll(), "Id", "Title", textItem.TextTypeId);
            return View(textItem);
        }

        // GET: Admin/TextItems/Delete/5
        public ActionResult Delete(long? id)
        {   
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               TextItem textItem =  _service._textItem.GetById(id.Value);
            if (textItem == null)
            {
                return HttpNotFound();
            }
            return View(textItem);
        }

        // POST: Admin/TextItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
                TextItem textItem =  _service._textItem.GetById(id.Value);
		       _service._textItem.Delete(textItem);
 
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                 _service._textItem.Dispose();
            }
            base.Dispose(disposing);
        }


        public ActionResult DeleteImageUrl(long id)
        {
            var textItem = _service._textItem.GetById(id);
            textItem.ImageUrl = null;
            _service._textItem.Update(textItem);
            return Json("success", JsonRequestBehavior.AllowGet);
        }
    }
}
