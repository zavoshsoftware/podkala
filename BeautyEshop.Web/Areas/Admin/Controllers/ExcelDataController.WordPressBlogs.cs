using BeautyEshop.Models;
using BeautyEshop.Models.Entities.Blog;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml;
using System.Xml.Linq;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public partial class ExcelDataController
    {
        private static readonly XNamespace WordPress = "http://wordpress.org/export/1.2/";
        private static readonly XNamespace PostContent = "http://purl.org/rss/1.0/modules/content/";
        private static readonly XNamespace PostExcerpt = "http://wordpress.org/export/1.2/excerpt/";
        private const string ArticlePrefix = "wp-podkala-";

        [HttpGet]
        public ActionResult ImportWordPressBlogs()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ImportWordPressBlogs(HttpPostedFileBase xmlFile, string operation)
        {
            if (xmlFile == null || xmlFile.ContentLength <= 0 || xmlFile.ContentLength > 4 * 1024 * 1024 ||
                !String.Equals(Path.GetExtension(xmlFile.FileName), ".xml", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("", "فایل XML وردپرس را با حجم حداکثر ۴ مگابایت انتخاب کنید.");
                return View();
            }

            try
            {
                var images = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var articles = ReadWordPressBlogs(xmlFile.InputStream, path => Url.Content(path), images);
                ViewBag.MissingImages = images.Where(path => !System.IO.File.Exists(Server.MapPath(path))).OrderBy(path => path).ToList();

                using (var db = new DatabaseContext())
                using (var transaction = operation == "import" ? db.Database.BeginTransaction(IsolationLevel.Serializable) : null)
                {
                    var existing = db.Blogs.Where(b => b.UrlParam.StartsWith(ArticlePrefix)).ToLookup(b => b.UrlParam);
                    var groups = db.BlogGroups.Where(g => !g.IsDeleted && g.IsActive).ToList();
                    foreach (var source in articles)
                    {
                        var matches = existing[source.UrlParam];
                        if (matches.Count() > 1 || matches.Any(b => b.IsDeleted))
                            throw new InvalidDataException("شناسهٔ تکراری یا حذف‌شده در مقصد برای مقالهٔ «" + source.Title + "».");
                    }

                    var newCount = articles.Count(b => !existing.Contains(b.UrlParam));
                    ViewBag.NewCount = newCount;
                    ViewBag.UpdateCount = articles.Count - newCount;
                    if (transaction == null) return View();

                    foreach (var source in articles)
                    {
                        var group = groups.FirstOrDefault(g => g.Title == source.BlogGroup.Title);
                        if (group == null)
                        {
                            group = source.BlogGroup;
                            groups.Add(group);
                            db.BlogGroups.Add(group);
                        }

                        var article = existing[source.UrlParam].FirstOrDefault();
                        if (article == null)
                        {
                            article = new Blog { UrlParam = source.UrlParam };
                            db.Blogs.Add(article);
                        }
                        else article.LastModifiedDate = DateTime.Now;

                        article.BlogGroup = group;
                        article.Title = source.Title;
                        article.Body = source.Body;
                        article.Summary = source.Summary;
                        article.TitleTag = source.TitleTag;
                        article.MetaDescriptionTag = source.MetaDescriptionTag;
                        article.ImageUrl = source.ImageUrl;
                        article.IsActive = source.IsActive;
                        article.CreationDate = source.CreationDate;
                        article.SitemapLastModified = DateTime.Now;
                    }
                    db.SaveChanges();
                    transaction.Commit();
                    ViewBag.Successful = true;
                }
            }
            catch (XmlException)
            {
                ModelState.AddModelError("", "ساختار فایل XML معتبر نیست.");
            }
            catch (InvalidDataException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
            return View();
        }

        private static List<Blog> ReadWordPressBlogs(Stream stream, Func<string, string> localUrl, HashSet<string> images)
        {
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 4194304 };
            XDocument document;
            using (var reader = XmlReader.Create(stream, settings))
                document = XDocument.Load(reader);

            var channel = document.Root?.Element("channel");
            if (channel == null) throw new InvalidDataException("فایل خروجی وردپرس قابل شناسایی نیست.");
            var items = channel.Elements("item");
            var attachments = items.Where(i => (string)i.Element(WordPress + "post_type") == "attachment")
                .ToLookup(i => (string)i.Element(WordPress + "post_id"));
            var articles = new List<Blog>();
            var ids = new HashSet<long>();
            foreach (var item in items.Where(i => (string)i.Element(WordPress + "post_type") == "post"))
            {
                long id;
                if (!long.TryParse((string)item.Element(WordPress + "post_id"), NumberStyles.None, CultureInfo.InvariantCulture, out id) ||
                    id <= 0 || !ids.Add(id))
                    throw new InvalidDataException("شناسهٔ یکی از نوشته‌ها نامعتبر یا تکراری است.");

                var title = ((string)item.Element("title") ?? "").Trim();
                DateTime published;
                if (title.Length == 0 || !DateTime.TryParseExact((string)item.Element(WordPress + "post_date"), "yyyy-MM-dd HH:mm:ss",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out published))
                    throw new InvalidDataException("عنوان یا تاریخ نوشتهٔ " + id + " معتبر نیست.");

                var metadata = item.Elements(WordPress + "postmeta").ToLookup(m => (string)m.Element(WordPress + "meta_key"),
                    m => (string)m.Element(WordPress + "meta_value"));
                Func<string, string> imagePath = url =>
                {
                    var path = localUrl(WordPressImagePath(url, id));
                    images.Add(path);
                    return path;
                };
                var thumbnail = metadata["_thumbnail_id"].FirstOrDefault();
                string cover = null;
                if (!String.IsNullOrEmpty(thumbnail) && thumbnail != "0")
                {
                    var media = attachments[thumbnail].ToList();
                    if (media.Count != 1) throw new InvalidDataException("پیوست تصویر شاخص نوشتهٔ " + id + " در XML پیدا نشد یا تکراری است.");
                    cover = imagePath((string)media[0].Element(WordPress + "attachment_url"));
                }

                var body = ReadArticleBody((string)item.Element(PostContent + "encoded"), imagePath, id);
                var summary = (string)item.Element(PostExcerpt + "encoded");
                if (String.IsNullOrWhiteSpace(summary)) summary = metadata["_yoast_wpseo_metadesc"].FirstOrDefault();
                if (String.IsNullOrWhiteSpace(summary)) summary = body.Value.Trim();
                if (String.IsNullOrWhiteSpace(summary)) summary = title;
                var category = item.Elements("category").FirstOrDefault(c => (string)c.Attribute("domain") == "category");
                var groupTitle = category?.Value.Trim();
                if (String.IsNullOrWhiteSpace(groupTitle)) groupTitle = "مقالات";
                var slug = ArticlePrefix + id.ToString(CultureInfo.InvariantCulture);
                articles.Add(new Blog
                {
                    UrlParam = slug, Title = title, CreationDate = published, ImageUrl = cover,
                    BlogGroup = new BlogGroup { Title = groupTitle, Summary = groupTitle, UrlParam = "group-" + slug, CreationDate = published, IsActive = true },
                    Summary = summary.Length > 500 ? summary.Substring(0, 500) : summary,
                    Body = String.Concat(body.Nodes().Select(n => n.ToString(SaveOptions.DisableFormatting))),
                    TitleTag = metadata["_yoast_wpseo_title"].FirstOrDefault(),
                    MetaDescriptionTag = metadata["_yoast_wpseo_metadesc"].FirstOrDefault(),
                    IsActive = (string)item.Element(WordPress + "status") == "publish" &&
                        String.IsNullOrEmpty((string)item.Element(WordPress + "post_password"))
                });
            }
            if (articles.Count == 0) throw new InvalidDataException("هیچ نوشته‌ای در فایل وردپرس پیدا نشد.");
            return articles;
        }

        private static XElement ReadArticleBody(string html, Func<string, string> imagePath, long id)
        {
            if (String.IsNullOrWhiteSpace(html)) throw new InvalidDataException("متن نوشتهٔ " + id + " خالی است.");
            XElement body;
            try
            {
                body = XElement.Parse("<article>" + html.Replace("&nbsp;", "&#160;") + "</article>", LoadOptions.PreserveWhitespace);
            }
            catch (XmlException)
            {
                throw new InvalidDataException("ساختار HTML متن نوشتهٔ " + id + " قابل خواندن نیست.");
            }
            var allowed = new HashSet<string>("p br h1 h2 h3 h4 h5 h6 strong b em i a img ol ul li blockquote table tbody thead tr th td".Split(' '));
            foreach (var node in body.DescendantNodes().Where(n => !(n is XElement) && !(n is XText)).ToList())
                node.Remove();
            foreach (var cdata in body.DescendantNodes().OfType<XCData>().ToList())
                cdata.ReplaceWith(new XText(cdata.Value));
            foreach (var element in body.Descendants().Reverse().ToList())
            {
                if (element.Name.Namespace != XNamespace.None || !allowed.Contains(element.Name.LocalName))
                {
                    element.ReplaceWith(element.Nodes().ToList());
                    continue;
                }
                var href = (string)element.Attribute("href");
                var src = (string)element.Attribute("src");
                var alt = (string)element.Attribute("alt");
                element.RemoveAttributes();
                Uri link;
                if (element.Name == "a" && Uri.TryCreate(href, UriKind.Absolute, out link) && (link.Scheme == "https" || link.Scheme == "http"))
                    element.SetAttributeValue("href", link.AbsoluteUri);
                if (element.Name == "img")
                {
                    element.SetAttributeValue("src", imagePath(src));
                    element.SetAttributeValue("alt", alt ?? "");
                }
            }
            return body;
        }
    }
}
