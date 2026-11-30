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
using BeautyEshop.Models.Entities.Cost;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class CostTypesController : BaseAdminController
    {

          public CostTypesController(ServiceCollections service) : base(service)
        {
        }

     
          
         
        // GET: Admin/CostTypes
        public ActionResult Index()
        {
            return View( _service._costType.GetAll().OrderByDescending(a=>a.CreationDate).ToList());
        }

        // GET: Admin/CostTypes/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CostType costType =  _service._costType.GetById(id.Value);
            if (costType == null)
            {
                return HttpNotFound();
            }
            return View(costType);
        }

        // GET: Admin/CostTypes/Create
        public ActionResult Create()
        { 
               return View();
        }

        // POST: Admin/CostTypes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CostType costType)
        {
            if (ModelState.IsValid)
            {
				
               
                  _service._costType.Add(costType);
 
                return RedirectToAction("Index");
            }

              return View(costType);
        }

        // GET: Admin/CostTypes/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
              CostType costType =  _service._costType.GetById(id.Value);
            if (costType == null)
            {
                return HttpNotFound();
            }
            return View(costType);
        }

        // POST: Admin/CostTypes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CostType costType)
        {
            if (ModelState.IsValid)
            {
                  _service._costType.Update(costType);
 
                return RedirectToAction("Index");
            }
            return View(costType);
        }

        // GET: Admin/CostTypes/Delete/5
        public ActionResult Delete(long? id)
        {   
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               CostType costType =  _service._costType.GetById(id.Value);
            if (costType == null)
            {
                return HttpNotFound();
            }
            return View(costType);
        }

        // POST: Admin/CostTypes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
                CostType costType =  _service._costType.GetById(id.Value);
		       _service._costType.Delete(costType);
 
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                 _service._costType.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
