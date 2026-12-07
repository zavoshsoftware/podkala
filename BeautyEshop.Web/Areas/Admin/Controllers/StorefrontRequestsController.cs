using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class StorefrontRequestsController : BaseAdminController
    {
        private const int PageSize = 50;

        public StorefrontRequestsController(ServiceCollections service) : base(service)
        {
        }

        [HttpGet]
        public ActionResult Index(bool? wholesale, int page = 1)
        {
            var query = _service._storefrontRequest.GetActiveEntites(
                request => wholesale == null || request.IsWholesale == wholesale, new List<string>());
            var total = query.Count();
            var lastPage = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
            page = Math.Min(lastPage, Math.Max(1, page));

            ViewBag.Wholesale = wholesale;
            ViewBag.Page = page;
            ViewBag.LastPage = lastPage;

            var requests = query.OrderByDescending(request => request.Id)
                .Skip((page - 1) * PageSize).Take(PageSize).ToList();
            return View(requests);
        }
    }
}
