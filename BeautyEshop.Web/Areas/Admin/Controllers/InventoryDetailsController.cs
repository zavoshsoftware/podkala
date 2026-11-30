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
using BeautyEshop.Models.Entities.Order;
using BeautyEshop.Web.Helpers;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class InventoryDetailsController : BaseAdminController
    {

        public InventoryDetailsController(ServiceCollections service) : base(service)
        {
        }




        // GET: Admin/InventoryDetails
        public ActionResult Index(long inventoryId)
        {

            var inventoryDetails = _service._inventoryDetail.GetAll(i => i.InventoryId == inventoryId).OrderByDescending(i => i.CreationDate);
            ViewBag.InventoryId = inventoryId;
            return View(inventoryDetails.ToList());
        }

        // GET: Admin/InventoryDetails/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            InventoryDetail inventoryDetail = _service._inventoryDetail.GetById(id.Value);
            if (inventoryDetail == null)
            {
                return HttpNotFound();
            }
            return View(inventoryDetail);
        }

        // GET: Admin/InventoryDetails/Create
        public ActionResult Create(long inventoryId)
        {

            ViewBag.InventoryId = inventoryId;
            ViewBag.InventoryEntryId = new SelectList(_service._inventoryEntry.GetAll(), "Id", "FactorCode");

            return View();
        }

        // POST: Admin/InventoryDetails/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(InventoryDetail inventoryDetail, string TransactionDateText)
        {
            inventoryDetail.TransactionDate = DateConvertor.ToGregorianDate(TransactionDateText);
            inventoryDetail.InventoryDetailType = Core.Enums.InventoryDetailType.Buy;
            if (ModelState.IsValid)
            {

                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    inventoryDetail.CreatorUserId = Convert.ToInt64(idString);
                }
                _service._inventoryDetail.Add(inventoryDetail);

                //update inventory
                var inventory = _service._inventory.GetById(inventoryDetail.InventoryId);
                inventory.Stock += inventoryDetail.Stock;
                _service._inventory.Update(inventory);
                return RedirectToAction("Index", new { inventoryId = inventoryDetail.InventoryId });
            }


            ViewBag.InventoryId = inventoryDetail.InventoryId;
            ViewBag.InventoryEntryId = new SelectList(_service._inventoryEntry.GetAll(), "Id", "FactorCode");

            return View(inventoryDetail);
        }

        // GET: Admin/InventoryDetails/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            InventoryDetail inventoryDetail = _service._inventoryDetail.GetById(id.Value);
            if (inventoryDetail == null)
            {
                return HttpNotFound();
            }
            ViewBag.InventoryId = inventoryDetail.InventoryId;
            ViewBag.InventoryEntryId = new SelectList(_service._inventoryEntry.GetAll(), "Id", "FactorCode" , inventoryDetail.InventoryEntryId);
            return View(inventoryDetail);
        }

        // POST: Admin/InventoryDetails/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(InventoryDetail inventoryDetail, string TransactionDateText)
        {
            inventoryDetail.TransactionDate = DateConvertor.ToGregorianDate(TransactionDateText);
            if (ModelState.IsValid)
            {
                //1:تعداد قبلی این انتیتی
                var oldInventoryDetail = _service._inventoryDetail.GetById(inventoryDetail.Id);
                int oldStock = oldInventoryDetail.Stock;
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    inventoryDetail.LastModifierUserId = Convert.ToInt64(idString);
                }
                _service._inventoryDetail.Update(inventoryDetail);

                //update inventory


                var inventory = _service._inventory.GetById(inventoryDetail.InventoryId);
                if (inventoryDetail.InventoryDetailType == Core.Enums.InventoryDetailType.Buy)
                {

                    int newStock = oldStock - inventoryDetail.Stock;
                    //inventory.Stock += inventoryDetail.Stock;
                    inventory.Stock = inventory.Stock - newStock;
                }
                else
                {
                    int newStock = inventoryDetail.Stock - oldStock;
                    //inventory.Stock -= inventoryDetail.Stock;
                    inventory.Stock = inventory.Stock + newStock;
                }
                _service._inventory.Update(inventory);

                return RedirectToAction("Index", new { inventoryId = inventoryDetail.InventoryId });
            }
            ViewBag.InventoryId = inventoryDetail.InventoryId;
            ViewBag.InventoryEntryId = new SelectList(_service._inventoryEntry.GetAll(), "Id", "FactorCode", inventoryDetail.InventoryEntryId);
            return View(inventoryDetail);
        }

        // GET: Admin/InventoryDetails/Delete/5
        public ActionResult Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            InventoryDetail inventoryDetail = _service._inventoryDetail.GetById(id.Value);
            if (inventoryDetail == null)
            {
                return HttpNotFound();
            }
            return View(inventoryDetail);
        }

        // POST: Admin/InventoryDetails/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
            InventoryDetail inventoryDetail = _service._inventoryDetail.GetById(id.Value);
            _service._inventoryDetail.Delete(inventoryDetail);

            return RedirectToAction("Index", new { inventoryId = inventoryDetail.InventoryId });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _service._inventoryDetail.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
