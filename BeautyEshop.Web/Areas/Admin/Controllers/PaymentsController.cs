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
using BeautyEshop.Models.Entities.Payment;
using BeautyEshop.Models.Entities.Product;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class PaymentsController : BaseAdminController
    {

          public PaymentsController(ServiceCollections service) : base(service)
        {
        }

     
          
         
        // GET: Admin/Payments
        public ActionResult Index()
        {
 
           var payments = _service._payment.GetAll();
            return View(payments.ToList());
        }

        // GET: Admin/Payments/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Payment payment =  _service._payment.GetById(id.Value);
            if (payment == null)
            {
                return HttpNotFound();
            }
            return View(payment);
        }

        // GET: Admin/Payments/Create
        public ActionResult Create()
        { 
     
 ViewBag.OrderId  = new SelectList(_service._order.GetAll(), "Id", "ReferenceId");

            return View();
        }

        // POST: Admin/Payments/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Payment payment)
        {
            if (ModelState.IsValid)
            {

                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    payment.CreatorUserId = Convert.ToInt64(idString);
                }
                _service._payment.Add(payment);
 
                return RedirectToAction("Index");
            }

    
 ViewBag.OrderId  = new SelectList(_service._order.GetAll(), "Id", "ReferenceId");


            return View(payment);
        }

        // GET: Admin/Payments/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
              Payment payment =  _service._payment.GetById(id.Value);
            if (payment == null)
            {
                return HttpNotFound();
            }
            ViewBag.OrderId = new SelectList( _service._order.GetAll(), "Id", "ReferenceId", payment.OrderId);
            return View(payment);
        }

        // POST: Admin/Payments/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Payment payment)
        {
            if (ModelState.IsValid)
            {
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    payment.LastModifierUserId = Convert.ToInt64(idString);
                }
                _service._payment.Update(payment);
 
                return RedirectToAction("Index");
            }
            ViewBag.OrderId = new SelectList( _service._order.GetAll(), "Id", "ReferenceId", payment.OrderId);
            return View(payment);
        }

        // GET: Admin/Payments/Delete/5
        public ActionResult Delete(long? id)
        {   
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               Payment payment =  _service._payment.GetById(id.Value);
            if (payment == null)
            {
                return HttpNotFound();
            }
            return View(payment);
        }

        // POST: Admin/Payments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
                Payment payment =  _service._payment.GetById(id.Value);
		       _service._payment.Delete(payment);
 
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                 _service._payment.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
