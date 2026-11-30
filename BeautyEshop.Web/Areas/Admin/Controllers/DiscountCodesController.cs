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
using BeautyEshop.Models.Entities.Order;
using BeautyEshop.Models.Entities.Inventory;
using BeautyEshop.Web.Helpers;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class DiscountCodesController : BaseAdminController
    {

          public DiscountCodesController(ServiceCollections service) : base(service)
        {
        }

     
          
         
        // GET: Admin/DiscountCodes
        public ActionResult Index()
        {
 
           var discountCodes = _service._discountcode.GetAll();
            return View(discountCodes.ToList());
        }

        // GET: Admin/DiscountCodes/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DiscountCode discountCode =  _service._discountcode.GetById(id.Value);
            if (discountCode == null)
            {
                return HttpNotFound();
            }
            return View(discountCode);
        }

        // GET: Admin/DiscountCodes/Create
        public ActionResult Create()
        { 
     
 ViewBag.UserId  = new SelectList(_service._user.GetAll(), "Id", "PhoneNumber");

            return View();
        }

        // POST: Admin/DiscountCodes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DiscountCode discountCode , string ExpireDateText)
        {
            if (ModelState.IsValid)
            {
                bool isDiscountCodeExist = IsDiscountCodeExist(discountCode.Code , null);
                if (isDiscountCodeExist == false)
                {
                    if (User.Identity.IsAuthenticated)
                    {
                        var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                        string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                        discountCode.CreatorUserId = Convert.ToInt64(idString);
                    }
                    discountCode.ExpireDate = DateConvertor.ToGregorianDate(ExpireDateText);
                    _service._discountcode.Add(discountCode);

                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("Code", "کاربر گرامی کد وارد شده شما تکراری میباشد");
                    ViewBag.UserId = new SelectList(_service._user.GetAll(), "Id", "PhoneNumber");


                    return View(discountCode);
                }
            }

    
 ViewBag.UserId  = new SelectList(_service._user.GetAll(), "Id", "PhoneNumber");


            return View(discountCode);
        }

        // GET: Admin/DiscountCodes/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
              DiscountCode discountCode =  _service._discountcode.GetById(id.Value);
            if (discountCode == null)
            {
                return HttpNotFound();
            }
            ViewBag.UserId = new SelectList( _service._user.GetAll(), "Id", "PhoneNumber", discountCode.UserId);
            return View(discountCode);
        }

        // POST: Admin/DiscountCodes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(DiscountCode discountCode , string ExpireDateText)
        {
            if (ModelState.IsValid)
            {
                discountCode.ExpireDate = DateConvertor.ToGregorianDate(ExpireDateText);
                bool isDiscountCodeExist = IsDiscountCodeExist(discountCode.Code , discountCode.Id);
                if (isDiscountCodeExist == false)
                {
                    if (User.Identity.IsAuthenticated)
                    {
                        var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                        string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                        discountCode.LastModifierUserId = Convert.ToInt64(idString);
                    }
                    
                    _service._discountcode.Update(discountCode);

                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("Code", "کاربر گرامی کد وارد شده شما تکراری میباشد");
                    ViewBag.UserId = new SelectList(_service._user.GetAll(), "Id", "PhoneNumber");
                    return View(discountCode);
                }
            }
            ViewBag.UserId = new SelectList( _service._user.GetAll(), "Id", "PhoneNumber", discountCode.UserId);
            return View(discountCode);
        }

        // GET: Admin/DiscountCodes/Delete/5
        public ActionResult Delete(long? id)
        {   
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               DiscountCode discountCode =  _service._discountcode.GetById(id.Value);
            if (discountCode == null)
            {
                return HttpNotFound();
            }
            return View(discountCode);
        }

        // POST: Admin/DiscountCodes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
                DiscountCode discountCode =  _service._discountcode.GetById(id.Value);
		       _service._discountcode.Delete(discountCode);
 
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                 _service._discountcode.Dispose();
            }
            base.Dispose(disposing);
        }


        private bool IsDiscountCodeExist(string code , long? discountId)
        {
            if (discountId == null)
            {
                if (_service._discountcode.Any(d => d.Code == code))
                    return true;
                else
                    return false;
            }
            else
            {
                if (_service._discountcode.Any(d => d.Code == code && d.Id!=discountId))
                    return true;
                else
                    return false;
            }
        }
    }
}
