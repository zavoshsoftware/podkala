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
using BeautyEshop.Models.Entities.Blog;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class BlogFaqsController : BaseAdminController
    {

          public BlogFaqsController(ServiceCollections service) : base(service)
        {
        }

     
          
         
        // GET: Admin/BlogFaqs
        public ActionResult Index(long id)
        {
 
           var blogFaqs = _service._blogFaq.GetAll(bf=>bf.BlogId == id);
            ViewBag.Id = id;
            return View(blogFaqs.ToList());
        }

        // GET: Admin/BlogFaqs/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BlogFaq blogFaq =  _service._blogFaq.GetById(id.Value);
            if (blogFaq == null)
            {
                return HttpNotFound();
            }
            return View(blogFaq);
        }

        // GET: Admin/BlogFaqs/Create
        public ActionResult Create(long id)
        { 
     
 ViewBag.Id  = id;

            return View();
        }

        // POST: Admin/BlogFaqs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BlogFaq blogFaq)
        {
            if (ModelState.IsValid)
            {
				
               
                  _service._blogFaq.Add(blogFaq);
 
                return RedirectToAction("Index" , new {id = blogFaq.BlogId});
            }

    
 ViewBag.Id  = blogFaq.BlogId;


            return View(blogFaq);
        }

        // GET: Admin/BlogFaqs/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
              BlogFaq blogFaq =  _service._blogFaq.GetById(id.Value);
            if (blogFaq == null)
            {
                return HttpNotFound();
            }
            ViewBag.Id = blogFaq.BlogId;
            return View(blogFaq);
        }

        // POST: Admin/BlogFaqs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(BlogFaq blogFaq)
        {
            if (ModelState.IsValid)
            {
                  _service._blogFaq.Update(blogFaq);
 
                return RedirectToAction("Index" , new {id = blogFaq.BlogId});
            }
            ViewBag.Id = blogFaq.BlogId;
            return View(blogFaq);
        }

        // GET: Admin/BlogFaqs/Delete/5
        public ActionResult Delete(long? id)
        {   
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               BlogFaq blogFaq =  _service._blogFaq.GetById(id.Value);
            if (blogFaq == null)
            {
                return HttpNotFound();
            }
            return View(blogFaq);
        }

        // POST: Admin/BlogFaqs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
                BlogFaq blogFaq =  _service._blogFaq.GetById(id.Value);
		       _service._blogFaq.Delete(blogFaq);
 
            return RedirectToAction("Index" , new {id = blogFaq.BlogId});
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                 _service._blogFaq.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
