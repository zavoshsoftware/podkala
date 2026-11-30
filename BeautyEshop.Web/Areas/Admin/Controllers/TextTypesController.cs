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
using BeautyEshop.Models.Entities.Content;
using BeautyEshop.Models.Entities.Blog;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class TextTypesController : BaseAdminController
    {

          public TextTypesController(ServiceCollections service) : base(service)
        {
        }

     
          
         
        // GET: Admin/TextTypes
        public ActionResult Index()
        {
            return View( _service._textType.GetAll().OrderByDescending(a=>a.CreationDate).ToList());
        }

        // GET: Admin/TextTypes/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TextType textType =  _service._textType.GetById(id.Value);
            if (textType == null)
            {
                return HttpNotFound();
            }
            return View(textType);
        }

        // GET: Admin/TextTypes/Create
        public ActionResult Create()
        { 
               return View();
        }

        // POST: Admin/TextTypes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(TextType textType)
        {
            if (ModelState.IsValid)
            {

                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    textType.CreatorUserId = Convert.ToInt64(idString);
                }
                _service._textType.Add(textType);
 
                return RedirectToAction("Index");
            }

              return View(textType);
        }

        // GET: Admin/TextTypes/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
              TextType textType =  _service._textType.GetById(id.Value);
            if (textType == null)
            {
                return HttpNotFound();
            }
            return View(textType);
        }

        // POST: Admin/TextTypes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(TextType textType)
        {
            if (ModelState.IsValid)
            {
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    textType.LastModifierUserId = Convert.ToInt64(idString);
                }
                _service._textType.Update(textType);
 
                return RedirectToAction("Index");
            }
            return View(textType);
        }

        // GET: Admin/TextTypes/Delete/5
        public ActionResult Delete(long? id)
        {   
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               TextType textType =  _service._textType.GetById(id.Value);
            if (textType == null)
            {
                return HttpNotFound();
            }
            return View(textType);
        }

        // POST: Admin/TextTypes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
                TextType textType =  _service._textType.GetById(id.Value);
		       _service._textType.Delete(textType);
 
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                 _service._textType.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
