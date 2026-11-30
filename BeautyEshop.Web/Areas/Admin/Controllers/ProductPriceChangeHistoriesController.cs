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
    public class ProductPriceChangeHistoriesController : BaseAdminController
    {

          public ProductPriceChangeHistoriesController(ServiceCollections service) : base(service)
        {
        }

     
          
         
        // GET: Admin/ProductPriceChangeHistories
        public ActionResult Index()
        {
 
           var productPriceChangeHistories = _service._productPriceChangeHistory.GetAll();
            return View(productPriceChangeHistories.ToList());
        }

        // GET: Admin/ProductPriceChangeHistories/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ProductPriceChangeHistory productPriceChangeHistory =  _service._productPriceChangeHistory.GetById(id.Value);
            if (productPriceChangeHistory == null)
            {
                return HttpNotFound();
            }
            return View(productPriceChangeHistory);
        }

        // GET: Admin/ProductPriceChangeHistories/Create
        public ActionResult Create()
        { 
     
 ViewBag.ProductId  = new SelectList(_service._product.GetAll(), "Id", "Title");

            return View();
        }

        // POST: Admin/ProductPriceChangeHistories/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductPriceChangeHistory productPriceChangeHistory)
        {
            if (ModelState.IsValid)
            {
				
               
                  _service._productPriceChangeHistory.Add(productPriceChangeHistory);
 
                return RedirectToAction("Index");
            }

    
 ViewBag.ProductId  = new SelectList(_service._product.GetAll(), "Id", "Title");


            return View(productPriceChangeHistory);
        }

        // GET: Admin/ProductPriceChangeHistories/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
              ProductPriceChangeHistory productPriceChangeHistory =  _service._productPriceChangeHistory.GetById(id.Value);
            if (productPriceChangeHistory == null)
            {
                return HttpNotFound();
            }
            ViewBag.ProductId = new SelectList( _service._product.GetAll(), "Id", "Title", productPriceChangeHistory.ProductId);
            return View(productPriceChangeHistory);
        }

        // POST: Admin/ProductPriceChangeHistories/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProductPriceChangeHistory productPriceChangeHistory)
        {
            if (ModelState.IsValid)
            {
                  _service._productPriceChangeHistory.Update(productPriceChangeHistory);
 
                return RedirectToAction("Index");
            }
            ViewBag.ProductId = new SelectList( _service._product.GetAll(), "Id", "Title", productPriceChangeHistory.ProductId);
            return View(productPriceChangeHistory);
        }

        // GET: Admin/ProductPriceChangeHistories/Delete/5
        public ActionResult Delete(long? id)
        {   
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               ProductPriceChangeHistory productPriceChangeHistory =  _service._productPriceChangeHistory.GetById(id.Value);
            if (productPriceChangeHistory == null)
            {
                return HttpNotFound();
            }
            return View(productPriceChangeHistory);
        }

        // POST: Admin/ProductPriceChangeHistories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
                ProductPriceChangeHistory productPriceChangeHistory =  _service._productPriceChangeHistory.GetById(id.Value);
		       _service._productPriceChangeHistory.Delete(productPriceChangeHistory);
 
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                 _service._productPriceChangeHistory.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
