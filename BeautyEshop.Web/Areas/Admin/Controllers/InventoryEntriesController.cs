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
using BeautyEshop.Models.Entities.Inventory;
using BeautyEshop.Models.Entities.Cost;
using BeautyEshop.Web.Helpers;
using System.IO;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class InventoryEntriesController : BaseAdminController
    {

          public InventoryEntriesController(ServiceCollections service) : base(service)
        {
        }

     
          
         
        // GET: Admin/InventoryEntries
        public ActionResult Index()
        {
            return View( _service._inventoryEntry.GetAll().OrderByDescending(a=>a.CreationDate).ToList());
        }

        // GET: Admin/InventoryEntries/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            InventoryEntry inventoryEntry =  _service._inventoryEntry.GetById(id.Value);
            if (inventoryEntry == null)
            {
                return HttpNotFound();
            }
            return View(inventoryEntry);
        }

        // GET: Admin/InventoryEntries/Create
        public ActionResult Create()
        { 
               return View();
        }

        // POST: Admin/InventoryEntries/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(InventoryEntry inventoryEntry, string FactorDateText, HttpPostedFileBase fileupload_FactorAttachment, HttpPostedFileBase fileupload_PaymentAttachment)
        {
            if(!string.IsNullOrEmpty(FactorDateText))
                inventoryEntry.FactorDate = DateConvertor.ToGregorianDate(FactorDateText);
            #region Upload and resize image if needed
            if (fileupload_FactorAttachment != null)
            {
                string filename = Path.GetFileName(fileupload_FactorAttachment.FileName);
                string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                     + Path.GetExtension(filename);

                string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/InventoryEntry"));
                Directory.CreateDirectory(uploadsPath);

                string newFilenameUrl = Path.Combine("/Uploads/InventoryEntry", newFilename);
                string physicalFilename = Path.Combine(uploadsPath, newFilename);

                fileupload_FactorAttachment.SaveAs(physicalFilename);
                inventoryEntry.FactorAttachment = newFilenameUrl;
            }
            #endregion
            #region Upload and resize image if needed
            if (fileupload_PaymentAttachment != null)
            {
                string filename = Path.GetFileName(fileupload_PaymentAttachment.FileName);
                string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                     + Path.GetExtension(filename);

                string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/InventoryEntry"));
                Directory.CreateDirectory(uploadsPath);

                string newFilenameUrl = Path.Combine("/Uploads/InventoryEntry", newFilename);
                string physicalFilename = Path.Combine(uploadsPath, newFilename);

                fileupload_PaymentAttachment.SaveAs(physicalFilename);
                inventoryEntry.PaymentAttachment = newFilenameUrl;
            }
            #endregion
            //if (string.IsNullOrEmpty(inventoryEntry.FactorAttachment))
            //    ModelState.AddModelError("FactorAttachment", "لطفاً تصویر فاکتور را وارد کنید");

            //if (string.IsNullOrEmpty(inventoryEntry.PaymentAttachment))
            //    ModelState.AddModelError("PaymentAttachment", "لطفاً تصویر رسید را وارد کنید");
            if (ModelState.IsValid)
            {


                _service._inventoryEntry.Add(inventoryEntry);
 
                return RedirectToAction("Index");
            }

              return View(inventoryEntry);
        }

        // GET: Admin/InventoryEntries/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
              InventoryEntry inventoryEntry =  _service._inventoryEntry.GetById(id.Value);
            if (inventoryEntry == null)
            {
                return HttpNotFound();
            }
            return View(inventoryEntry);
        }

        // POST: Admin/InventoryEntries/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(InventoryEntry inventoryEntry, string FactorDateText, HttpPostedFileBase fileupload_FactorAttachment, HttpPostedFileBase fileupload_PaymentAttachment)
        {
            if (!string.IsNullOrEmpty(FactorDateText))
                inventoryEntry.FactorDate = DateConvertor.ToGregorianDate(FactorDateText);
            #region Upload and resize image if needed
            if (fileupload_FactorAttachment != null)
            {
                string filename = Path.GetFileName(fileupload_FactorAttachment.FileName);
                string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                     + Path.GetExtension(filename);

                string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/InventoryEntry"));
                Directory.CreateDirectory(uploadsPath);

                string newFilenameUrl = Path.Combine("/Uploads/InventoryEntry", newFilename);
                string physicalFilename = Path.Combine(uploadsPath, newFilename);

                fileupload_FactorAttachment.SaveAs(physicalFilename);
                inventoryEntry.FactorAttachment = newFilenameUrl;
            }
            #endregion
            #region Upload and resize image if needed
            if (fileupload_PaymentAttachment != null)
            {
                string filename = Path.GetFileName(fileupload_PaymentAttachment.FileName);
                string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                     + Path.GetExtension(filename);

                string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/InventoryEntry"));
                Directory.CreateDirectory(uploadsPath);

                string newFilenameUrl = Path.Combine("/Uploads/InventoryEntry", newFilename);
                string physicalFilename = Path.Combine(uploadsPath, newFilename);

                fileupload_PaymentAttachment.SaveAs(physicalFilename);
                inventoryEntry.PaymentAttachment = newFilenameUrl;
            }
            #endregion
            //if (string.IsNullOrEmpty(inventoryEntry.FactorAttachment))
            //    ModelState.AddModelError("FactorAttachment", "لطفاً تصویر فاکتور را وارد کنید");

            //if (string.IsNullOrEmpty(inventoryEntry.PaymentAttachment))
            //    ModelState.AddModelError("PaymentAttachment", "لطفاً تصویر رسید را وارد کنید");
            if (ModelState.IsValid)
            {
                  _service._inventoryEntry.Update(inventoryEntry);
 
                return RedirectToAction("Index");
            }
            return View(inventoryEntry);
        }

        // GET: Admin/InventoryEntries/Delete/5
        public ActionResult Delete(long? id)
        {   
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               InventoryEntry inventoryEntry =  _service._inventoryEntry.GetById(id.Value);
            if (inventoryEntry == null)
            {
                return HttpNotFound();
            }
            return View(inventoryEntry);
        }

        // POST: Admin/InventoryEntries/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
                InventoryEntry inventoryEntry =  _service._inventoryEntry.GetById(id.Value);
		       _service._inventoryEntry.Delete(inventoryEntry);
 
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                 _service._inventoryEntry.Dispose();
            }
            base.Dispose(disposing);
        }

        public ActionResult DeleteFactorAttachment(long id)
        {
            var inventoryEntry = _service._inventoryEntry.GetById(id);
            inventoryEntry.FactorAttachment = null;
            _service._inventoryEntry.Update(inventoryEntry);
            return Json("success", JsonRequestBehavior.AllowGet);
        }

        public ActionResult DeletePaymentAttachment(long id)
        {
            var inventoryEntry = _service._inventoryEntry.GetById(id);
            inventoryEntry.PaymentAttachment = null;
            _service._inventoryEntry.Update(inventoryEntry);
            return Json("success", JsonRequestBehavior.AllowGet);
        }
    }
}
