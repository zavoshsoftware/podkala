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
    public class ProductSpecsController : BaseAdminController
    {

          public ProductSpecsController(ServiceCollections service) : base(service)
        {
        }

     
          
         
        // GET: Admin/ProductSpecs
        public ActionResult Index(long? productId)
        {
            ViewBag.ProductId = productId;
            productId = productId ?? 0;
            var productSpecs = _service._productSpec.GetAll(p => p.ProductId == productId);
            return View(productSpecs.ToList());
        }

        // GET: Admin/ProductSpecs/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ProductSpec productSpec =  _service._productSpec.GetById(id.Value);
            if (productSpec == null)
            {
                return HttpNotFound();
            }
            return View(productSpec);
        }

        // GET: Admin/ProductSpecs/Create
        public ActionResult Create(long? productId)
        { 
     
 ViewBag.ProductId  = new SelectList(_service._product.GetAll(), "Id", "Title",productId);

            return View();
        }

        // POST: Admin/ProductSpecs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductSpec productSpec)
        {
            if (ModelState.IsValid)
            {

                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    productSpec.CreatorUserId = Convert.ToInt64(idString);
                }
                _service._productSpec.Add(productSpec);
 
                return RedirectToAction("Index", new { productId = productSpec.ProductId });
            }

    
 ViewBag.ProductId  = new SelectList(_service._product.GetAll(), "Id", "Title" ,productSpec.ProductId);


            return View(productSpec);
        }

        // GET: Admin/ProductSpecs/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
              ProductSpec productSpec =  _service._productSpec.GetById(id.Value);
            if (productSpec == null)
            {
                return HttpNotFound();
            }
            ViewBag.ProductId = new SelectList( _service._product.GetAll(), "Id", "Title", productSpec.ProductId);
            return View(productSpec);
        }

        // POST: Admin/ProductSpecs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProductSpec productSpec)
        {
            if (ModelState.IsValid)
            {
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    productSpec.LastModifierUserId = Convert.ToInt64(idString);
                }
                _service._productSpec.Update(productSpec);
 
                return RedirectToAction("Index", new { productId = productSpec.ProductId });
            }
            ViewBag.ProductId = new SelectList( _service._product.GetAll(), "Id", "Title", productSpec.ProductId);
            return View(productSpec);
        }

        // GET: Admin/ProductSpecs/Delete/5
        public ActionResult Delete(long? id)
        {   
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               ProductSpec productSpec =  _service._productSpec.GetById(id.Value);
            if (productSpec == null)
            {
                return HttpNotFound();
            }
            return View(productSpec);
        }

        // POST: Admin/ProductSpecs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
                ProductSpec productSpec =  _service._productSpec.GetById(id.Value);
		       _service._productSpec.Delete(productSpec);

            return RedirectToAction("Index", new { productId = productSpec.ProductId });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                 _service._productSpec.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
