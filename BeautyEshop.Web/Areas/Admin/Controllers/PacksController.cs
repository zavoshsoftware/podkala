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

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class PacksController : BaseController
    {

          public PacksController(ServiceCollections service) : base(service)
        {
        }

     
          
         
        // GET: Admin/Packs
        public ActionResult Index()
        {
            return View( _service._pack.GetAll().OrderByDescending(a=>a.CreationDate).ToList());
        }

        // GET: Admin/Packs/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Pack pack =  _service._pack.GetById(id.Value);
            if (pack == null)
            {
                return HttpNotFound();
            }
            return View(pack);
        }

        // GET: Admin/Packs/Create
        public ActionResult Create()
        { 
               return View();
        }

        // POST: Admin/Packs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Title,Amount,IsActive,CreationDate,CreatorUserId,LastModifierUserId,LastModifiedDate,IsDeleted,DeletionDate,Description")] Pack pack)
        {
            if (ModelState.IsValid)
            {
				
               
                  _service._pack.Add(pack);
 
                return RedirectToAction("Index");
            }

              return View(pack);
        }

        // GET: Admin/Packs/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
              Pack pack =  _service._pack.GetById(id.Value);
            if (pack == null)
            {
                return HttpNotFound();
            }
            return View(pack);
        }

        // POST: Admin/Packs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Title,Amount,IsActive,CreationDate,CreatorUserId,LastModifierUserId,LastModifiedDate,IsDeleted,DeletionDate,Description")] Pack pack)
        {
            if (ModelState.IsValid)
            {
                  _service._pack.Update(pack);
 
                return RedirectToAction("Index");
            }
            return View(pack);
        }

        // GET: Admin/Packs/Delete/5
        public ActionResult Delete(long? id)
        {   
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               Pack pack =  _service._pack.GetById(id.Value);
            if (pack == null)
            {
                return HttpNotFound();
            }
            return View(pack);
        }

        // POST: Admin/Packs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
                Pack pack =  _service._pack.GetById(id.Value);
		       _service._pack.Delete(pack);
 
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                 _service._pack.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
