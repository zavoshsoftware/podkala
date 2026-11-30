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
        private readonly int _blogPagination = Convert.ToInt32(WebConfigurationManager.AppSettings["blogPaginationSize"]);



        [Route("blog/list")]
        public ActionResult ListRedirect()
        {
            return RedirectPermanent("/blog");
        }


        [Route("blog/{urlParam?}")]
        public ActionResult List(string urlParam, int? pageId)
        {
            Helpers.BlogHelper blogHelper = new Helpers.BlogHelper();
            if (pageId == null)
                pageId = 1;
            ViewBag.PageId = pageId;
            List<Models.Entities.Blog.Blog> blogs = new List<Models.Entities.Blog.Blog>();
            Models.Entities.Blog.BlogGroup blogGroup = new Models.Entities.Blog.BlogGroup();
            if (string.IsNullOrEmpty(urlParam))
            {
                blogs = _service._blog.GetActiveEntites().OrderByDescending(c => c.CreationDate).ToList();
                blogGroup = null;
            }
            else
            {
                blogGroup = _service._blogGroup.FirstOrDefault(b => b.UrlParam == urlParam);
                if (blogGroup == null)
                    return HttpNotFound();
                blogs = _service._blog.GetActiveEntites(b => b.BlogGroup != null && b.BlogGroup.UrlParam == urlParam).ToList();
            }

            BlogListViewModel blogListViewModel = new BlogListViewModel();
            int blogInListCount = (int)(_blogPagination);
            int skipBlogCount = (int)(_blogPagination * (pageId - 1));
            blogListViewModel.PageItems = blogHelper.GetPagination(blogs.Count, pageId);
            blogs = blogs.OrderByDescending(c => c.CreationDateStr).Skip(skipBlogCount).Take(blogInListCount).ToList();
            blogListViewModel.Blogs = blogs;
            blogListViewModel.BlogGroup = blogGroup;
            return View(blogListViewModel);
        }

        [Route("blog/detail/{urlParam}")]
        public ActionResult Details(string urlParam)
        {
            BlogDetailsViewModel blogDetailsViewModel = new BlogDetailsViewModel();
            var blog = _service._blog.FirstOrDefault(b => b.UrlParam == urlParam);
            if (blog == null)
                return HttpNotFound();
            var newestBlogs = _service._blog.GetActiveEntites(b => b.Id != blog.Id).OrderByDescending(b => b.CreationDate).Take(3).ToList();
            var mostPopularBlogs = _service._blog.GetActiveEntites(b => b.Id != blog.Id ).OrderByDescending(b => b.Visit).Take(3).ToList();
            var suggestionProducts = _service._product.GetActiveEntites(p => p.IsUpsell &&p.ParentId==null).OrderByDescending(c=>c.CreationDate).Take(3).ToList();
            var blogComments = _service._blogComment.GetActiveEntites(p => p.BlogId == blog.Id).ToList();
            var blogFaqs = _service._blogFaq.GetActiveEntites(p => p.BlogId == blog.Id).ToList();
            blogDetailsViewModel.Blog = blog;
            blogDetailsViewModel.NewestBlogs = newestBlogs;
            blogDetailsViewModel.MostPopularBlogs = mostPopularBlogs;
            blogDetailsViewModel.SuggestionProducts = suggestionProducts;
            blogDetailsViewModel.BlogComments = blogComments;
            blogDetailsViewModel.BlogFaqs = blogFaqs;

            blog.Visit = blog.Visit + 1;
            _service._blog.Update(blog);

            if (string.IsNullOrEmpty(blog.TitleTag))
                ViewBag.Title = blog.Title + " | ژین بیوتی";
            else
                ViewBag.Title = blog.TitleTag;


            ViewBag.Description = blog.MetaDescriptionTag;
          
            ViewBag.CreationDateISO = ConvertDateToISO8601(blog.CreationDate);

            if (blog.LastModifiedDate != null)
                ViewBag.ModifiedDateISO = ConvertDateToISO8601(blog.LastModifiedDate.Value);
            else
                ViewBag.ModifiedDateISO = ViewBag.CreationDateISO;




            var productSliders = new Dictionary<string, string>();

            try
            {
                // decode برای حذف HTML entities
                blog.Body = System.Net.WebUtility.HtmlDecode(blog.Body);

                // پیدا کردن همه کدهای product slider
                var matches = Regex.Matches(blog.Body ?? "", @"\{\{product:([\d\|\s]+)\}\}", RegexOptions.IgnoreCase);

                foreach (Match match in matches)
                {
                    var idsRaw = match.Groups[1].Value;

                    var ids = idsRaw
                        .Split('|', (char)StringSplitOptions.RemoveEmptyEntries)
                        .Select(id => Convert.ToInt64(id.Trim()))
                        .ToList();

                    var products = _service._product.GetActiveEntites(p => ids.Contains(p.Id)).ToList();

                    string renderedHtml = RenderPartialViewToString(ControllerContext, "_ProductSlider", products);

                    productSliders.Add(match.Value, renderedHtml);
                }

                // جایگزینی
                foreach (var kvp in productSliders)
                {
                    blog.Body = blog.Body.Replace(kvp.Key, kvp.Value);
                }
            }


            catch (Exception ex)
            {

            }
            string bodyWithSliders = blog.Body;
            foreach (var item in productSliders)
            {
                bodyWithSliders = bodyWithSliders.Replace(item.Key, item.Value);
            }

            blogDetailsViewModel.BodyWithProductSliders = bodyWithSliders;






            return View(blogDetailsViewModel);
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