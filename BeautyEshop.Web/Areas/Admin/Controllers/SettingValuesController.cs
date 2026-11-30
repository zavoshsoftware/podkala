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
using BeautyEshop.Models.Entities;
using BeautyEshop.Models.Entities.Product;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class SettingValuesController : BaseAdminController
    {

          public SettingValuesController(ServiceCollections service) : base(service)
        {
        }

     
          
         
        // GET: Admin/SettingValues
        public ActionResult Index()
        {
            return View( _service._settingValue.GetAll().OrderByDescending(a=>a.CreationDate).ToList());
        }

        // GET: Admin/SettingValues/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SettingValue settingValue =  _service._settingValue.GetById(id.Value);
            if (settingValue == null)
            {
                return HttpNotFound();
            }
            return View(settingValue);
        }

        // GET: Admin/SettingValues/Create
        public ActionResult Create()
        { 
               return View();
        }

        // POST: Admin/SettingValues/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SettingValue settingValue)
        {
            if (ModelState.IsValid)
            {
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    settingValue.CreatorUserId = Convert.ToInt64(idString);
                }

                _service._settingValue.Add(settingValue);
 
                return RedirectToAction("Index");
            }

              return View(settingValue);
        }

        // GET: Admin/SettingValues/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
              SettingValue settingValue =  _service._settingValue.GetById(id.Value);
            if (settingValue == null)
            {
                return HttpNotFound();
            }
            return View(settingValue);
        }

        // POST: Admin/SettingValues/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SettingValue settingValue)
        {
            if (ModelState.IsValid)
            {
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    settingValue.LastModifierUserId = Convert.ToInt64(idString);
                }
                _service._settingValue.Update(settingValue);
 
                return RedirectToAction("Index");
            }
            return View(settingValue);
        }

        // GET: Admin/SettingValues/Delete/5
        public ActionResult Delete(long? id)
        {   
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               SettingValue settingValue =  _service._settingValue.GetById(id.Value);
            if (settingValue == null)
            {
                return HttpNotFound();
            }
            return View(settingValue);
        }

        // POST: Admin/SettingValues/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
                SettingValue settingValue =  _service._settingValue.GetById(id.Value);
		       _service._settingValue.Delete(settingValue);
 
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                 _service._settingValue.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
