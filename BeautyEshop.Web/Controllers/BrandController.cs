using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BeautyEshop.Web.Controllers
{
    public class BrandController : BaseController
    {
    

        public BrandController(ServiceCollections service) : base(service)
        {
        }
        [Route("brand")]

        public ActionResult List()
        {
            BrandListViewModel result = new BrandListViewModel()
            {
                BrandGroups = _service._brandGroup.GetActiveEntites(c=>c.IsActive).OrderBy(c=>c.Title).ToList()
            };
            return View(result);
        }
    }
}