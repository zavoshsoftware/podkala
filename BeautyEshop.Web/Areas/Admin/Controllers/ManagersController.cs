using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using BeautyEshop.Models.Entities.User;
using Core.Enums;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    // مدیریت کاربران پنل (همه‌ی نقش‌ها به جز مشتری)؛ فقط سوپر ادمین
    [Authorize(Roles = SecurityRole.SuperAdmin)]
    public class ManagersController : BaseAdminController
    {
        private const string FormFields = "PhoneNumber,Password,FirstName,LastName,Email,SecurityRole,IsActive,Description";

        public ManagersController(ServiceCollections service) : base(service)
        {
        }

        public ActionResult Index()
        {
            return View(_service._user.GetAll(c => c.SecurityRole != SecurityRole.Customer)
                .OrderByDescending(a => a.CreationDate).ToList());
        }

        public ActionResult Create()
        {
            return Form(new User { IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = FormFields)] User user)
        {
            Validate(user, null);
            if (ModelState.IsValid)
            {
                var result = _service._user.Add(user);
                if (result.Success)
                    return RedirectToAction("Index");
                ModelState.AddModelError("", "ثبت کاربر انجام نشد.");
            }
            return Form(user);
        }

        public ActionResult Edit(long? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var user = FindManager(id.Value);
            if (user == null)
                return HttpNotFound();
            return Form(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id," + FormFields)] User user)
        {
            var existing = FindManager(user.Id);
            if (existing == null)
                return HttpNotFound();

            Validate(user, existing);
            if (ModelState.IsValid)
            {
                existing.PhoneNumber = user.PhoneNumber;
                // رمز خالی یعنی رمز قبلی بمونه
                if (!string.IsNullOrEmpty(user.Password))
                    existing.Password = user.Password;
                existing.FirstName = user.FirstName;
                existing.LastName = user.LastName;
                existing.Email = user.Email;
                existing.SecurityRole = user.SecurityRole;
                existing.IsActive = user.IsActive;
                existing.Description = user.Description;

                if (_service._user.Update(existing).Success)
                    return RedirectToAction("Index");
                ModelState.AddModelError("", "ثبت تغییرات انجام نشد.");
            }
            return Form(user);
        }

        public ActionResult Delete(long? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var user = FindManager(id.Value);
            if (user == null)
                return HttpNotFound();
            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long id)
        {
            var user = FindManager(id);
            if (user == null)
                return HttpNotFound();
            if (IsCurrentUser(user))
            {
                ModelState.AddModelError("", "نمی‌توانید حساب خودتان را حذف کنید.");
                return View("Delete", user);
            }
            _service._user.Delete(user);
            return RedirectToAction("Index");
        }

        private ActionResult Form(User user)
        {
            var roles = UsersController.GetSecurityRolesList().Where(r => r.Value != SecurityRole.Customer);
            ViewBag.SecurityRoles = new SelectList(roles, "Value", "Text", user.SecurityRole);
            return View(user.Id == 0 ? "Create" : "Edit", user);
        }

        private User FindManager(long id)
        {
            var user = _service._user.GetById(id);
            return user != null && user.SecurityRole != SecurityRole.Customer ? user : null;
        }

        private bool IsCurrentUser(User user)
        {
            return user.Id.ToString() == User.Identity.Name;
        }

        private void Validate(User user, User existing)
        {
            if (string.IsNullOrWhiteSpace(user.PhoneNumber))
                ModelState.AddModelError("PhoneNumber", "شماره همراه (نام کاربری) الزامی است.");
            else if (_service._user.Any(u => u.PhoneNumber == user.PhoneNumber && u.Id != user.Id
                         && u.SecurityRole != SecurityRole.Customer))
                ModelState.AddModelError("PhoneNumber", "مدیر دیگری با این شماره ثبت شده است.");

            if (existing == null && string.IsNullOrWhiteSpace(user.Password))
                ModelState.AddModelError("Password", "رمز عبور الزامی است.");

            if (UsersController.GetSecurityRolesList().All(r => r.Value != user.SecurityRole)
                || user.SecurityRole == SecurityRole.Customer)
                ModelState.AddModelError("SecurityRole", "نقش کاربر را انتخاب کنید.");

            if (user.SecurityRole == SecurityRole.SuperAdmin && !user.IsActive)
                ModelState.AddModelError("IsActive", "مدیر کل را نمی‌شود غیرفعال کرد؛ اول نقش او را تغییر دهید.");

            if (existing != null && IsCurrentUser(existing) && user.SecurityRole != existing.SecurityRole)
                ModelState.AddModelError("SecurityRole", "نمی‌توانید نقش حساب خودتان را تغییر دهید.");
        }
    }
}
