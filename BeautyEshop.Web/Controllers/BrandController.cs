using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BeautyEshop.Models.Entities.Product;

namespace BeautyEshop.Web.Controllers
{
    public class BrandController : BaseController
    {
    

        public BrandController(ServiceCollections service) : base(service)
        {
        }
        [HttpGet]
        public ActionResult Find(string title)
        {
            var brand = _service._brand.GetActiveEntites(b => b.Title == title || b.TitleEn == title).FirstOrDefault();
            return brand == null ? RedirectToAction("List") : RedirectToAction("ListByBrand", "Products", new { urlParam = brand.UrlParam });
        }

        [Route("brand")]

        public ActionResult List()
        {
            var groups = _service._brandGroup.GetActiveEntites().OrderBy(group => group.Title).ToList();
            var groupIds = groups.Select(group => group.Id).ToList();
            var brands = _service._brand.GetActiveEntites(brand => brand.UrlParam != null
                    && brand.UrlParam.Trim() != "" && brand.UrlParam != "other", new List<string>())
                .OrderBy(brand => brand.Title).ThenBy(brand => brand.Id).ToList();
            var brandsByGroup = brands.ToLookup(brand => brand.BrandGroupId.HasValue
                && groupIds.Contains(brand.BrandGroupId.Value) ? brand.BrandGroupId : null);
            var brandGroups = groups.Where(group => brandsByGroup.Contains(group.Id))
                .Select(group => new BrandGroup { Title = group.Title, Brands = brandsByGroup[group.Id].ToList() }).ToList();
            if (brandsByGroup.Contains(null))
                brandGroups.Add(new BrandGroup { Title = "برندها", Brands = brandsByGroup[null].ToList() });
            return View(new BrandListViewModel { BrandGroups = brandGroups });
        }
    }
}
