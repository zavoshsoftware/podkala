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
using Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using BeautyEshop.Models.Entities.Order;
using Helpers;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class UsersController : BaseAdminController
    {

        public UsersController(ServiceCollections service) : base(service)
        {
        }




        // GET: Admin/Users
        public ActionResult Index()
        {
            return View(_service._user.GetAll(c => c.SecurityRole == SecurityRole.Customer).OrderByDescending(a => a.CreationDate).ToList());
        }

        // GET: Admin/Users/Details/5
        public ActionResult FollowBasket(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            User user = _service._user.GetById(id.Value);
            if (user == null)
            {
                return HttpNotFound();
            }

            int userCode = Convert.ToInt32(user.Code);

            Random rnd = new Random();
            userCode = userCode + 5 + rnd.Next(1, 1000);

            DiscountCode discountCode = new DiscountCode()
            {
                Amount = 5,
                AvailableInPromotion = true,
                CreationDate = DateTime.Now,
                ExpireDate = DateTime.Now.AddDays(5),
                IsActive = true,
                IsDeleted = false,
                IsMultiUsing = false,
                IsUsed = false,
                MaxAmount = 1000000000,
                IsPublic = true,
                Code = userCode.ToString()
            };

            _service._discountcode.Add(discountCode);

            _service._smslog.Add(SendSms.SendFollowBasketSms(user.PhoneNumber, userCode.ToString(), user.FullName));

            return RedirectToAction("Index");
        }

        // GET: Admin/Users/Create
        public ActionResult Create()
        {
            ViewBag.SecurityRoles = new SelectList(GetSecurityRolesList(), "Value", "Text");
            return View();
        }

        // POST: Admin/Users/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(User user)
        {
            if (ModelState.IsValid)
            {


                _service._user.Add(user);

                return RedirectToAction("Index");
            }
            ViewBag.SecurityRoles = new SelectList(GetSecurityRolesList(), "Value", "Text", user.SecurityRole);
            return View(user);
        }

        // GET: Admin/Users/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            User user = _service._user.GetById(id.Value);
            if (user == null)
            {
                return HttpNotFound();
            }
            ViewBag.SecurityRoles = new SelectList(GetSecurityRolesList(), "Value", "Text", user.SecurityRole);
            return View(user);
        }

        // POST: Admin/Users/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(User user)
        {
            if (ModelState.IsValid)
            {
                _service._user.Update(user);

                return RedirectToAction("Index");
            }
            ViewBag.SecurityRoles = new SelectList(GetSecurityRolesList(), "Value", "Text", user.SecurityRole);
            return View(user);
        }

        // GET: Admin/Users/Delete/5
        public ActionResult Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            User user = _service._user.GetById(id.Value);
            if (user == null)
            {
                return HttpNotFound();
            }
            return View(user);
        }

        // POST: Admin/Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
            User user = _service._user.GetById(id.Value);
            _service._user.Delete(user);

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _service._user.Dispose();
            }
            base.Dispose(disposing);
        }


        public static List<SelectListItem> GetSecurityRolesList()
        {
            var type = typeof(SecurityRole);
            var fields = type.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);

            return fields.Select(field => new SelectListItem
            {
                Text = field.GetCustomAttribute<DisplayAttribute>()?.Name ?? field.Name,
                Value = (string)field.GetValue(null)
            }).ToList();
        }

    }
}
