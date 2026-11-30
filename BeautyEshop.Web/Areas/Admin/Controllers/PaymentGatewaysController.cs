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
using BeautyEshop.Models.Entities.Payment;
using BeautyEshop.Models.Entities.Product;
using BeautyEshop.Models.Entities.Blog;
using System.IO;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class PaymentGatewaysController : BaseAdminController
    {

          public PaymentGatewaysController(ServiceCollections service) : base(service)
        {
        }

     
          
         
        // GET: Admin/PaymentGateways
        public ActionResult Index()
        {
            return View( _service._paymentGateway.GetAll().OrderByDescending(a=>a.CreationDate).ToList());
        }

        // GET: Admin/PaymentGateways/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            PaymentGateway paymentGateway =  _service._paymentGateway.GetById(id.Value);
            if (paymentGateway == null)
            {
                return HttpNotFound();
            }
            return View(paymentGateway);
        }

        // GET: Admin/PaymentGateways/Create
        public ActionResult Create()
        { 
               return View();
        }

        // POST: Admin/PaymentGateways/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PaymentGateway paymentGateway , HttpPostedFileBase fileupload_ImageUrl)
        {
            if (ModelState.IsValid)
            {
                #region Upload and resize image if needed
                if (fileupload_ImageUrl != null)
                {
                    string filename = Path.GetFileName(fileupload_ImageUrl.FileName);
                    string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                         + Path.GetExtension(filename);

                    string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/PaymentGateways"));
                    Directory.CreateDirectory(uploadsPath);

                    string newFilenameUrl = Path.Combine("/Uploads/PaymentGateways", newFilename);
                    string physicalFilename = Path.Combine(uploadsPath, newFilename);

                    fileupload_ImageUrl.SaveAs(physicalFilename);
                    paymentGateway.ImageUrl = newFilenameUrl;
                }
                #endregion
                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    paymentGateway.CreatorUserId = Convert.ToInt64(idString);
                }
                _service._paymentGateway.Add(paymentGateway);
 
                return RedirectToAction("Index");
            }

              return View(paymentGateway);
        }

        // GET: Admin/PaymentGateways/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
              PaymentGateway paymentGateway =  _service._paymentGateway.GetById(id.Value);
            if (paymentGateway == null)
            {
                return HttpNotFound();
            }
            return View(paymentGateway);
        }

        // POST: Admin/PaymentGateways/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(PaymentGateway paymentGateway , HttpPostedFileBase fileupload_ImageUrl)
        {
            if (ModelState.IsValid)
            {
                #region Upload and resize image if needed
                if (fileupload_ImageUrl != null)
                {
                    string filename = Path.GetFileName(fileupload_ImageUrl.FileName);
                    string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                         + Path.GetExtension(filename);

                    string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/PaymentGateways"));
                    Directory.CreateDirectory(uploadsPath);

                    string newFilenameUrl = Path.Combine("/Uploads/PaymentGateways", newFilename);
                    string physicalFilename = Path.Combine(uploadsPath, newFilename);

                    fileupload_ImageUrl.SaveAs(physicalFilename);
                    paymentGateway.ImageUrl = newFilenameUrl;
                }
                #endregion

                if (User.Identity.IsAuthenticated)
                {
                    var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                    string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                    paymentGateway.LastModifierUserId = Convert.ToInt64(idString);
                }
                _service._paymentGateway.Update(paymentGateway);
 
                return RedirectToAction("Index");
            }
            return View(paymentGateway);
        }

        // GET: Admin/PaymentGateways/Delete/5
        public ActionResult Delete(long? id)
        {   
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               PaymentGateway paymentGateway =  _service._paymentGateway.GetById(id.Value);
            if (paymentGateway == null)
            {
                return HttpNotFound();
            }
            return View(paymentGateway);
        }

        // POST: Admin/PaymentGateways/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
                PaymentGateway paymentGateway =  _service._paymentGateway.GetById(id.Value);
		       _service._paymentGateway.Delete(paymentGateway);
 
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                 _service._paymentGateway.Dispose();
            }
            base.Dispose(disposing);
        }


        public ActionResult DeleteImageUrl(long id)
        {
            var paymentGateway = _service._paymentGateway.GetById(id);
            paymentGateway.ImageUrl = null;
            _service._paymentGateway.Update(paymentGateway);
            return Json("success", JsonRequestBehavior.AllowGet);
        }
    }
}
