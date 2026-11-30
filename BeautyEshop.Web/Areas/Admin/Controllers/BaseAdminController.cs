using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class BaseAdminController : BaseController
    {
        public BaseAdminController(ServiceCollections service) : base(service)
        {
           
        }
    }
}