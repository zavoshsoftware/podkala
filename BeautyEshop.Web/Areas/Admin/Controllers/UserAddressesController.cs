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
using BeautyEshop.Models.Entities.User;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class UserAddressesController : BaseController
    {

          public UserAddressesController(ServiceCollections service) : base(service)
        {
        }

     
          
         
        // GET: Admin/UserAddresses
        public ActionResult Index()
        {
 
           var userAddresses = _service._userAddress.GetAll();
            return View(userAddresses.ToList());
        }

        // GET: Admin/UserAddresses/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            UserAddress userAddress =  _service._userAddress.GetById(id.Value);
            if (userAddress == null)
            {
                return HttpNotFound();
            }
            return View(userAddress);
        }

        // GET: Admin/UserAddresses/Create
        public ActionResult Create()
        { 
     
 ViewBag.CityId  = new SelectList(_service._city.GetAll(), "Id", "Title");

  
 ViewBag.UserId  = new SelectList(_service._user.GetAll(), "Id", "PhoneNumber");

            return View();
        }

        // POST: Admin/UserAddresses/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(UserAddress userAddress)
        {
            if (ModelState.IsValid)
            {
				
               
                  _service._userAddress.Add(userAddress);
 
                return RedirectToAction("Index");
            }

    
 ViewBag.CityId  = new SelectList(_service._city.GetAll(), "Id", "Title");


  
 ViewBag.UserId  = new SelectList(_service._user.GetAll(), "Id", "PhoneNumber");


            return View(userAddress);
        }

        // GET: Admin/UserAddresses/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
              UserAddress userAddress =  _service._userAddress.GetById(id.Value);
            if (userAddress == null)
            {
                return HttpNotFound();
            }
            ViewBag.CityId = new SelectList( _service._city.GetAll(), "Id", "Title", userAddress.CityId);
            ViewBag.UserId = new SelectList( _service._user.GetAll(), "Id", "PhoneNumber", userAddress.UserId);
            return View(userAddress);
        }

        // POST: Admin/UserAddresses/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(UserAddress userAddress)
        {
            if (ModelState.IsValid)
            {
                  _service._userAddress.Update(userAddress);
 
                return RedirectToAction("Index");
            }
            ViewBag.CityId = new SelectList( _service._city.GetAll(), "Id", "Title", userAddress.CityId);
            ViewBag.UserId = new SelectList( _service._user.GetAll(), "Id", "PhoneNumber", userAddress.UserId);
            return View(userAddress);
        }

        // GET: Admin/UserAddresses/Delete/5
        public ActionResult Delete(long? id)
        {   
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               UserAddress userAddress =  _service._userAddress.GetById(id.Value);
            if (userAddress == null)
            {
                return HttpNotFound();
            }
            return View(userAddress);
        }

        // POST: Admin/UserAddresses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
                UserAddress userAddress =  _service._userAddress.GetById(id.Value);
		       _service._userAddress.Delete(userAddress);
 
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                 _service._userAddress.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
