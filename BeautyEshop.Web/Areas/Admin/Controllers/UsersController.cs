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




        private const string EditableFields = "PhoneNumber,Password,FirstName,LastName,Email,WalletAmount,Code,IsActive,Description";

        private User FindCustomer(long id)
        {
            var user = _service._user.GetById(id);
            return user != null && user.SecurityRole == SecurityRole.Customer ? user : null;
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
            User user = FindCustomer(id.Value);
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

        // این بخش فقط برای مشتری‌هاست؛ نقش کاربر از فرم گرفته نمی‌شه. مدیران در ManagersController ساخته می‌شن
        // GET: Admin/Users/Create
        public ActionResult Create()
        {
            return View(new User { IsActive = true });
        }

        // POST: Admin/Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = EditableFields)] User user)
        {
            if (ModelState.IsValid)
            {
                user.SecurityRole = SecurityRole.Customer;
                _service._user.Add(user);

                return RedirectToAction("Index");
            }
            return View(user);
        }

        // GET: Admin/Users/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            User user = FindCustomer(id.Value);
            if (user == null)
            {
                return HttpNotFound();
            }
            return View(user);
        }

        // POST: Admin/Users/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id," + EditableFields)] User user)
        {
            var existing = FindCustomer(user.Id);
            if (existing == null)
            {
                return HttpNotFound();
            }
            if (ModelState.IsValid)
            {
                // فقط فیلدهای همین فرم عوض می‌شن تا بقیه‌ی اطلاعات مشتری پاک نشه
                existing.PhoneNumber = user.PhoneNumber;
                existing.Password = user.Password;
                existing.FirstName = user.FirstName;
                existing.LastName = user.LastName;
                existing.Email = user.Email;
                existing.WalletAmount = user.WalletAmount;
                existing.Code = user.Code;
                existing.IsActive = user.IsActive;
                existing.Description = user.Description;
                _service._user.Update(existing);

                return RedirectToAction("Index");
            }
            return View(user);
        }

        // GET: Admin/Users/Delete/5
        public ActionResult Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            User user = FindCustomer(id.Value);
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
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            User user = FindCustomer(id.Value);
            if (user == null)
            {
                return HttpNotFound();
            }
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
