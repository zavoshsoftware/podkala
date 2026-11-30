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
    public class BlogCommentsController : BaseAdminController
    {

          public BlogCommentsController(ServiceCollections service) : base(service)
        {
        }

     
          
         
        // GET: Admin/BlogComments
        public ActionResult Index()
        {
 
           var blogComments = _service._blogComment.GetAll().OrderByDescending(b=>b.CreationDate);
            return View(blogComments.ToList());
        }

        // GET: Admin/BlogComments/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BlogComment blogComment =  _service._blogComment.GetById(id.Value);
            if (blogComment == null)
            {
                return HttpNotFound();
            }
            return View(blogComment);
        }

        // GET: Admin/BlogComments/Create
        public ActionResult Create()
        { 
     
 ViewBag.BlogId  = new SelectList(_service._blog.GetAll(), "Id", "Title");

            return View();
        }

        // POST: Admin/BlogComments/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BlogComment blogComment)
        {
            if (ModelState.IsValid)
            {

                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    blogComment.CreatorUserId = Convert.ToInt64(idString);
                }
                _service._blogComment.Add(blogComment);
 
                return RedirectToAction("Index");
            }

    
 ViewBag.BlogId  = new SelectList(_service._blog.GetAll(), "Id", "Title");


            return View(blogComment);
        }

        // GET: Admin/BlogComments/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
              BlogComment blogComment =  _service._blogComment.GetById(id.Value);
            if (blogComment == null)
            {
                return HttpNotFound();
            }
            ViewBag.BlogId = new SelectList( _service._blog.GetAll(), "Id", "Title", blogComment.BlogId);
            return View(blogComment);
        }

        // POST: Admin/BlogComments/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(BlogComment blogComment)
        {
            if (ModelState.IsValid)
            {

                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    blogComment.LastModifierUserId = Convert.ToInt64(idString);
                }
                _service._blogComment.Update(blogComment);
 
                return RedirectToAction("Index");
            }
            ViewBag.BlogId = new SelectList( _service._blog.GetAll(), "Id", "Title", blogComment.BlogId);
            return View(blogComment);
        }

        // GET: Admin/BlogComments/Delete/5
        public ActionResult Delete(long? id)
        {   
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               BlogComment blogComment =  _service._blogComment.GetById(id.Value);
            if (blogComment == null)
            {
                return HttpNotFound();
            }
            return View(blogComment);
        }

        // POST: Admin/BlogComments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
                BlogComment blogComment =  _service._blogComment.GetById(id.Value);
		       _service._blogComment.Delete(blogComment);
 
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                 _service._blogComment.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
