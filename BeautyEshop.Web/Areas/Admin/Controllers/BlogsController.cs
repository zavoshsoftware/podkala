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
using BeautyEshop.Models.Entities.Product;
using System.IO;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class BlogsController : BaseAdminController
    {

          public BlogsController(ServiceCollections service) : base(service)
        {
        }

     
          
         
        // GET: Admin/Blogs
        public ActionResult Index()
        {
            if (HttpContext.User.Identity.IsAuthenticated)
            {
                var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                // string role = identity.FindFirst(System.Security.Claims.ClaimTypes.Role).Value;
                //if (identity.Name == "5")
                //{
                //    return Redirect("/accounts/LogOff");
                //}
            }
            var blogs = _service._blog.GetAll().OrderByDescending(c=>c.CreationDate);
            return View(blogs.ToList());
        }

        // GET: Admin/Blogs/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Blog blog =  _service._blog.GetById(id.Value);
            if (blog == null)
            {
                return HttpNotFound();
            }
            return View(blog);
        }

        // GET: Admin/Blogs/Create
        public ActionResult Create()
        { 
     
 ViewBag.BlogGroupId  = new SelectList(_service._blogGroup.GetAll(), "Id", "Title");

            return View();
        }

        // POST: Admin/Blogs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Blog blog ,HttpPostedFileBase fileupload_ImageUrl)
        {
            if (ModelState.IsValid)
            {
                #region Upload and resize image if needed
                if (fileupload_ImageUrl != null)
                {
                    string filename = Path.GetFileName(fileupload_ImageUrl.FileName);
                    string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                         + Path.GetExtension(filename);

                    string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/Blog"));
                    Directory.CreateDirectory(uploadsPath);

                    string newFilenameUrl = Path.Combine("/Uploads/Blog", newFilename);
                    string physicalFilename = Path.Combine(uploadsPath, newFilename);

                    fileupload_ImageUrl.SaveAs(physicalFilename);
                    blog.ImageUrl = newFilenameUrl;
                }
                #endregion
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    blog.CreatorUserId = Convert.ToInt64(idString);
                }
                blog.Visit = 0;
                _service._blog.Add(blog);
 
                return RedirectToAction("Index");
            }

    
 ViewBag.BlogGroupId  = new SelectList(_service._blogGroup.GetAll(), "Id", "Title");


            return View(blog);
        }

        // GET: Admin/Blogs/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
              Blog blog =  _service._blog.GetById(id.Value);
            if (blog == null)
            {
                return HttpNotFound();
            }
            ViewBag.BlogGroupId = new SelectList( _service._blogGroup.GetAll(), "Id", "Title", blog.BlogGroupId);
            return View(blog);
        }

        // POST: Admin/Blogs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Blog blog , HttpPostedFileBase fileupload_ImageUrl)
        {
            if (ModelState.IsValid)
            {
                #region Upload Image

                if (fileupload_ImageUrl != null)
                {
                    string filename = Path.GetFileName(fileupload_ImageUrl.FileName);
                    string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                         + Path.GetExtension(filename);

                    string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/Blog"));
                    Directory.CreateDirectory(uploadsPath);

                    string newFilenameUrl = Path.Combine("/Uploads/Blog", newFilename);
                    string physicalFilename = Path.Combine(uploadsPath, newFilename);

                    fileupload_ImageUrl.SaveAs(physicalFilename);
                    blog.ImageUrl = newFilenameUrl;
                }
                #endregion
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    blog.LastModifierUserId = Convert.ToInt64(idString);
                }

                blog.SitemapLastModified=DateTime.Now;
                
                _service._blog.Update(blog);
 
                return RedirectToAction("Index");
            }
            ViewBag.BlogGroupId = new SelectList( _service._blogGroup.GetAll(), "Id", "Title", blog.BlogGroupId);
            return View(blog);
        }

        // GET: Admin/Blogs/Delete/5
        public ActionResult Delete(long? id)
        {   
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               Blog blog =  _service._blog.GetById(id.Value);
            if (blog == null)
            {
                return HttpNotFound();
            }
            return View(blog);
        }

        // POST: Admin/Blogs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
                Blog blog =  _service._blog.GetById(id.Value);
		       _service._blog.Delete(blog);
 
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                 _service._blog.Dispose();
            }
            base.Dispose(disposing);
        }


        public ActionResult DeleteImageUrl(long id)
        {
            var blog = _service._blog.GetById(id);
            blog.ImageUrl = null;
            _service._blog.Update(blog);
            return Json("success", JsonRequestBehavior.AllowGet);
        }
    }
}
