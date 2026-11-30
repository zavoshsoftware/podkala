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
    public class BlogGroupsController : BaseAdminController
    {

          public BlogGroupsController(ServiceCollections service) : base(service)
        {
        }

     
          
         
        // GET: Admin/BlogGroups
        public ActionResult Index()
        {
            return View( _service._blogGroup.GetAll().OrderByDescending(a=>a.CreationDate).ToList());
        }

        // GET: Admin/BlogGroups/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BlogGroup blogGroup =  _service._blogGroup.GetById(id.Value);
            if (blogGroup == null)
            {
                return HttpNotFound();
            }
            return View(blogGroup);
        }

        // GET: Admin/BlogGroups/Create
        public ActionResult Create()
        { 
               return View();
        }

        // POST: Admin/BlogGroups/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BlogGroup blogGroup)
        {
            if (ModelState.IsValid)
            {

                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    blogGroup.CreatorUserId = Convert.ToInt64(idString);
                }
                _service._blogGroup.Add(blogGroup);
 
                return RedirectToAction("Index");
            }

              return View(blogGroup);
        }

        // GET: Admin/BlogGroups/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
              BlogGroup blogGroup =  _service._blogGroup.GetById(id.Value);
            if (blogGroup == null)
            {
                return HttpNotFound();
            }
            return View(blogGroup);
        }

        // POST: Admin/BlogGroups/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(BlogGroup blogGroup)
        {
            if (ModelState.IsValid)
            {
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    blogGroup.LastModifierUserId = Convert.ToInt64(idString);
                }
                _service._blogGroup.Update(blogGroup);
 
                return RedirectToAction("Index");
            }
            return View(blogGroup);
        }

        // GET: Admin/BlogGroups/Delete/5
        public ActionResult Delete(long? id)
        {   
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               BlogGroup blogGroup =  _service._blogGroup.GetById(id.Value);
            if (blogGroup == null)
            {
                return HttpNotFound();
            }
            return View(blogGroup);
        }

        // POST: Admin/BlogGroups/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
                BlogGroup blogGroup =  _service._blogGroup.GetById(id.Value);
		       _service._blogGroup.Delete(blogGroup);
 
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                 _service._blogGroup.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
