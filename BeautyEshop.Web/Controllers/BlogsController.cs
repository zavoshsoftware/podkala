using BeautyEshop.Models.Entities.Blog;
using BeautyEshop.Models.Entities.Product;
using BeautyEshop.Web.Helpers;
using BeautyEshop.Web.ViewModels.Blog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Configuration;
using System.Web.Http.Results;
using System.Web.Mvc;
using System.Web.UI;

namespace BeautyEshop.Web.Controllers
{
    public class BlogsController : BaseController
    {
        public BlogsController(ServiceCollections service) : base(service)
        {
        }



        [Route("blog/list")]
        public ActionResult ListRedirect()
        {
            return RedirectPermanent("/blog");
        }


        [Route("blog/{urlParam?}")]
        public ActionResult List(string urlParam, int? pageId)
        {
            return View();
        }

        [Route("blog/detail/{urlParam}")]
        public ActionResult Details(string urlParam)
        {
            return View();
        }

        public string ConvertDateToISO8601(DateTime date)
        {
            string dbDateTime = date.ToString();

            // تبدیل رشته به DateTime
            DateTime dateTime = DateTime.ParseExact(dbDateTime, "M/d/yyyy h:mm:ss tt", System.Globalization.CultureInfo.InvariantCulture);

            // تبدیل به فرمت ISO 8601
            string iso8601Date = dateTime.ToString("yyyy-MM-ddTHH:mm:ss.fffK");

            return iso8601Date;
        }
        [HttpPost]
        [Route("blog-api/SubmitComment")]
        public ActionResult SubmitComment(string name, string comment, long blogId)
        {
            BlogComment blogComment = new BlogComment();
            blogComment.Name = name;
            blogComment.Message = comment;
            blogComment.BlogId = blogId;
            if (User.Identity.IsAuthenticated)
            {
                var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
                string idString = identity.FindFirst(System.Security.Claims.ClaimTypes.Name).Value;
                blogComment.CreatorUserId = Convert.ToInt64(idString);
            }
            _service._blogComment.Add(blogComment);
            return Json("success");
        }


        protected string RenderPartialViewToString(ControllerContext context, string viewName, object model)
        {
            if (string.IsNullOrEmpty(viewName))
                viewName = context.RouteData.GetRequiredString("action");

            var viewData = new ViewDataDictionary(model);
            var tempData = new TempDataDictionary();

            using (var sw = new StringWriter())
            {
                var viewResult = ViewEngines.Engines.FindPartialView(context, viewName);
                var viewContext = new ViewContext(context, viewResult.View, viewData, tempData, sw);
                viewResult.View.Render(viewContext, sw);
                viewResult.ViewEngine.ReleaseView(context, viewResult.View);
                return sw.GetStringBuilder().ToString();
            }
        }

    }
}