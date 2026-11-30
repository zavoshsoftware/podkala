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

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class ProductTagsController : BaseAdminController
    {

          public ProductTagsController(ServiceCollections service) : base(service)
        {
        }




        // GET: Admin/ProductTags
        public ActionResult Index(long productId)
        {
            ViewBag.Tags = new SelectList(_service._tag.GetAll(), "Id", "Title");
            ViewBag.ProductId = productId;
            ViewBag.ProductTitle = _service._product.GetById(productId).Title;
            var productTags = _service._productTag.GetAll(pt => pt.ProductId == productId).Select(pt => pt.TagId).ToList();
            ViewBag.ProductTags = productTags;
            return View();
        }


        [HttpPost]
        public ActionResult Create(long productId, List<long> selectedTags)
        {
            var existingTags = _service._productTag.GetAll(pt => pt.ProductId == productId).ToList();
            if (selectedTags != null)
            {
                var tagsToDelete = existingTags.Where(et => !selectedTags.Contains(et.TagId)).ToList();
                foreach (var tag in tagsToDelete)
                {
                    _service._productTag.Delete(tag);
                }
                var tagsToAdd = selectedTags.Where(st => !existingTags.Any(et => et.TagId == st)).ToList();
                foreach (var tagId in tagsToAdd)
                {
                    var newProductTag = new ProductTag
                    {
                        ProductId = productId,
                        TagId = tagId
                        ,IsActive = true
                    };
                    _service._productTag.Add(newProductTag);
                }

                return RedirectToAction("Index", new { productId = productId });
            }
            else
            {
                foreach (var tag in existingTags )
                {
                    _service._productTag.Delete(tag);
                }
                return RedirectToAction("Index", new { productId = productId });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                 _service._productTag.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
