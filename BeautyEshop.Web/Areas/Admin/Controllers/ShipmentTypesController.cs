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
using BeautyEshop.Models.Entities.Order;
using BeautyEshop.Models.Entities.Product;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class ShipmentTypesController : BaseAdminController
    {

          public ShipmentTypesController(ServiceCollections service) : base(service)
        {
        }

     
          
         
        // GET: Admin/ShipmentTypes
        public ActionResult Index()
        {
            return View( _service._shipmenttype.GetAll().OrderByDescending(a=>a.CreationDate).ToList());
        }

        // GET: Admin/ShipmentTypes/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ShipmentType shipmentType =  _service._shipmenttype.GetById(id.Value);
            if (shipmentType == null)
            {
                return HttpNotFound();
            }
            return View(shipmentType);
        }

        // GET: Admin/ShipmentTypes/Create
        public ActionResult Create()
        { 
               return View();
        }

        // POST: Admin/ShipmentTypes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ShipmentType shipmentType)
        {
            if (ModelState.IsValid)
            {

                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    shipmentType.CreatorUserId = Convert.ToInt64(idString);
                }
                _service._shipmenttype.Add(shipmentType);
 
                return RedirectToAction("Index");
            }

              return View(shipmentType);
        }

        // GET: Admin/ShipmentTypes/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
              ShipmentType shipmentType =  _service._shipmenttype.GetById(id.Value);
            if (shipmentType == null)
            {
                return HttpNotFound();
            }
            return View(shipmentType);
        }

        // POST: Admin/ShipmentTypes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ShipmentType shipmentType)
        {
            if (ModelState.IsValid)
            {
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    shipmentType.LastModifierUserId = Convert.ToInt64(idString);
                }
                _service._shipmenttype.Update(shipmentType);
 
                return RedirectToAction("Index");
            }
            return View(shipmentType);
        }

        // GET: Admin/ShipmentTypes/Delete/5
        public ActionResult Delete(long? id)
        {   
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               ShipmentType shipmentType =  _service._shipmenttype.GetById(id.Value);
            if (shipmentType == null)
            {
                return HttpNotFound();
            }
            return View(shipmentType);
        }

        // POST: Admin/ShipmentTypes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
                ShipmentType shipmentType =  _service._shipmenttype.GetById(id.Value);
		       _service._shipmenttype.Delete(shipmentType);
 
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                 _service._shipmenttype.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
