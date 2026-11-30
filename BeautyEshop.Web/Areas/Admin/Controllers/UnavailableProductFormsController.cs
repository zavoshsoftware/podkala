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
using BeautyEshop.Models.Entities.Product;
using Helpers;
using BeautyEshop.Web.ViewModels.Admin;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class UnavailableProductFormsController : BaseController
    {

          public UnavailableProductFormsController(ServiceCollections service) : base(service)
        {
        }

     
          
         
        // GET: Admin/UnavailableProductForms
        public ActionResult Index()
        {
            var unavailableProductForms = _service._unavailableProductForm.GetAll().ToList();

            var uniqueProductIds = unavailableProductForms
                .Select(x => x.ProductId)
                .Distinct()
                .ToList();

            var allProducts = _service._product.GetAll().ToList();

            var uniqueProducts = allProducts
                .Where(p => uniqueProductIds.Contains(p.Id))
                .ToList();

            UnavailableProductFormViewModel unavailableProductFormViewModel = new UnavailableProductFormViewModel
            {
                UnavailableProductForms = unavailableProductForms,
                UniqueProducts = uniqueProducts
            };

            return View(unavailableProductFormViewModel);

        }

        // GET: Admin/UnavailableProductForms/Delete/5
        public ActionResult Delete(long? id)
        {   
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
               UnavailableProductForm unavailableProductForm =  _service._unavailableProductForm.GetById(id.Value);
            if (unavailableProductForm == null)
            {
                return HttpNotFound();
            }
            return View(unavailableProductForm);
        }

        // POST: Admin/UnavailableProductForms/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long? id)
        {
                UnavailableProductForm unavailableProductForm =  _service._unavailableProductForm.GetById(id.Value);
		       _service._unavailableProductForm.Delete(unavailableProductForm);
 
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                 _service._unavailableProductForm.Dispose();
            }
            base.Dispose(disposing);
        }
        [HttpPost]
        public ActionResult SendUnavailableProductSms(List<long> selectedProductIds)
        {
            foreach (var selectedId in selectedProductIds)
            {
                var unavailableForms = _service._unavailableProductForm.GetAll(up => up.IsAnswered == false && up.ProductId == selectedId).ToList();
                if (unavailableForms != null && unavailableForms.Count > 0)
                {
                    foreach (var unavailableForm in unavailableForms)
                    {
                        var product = unavailableForm.Product;
                        string productTitle = product.Title;
                        string colorTitle = product.Color?.Title;
                        string urlParam = product.ParentId != null ? product.Parent.UrlParam : product.UrlParam;
                        string url = $"https://zheenBeauty.com/product/{urlParam}";

                        string message = $"کاربر گرامی\n" +
                                         $"موجودی محصول {productTitle}" +
                                         $"{(string.IsNullOrEmpty(colorTitle) ? "" : $" - {colorTitle}")} شارژ شد.\n" +
                                         $"با مراجعه به آدرس زیر می‌توانید اقدام به خرید محصول نمایید.\n\n" +
                                         $"{url}";

                        SendSms.SendCommonSms(unavailableForm.PhoneNumber, message);
                        unavailableForm.IsAnswered = true;
                        _service._unavailableProductForm.Update(unavailableForm);
                    }

                }
            }
            return Json("true");
        }
        [HttpPost]
        public ActionResult SendUnavailableProductSmsToSelectedUsers(List<long> selectedFormIds)
        {
            foreach(var selectedId in selectedFormIds)
            {
                var unavailableForm = _service._unavailableProductForm.GetById(selectedId);
                if (unavailableForm != null)
                {
                    var product = unavailableForm.Product;
                    string productTitle = product.Title;
                    string colorTitle = product.Color?.Title;
                    string urlParam = product.ParentId!=null?product.Parent.UrlParam : product.UrlParam;
                    string url = $"https://zheenBeauty.com/product/{urlParam}";

                    string message = $"کاربر گرامی\n" +
                                     $"موجودی محصول {productTitle}" +
                                     $"{(string.IsNullOrEmpty(colorTitle) ? "" : $" - {colorTitle}")} شارژ شد.\n" +
                                     $"با مراجعه به آدرس زیر می‌توانید اقدام به خرید محصول نمایید.\n\n" +
                                     $"{url}";

                    SendSms.SendCommonSms(unavailableForm.PhoneNumber, message);
                    unavailableForm.IsAnswered = true;
                    _service._unavailableProductForm.Update(unavailableForm);

                }
            }
            return Json("true");
        }

        [HttpGet]
        public ActionResult GetFormsByProductId(long productId)
        {
            var forms = _service._unavailableProductForm
                .GetAll(x => x.ProductId == productId)
                .Select(x => new {
                    x.Id,
                    x.PhoneNumber,
                    x.CreationDateStr,
                    x.IsAnswered,
                    x.IsAnsweredStr
                }).ToList();

            return Json(forms, JsonRequestBehavior.AllowGet);
        }

    }
}
