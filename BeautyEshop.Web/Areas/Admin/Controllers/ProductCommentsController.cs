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
    public class ProductCommentsController : BaseAdminController
    {

          public ProductCommentsController(ServiceCollections service) : base(service)
        {
        }

     
          
         
        // GET: Admin/ProductComments
        public ActionResult Index()
        {
 
           var productComments = _service._productComment.GetAll(c => !c.IsDeleted)
                .OrderBy(c => c.IsActive).ThenByDescending(c => c.CreationDate);
            return View(productComments.ToList());
        }

        // GET: Admin/ProductComments/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ProductComment productComment =  _service._productComment.GetById(id.Value);
            if (productComment == null)
            {
                return HttpNotFound();
            }
            return View(productComment);
        }

        // GET: Admin/ProductComments/Create
        public ActionResult Create()
        { 
     
 ViewBag.ProductId  = new SelectList(_service._product.GetAll(), "Id", "Title");

            return View();
        }

        // POST: Admin/ProductComments/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductComment productComment)
        {
            if (ModelState.IsValid)
            {

                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    productComment.CreatorUserId = Convert.ToInt64(idString);
                }
                _service._productComment.Add(productComment);
 
                return RedirectToAction("Index");
            }

    
 ViewBag.ProductId  = new SelectList(_service._product.GetAll(), "Id", "Title");


            return View(productComment);
        }

        // GET: Admin/ProductComments/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
              ProductComment productComment =  _service._productComment.GetById(id.Value);
            if (productComment == null)
            {
                return HttpNotFound();
            }
            ViewBag.ProductId = new SelectList( _service._product.GetAll(), "Id", "Title", productComment.ProductId);
            return View(productComment);
        }
   // GET: Admin/ProductComments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Activate(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
              ProductComment productComment =  _service._productComment.GetById(id.Value);
            if (productComment == null)
            {
                return HttpNotFound();
            }

            productComment.IsActive = true;
            productComment.LastModifiedDate=DateTime.Now;
            _service._productComment.Update(productComment);
            ViewBag.ProductId = new SelectList( _service._product.GetAll(), "Id", "Title", productComment.ProductId);
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeActive(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
              ProductComment productComment =  _service._productComment.GetById(id.Value);
            if (productComment == null)
            {
                return HttpNotFound();
            }

            productComment.IsActive = false;
            productComment.LastModifiedDate=DateTime.Now;
            _service._productComment.Update(productComment);
            ViewBag.ProductId = new SelectList( _service._product.GetAll(), "Id", "Title", productComment.ProductId);
            return RedirectToAction("Index");
        }

        // POST: Admin/ProductComments/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProductComment productComment)
        {
            if (ModelState.IsValid)
            {
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    productComment.LastModifierUserId = Convert.ToInt64(idString);
                }
                _service._productComment.Update(productComment);
 
                return RedirectToAction("Index");
            }
            ViewBag.ProductId = new SelectList( _service._product.GetAll(), "Id", "Title", productComment.ProductId);
            return View(productComment);
        }

        // GET: Admin/ProductComments/Delete/5
        public ActionResult Delete(long? id)
        {   
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               ProductComment productComment =  _service._productComment.GetById(id.Value);
            if (productComment == null)
            {
                return HttpNotFound();
            }
            return View(productComment);
        }

        // POST: Admin/ProductComments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
                ProductComment productComment =  _service._productComment.GetById(id.Value);
		       _service._productComment.Delete(productComment);
 
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                 _service._productComment.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
