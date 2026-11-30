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

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class UsersProductVisitsController : BaseController
    {

          public UsersProductVisitsController(ServiceCollections service) : base(service)
        {
        }

     
          
         
        // GET: Admin/UsersProductVisits
        public ActionResult Index()
        {
 
           var usersProductVisits = _service._usersProductVisit.GetAll();
            return View(usersProductVisits.ToList());
        }

        // GET: Admin/UsersProductVisits/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            UsersProductVisit usersProductVisit =  _service._usersProductVisit.GetById(id.Value);
            if (usersProductVisit == null)
            {
                return HttpNotFound();
            }
            return View(usersProductVisit);
        }

        // GET: Admin/UsersProductVisits/Create
        public ActionResult Create()
        { 
     
 ViewBag.ProductId  = new SelectList(_service._product.GetAll(), "Id", "Title");

  
 ViewBag.UserId  = new SelectList(_service._user.GetAll(), "Id", "PhoneNumber");

            return View();
        }

        // POST: Admin/UsersProductVisits/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,UserId,ProductId,IsActive,CreationDate,CreatorUserId,LastModifierUserId,LastModifiedDate,IsDeleted,DeletionDate,Description")] UsersProductVisit usersProductVisit)
        {
            if (ModelState.IsValid)
            {
				
               
                  _service._usersProductVisit.Add(usersProductVisit);
 
                return RedirectToAction("Index");
            }

    
 ViewBag.ProductId  = new SelectList(_service._product.GetAll(), "Id", "Title");


  
 ViewBag.UserId  = new SelectList(_service._user.GetAll(), "Id", "PhoneNumber");


            return View(usersProductVisit);
        }

        // GET: Admin/UsersProductVisits/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
              UsersProductVisit usersProductVisit =  _service._usersProductVisit.GetById(id.Value);
            if (usersProductVisit == null)
            {
                return HttpNotFound();
            }
            ViewBag.ProductId = new SelectList( _service._product.GetAll(), "Id", "Title", usersProductVisit.ProductId);
            ViewBag.UserId = new SelectList( _service._user.GetAll(), "Id", "PhoneNumber", usersProductVisit.UserId);
            return View(usersProductVisit);
        }

        // POST: Admin/UsersProductVisits/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,UserId,ProductId,IsActive,CreationDate,CreatorUserId,LastModifierUserId,LastModifiedDate,IsDeleted,DeletionDate,Description")] UsersProductVisit usersProductVisit)
        {
            if (ModelState.IsValid)
            {
                  _service._usersProductVisit.Update(usersProductVisit);
 
                return RedirectToAction("Index");
            }
            ViewBag.ProductId = new SelectList( _service._product.GetAll(), "Id", "Title", usersProductVisit.ProductId);
            ViewBag.UserId = new SelectList( _service._user.GetAll(), "Id", "PhoneNumber", usersProductVisit.UserId);
            return View(usersProductVisit);
        }

        // GET: Admin/UsersProductVisits/Delete/5
        public ActionResult Delete(long? id)
        {   
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               UsersProductVisit usersProductVisit =  _service._usersProductVisit.GetById(id.Value);
            if (usersProductVisit == null)
            {
                return HttpNotFound();
            }
            return View(usersProductVisit);
        }

        // POST: Admin/UsersProductVisits/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
                UsersProductVisit usersProductVisit =  _service._usersProductVisit.GetById(id.Value);
		       _service._usersProductVisit.Delete(usersProductVisit);
 
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                 _service._usersProductVisit.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
