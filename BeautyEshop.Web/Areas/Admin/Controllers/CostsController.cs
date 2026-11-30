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
using BeautyEshop.Models.Entities.Cost;
using BeautyEshop.Models.Entities.Order;
using BeautyEshop.Web.Helpers;
using BeautyEshop.Models.Entities.Product;
using System.IO;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class CostsController : BaseAdminController
    {

        public CostsController(ServiceCollections service) : base(service)
        {
        }

        // GET: Admin/Costs
        public ActionResult Index(long? id)
        {
            ViewBag.orderId = id;
            if (id == null)
            {
                var costs = _service._cost.GetAll();
                return View(costs.ToList());
            }
            else
            {
                var costs = _service._cost.GetActiveEntites(c=>c.OrderId==id);
                return View(costs.ToList());
            }
        }

  
        public ActionResult Create(long? id)
        {

            ViewBag.CostTypeId = new SelectList(_service._costType.GetAll(), "Id", "Title");
            ViewBag.OrderId = new SelectList(_service._order.GetAll(), "Id", "Id");

            return View();
        }

        // POST: Admin/Costs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Cost cost, string CostDateText, long? id, HttpPostedFileBase fileupload_Attachment)
        {
            cost.CostDate = DateConvertor.ToGregorianDate(CostDateText);
            if (ModelState.IsValid)
            {
                #region Upload and resize image if needed
                if (fileupload_Attachment != null)
                {
                    string filename = Path.GetFileName(fileupload_Attachment.FileName);
                    string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                         + Path.GetExtension(filename);

                    string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/Cost"));
                    Directory.CreateDirectory(uploadsPath);

                    string newFilenameUrl = Path.Combine("/Uploads/Cost", newFilename);
                    string physicalFilename = Path.Combine(uploadsPath, newFilename);

                    fileupload_Attachment.SaveAs(physicalFilename);
                    cost.Attachment = newFilenameUrl;
                }
                #endregion
                //cost.OrderId = id;
                _service._cost.Add(cost);

                return RedirectToAction("Index",new{id=id});
            }


            ViewBag.CostTypeId = new SelectList(_service._costType.GetAll(), "Id", "Title");
            ViewBag.OrderId = new SelectList(_service._order.GetAll(), "Id", "Id");

            return View(cost);
        }

        // GET: Admin/Costs/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Cost cost = _service._cost.GetById(id.Value);
            if (cost == null)
            {
                return HttpNotFound();
            }
            ViewBag.CostTypeId = new SelectList(_service._costType.GetAll(), "Id", "Title", cost.CostTypeId);
            ViewBag.OrderId = new SelectList(_service._order.GetAll(), "Id", "Id" , cost.OrderId);
            return View(cost);
        }

        // POST: Admin/Costs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Cost cost, string CostDateText, HttpPostedFileBase fileupload_Attachment)
        {
            cost.CostDate = DateConvertor.ToGregorianDate(CostDateText);
            if (ModelState.IsValid)
            {
                #region Upload and resize image if needed
                if (fileupload_Attachment != null)
                {
                    string filename = Path.GetFileName(fileupload_Attachment.FileName);
                    string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                         + Path.GetExtension(filename);

                    string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/Cost"));
                    Directory.CreateDirectory(uploadsPath);

                    string newFilenameUrl = Path.Combine("/Uploads/Cost", newFilename);
                    string physicalFilename = Path.Combine(uploadsPath, newFilename);

                    fileupload_Attachment.SaveAs(physicalFilename);
                    cost.Attachment = newFilenameUrl;
                }
                #endregion
                _service._cost.Update(cost);

                return RedirectToAction("Index");
            }
            ViewBag.CostTypeId = new SelectList(_service._costType.GetAll(), "Id", "Title", cost.CostTypeId);
            ViewBag.OrderId = new SelectList(_service._order.GetAll(), "Id", "Id", cost.OrderId);
            return View(cost);
        }

        // GET: Admin/Costs/Delete/5
        public ActionResult Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Cost cost = _service._cost.GetById(id.Value);
            if (cost == null)
            {
                return HttpNotFound();
            }
            return View(cost);
        }

        // POST: Admin/Costs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
            Cost cost = _service._cost.GetById(id.Value);
            _service._cost.Delete(cost);

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _service._cost.Dispose();
            }
            base.Dispose(disposing);
        }
        public ActionResult DeleteAttachment(long id)
        {
            var cost = _service._cost.GetById(id);
            cost.Attachment = null;
            _service._cost.Update(cost);
            return Json("success", JsonRequestBehavior.AllowGet);
        }
    }
}
