using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BeautyEshop.Redirect.Controllers
{
    public class HomeController : Controller
    {
        [Route("r/{id:int}")]
        public ActionResult Redirect(int id)
        {
            if (id == 1)
                return RedirectPermanent(
                    "https://zheenbeauty.com/category/skin-care/face-care/sun-block-sun-protecter");

            if (id == 2)
                return RedirectPermanent(
                    "https://zheenbeauty.com/sale");

            if (id == 3)
                return RedirectPermanent(
                    "https://zheenbeauty.com/tag/4");
            return Redirect(
                "https://zheenbeauty.com");
        }


        public ActionResult Index()
        {
            return Redirect(
                "https://zheenbeauty.com");
        }
    }
}