using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BeautyEshop.Models.Entities.Blog;
using BeautyEshop.Models.Entities.Product;
using Helpers;


namespace BeautyEshop.Web.Controllers
{
    //[Authorize(Roles = "SuperAdmin,UltraSuperAdmin")]
    public class SiteMapGeneratorController : BaseController
    {
        public SiteMapGeneratorController(ServiceCollections service) : base(service)
        {
        }
        private string baseUrl = "https://zheenbeauty.com/";


        [Route("seo/sitemap")]
        public ActionResult Sitemap(string language)
        {
            Sitemap sm = new Sitemap();

            StaticPageSiteMap(sm);
            ProductsGroupSiteMap(sm);
            BrandSiteMap(sm);
            ProductsSiteMap(sm);
            BlogSiteMap(sm);
            return new XmlResult(sm);
        }



        public void ProductsSiteMap(Sitemap sm)
        {
            List<Product> products = _service._product.GetActiveEntites(current => current.IsDeleted == false && current.IsActive &&current.ParentId==null).ToList();

            foreach (Product product in products)
            {
                var encoded = HttpUtility.UrlPathEncode(baseUrl + "product/" + product.UrlParam);
                AddToSiteMap(sm, encoded, 0.8D, Location.eChangeFrequency.monthly , product.SitemapLastModified??product.CreationDate);
            }
        }
      

        public void ProductsGroupSiteMap(Sitemap sm)
        {
            List<ProductGroup> productGroups = _service._productGroup.GetActiveEntites(current => current.IsDeleted == false && current.IsActive).ToList();

            foreach (ProductGroup productGroup in productGroups)
            {
                string url=String.Empty;
                
                if (productGroup.ParentId == null)
                {
                    url = baseUrl + "category/" + productGroup.UrlParam;
                    var encoded = HttpUtility.UrlPathEncode(url);
                    AddToSiteMap(sm, encoded, 0.6D, Location.eChangeFrequency.monthly , productGroup.SitemapLastModified ?? productGroup.CreationDate);
                }
                else if (productGroup.Parent.ParentId == null)
                {
                    url =   $"{baseUrl}category/{productGroup.Parent.UrlParam}/{productGroup.UrlParam}";
                    var encoded = HttpUtility.UrlPathEncode(url);
                    AddToSiteMap(sm, encoded, 0.7D, Location.eChangeFrequency.weekly, productGroup.SitemapLastModified ?? productGroup.CreationDate);
                }
                else
                {
                    url = $"{baseUrl}category/{productGroup.Parent.Parent.UrlParam}/{productGroup.Parent.UrlParam}/{productGroup.UrlParam}";
                    var encoded = HttpUtility.UrlPathEncode(url);
                    AddToSiteMap(sm, encoded, 0.8D, Location.eChangeFrequency.weekly, productGroup.SitemapLastModified ?? productGroup.CreationDate);
                }


               
            }
        }
        public void BrandSiteMap(Sitemap sm)
        {
            List<Brand> brands = _service._brand.GetActiveEntites(current => current.IsDeleted == false && current.IsActive).ToList();

            foreach (Brand brand in brands)
            {

               string url = baseUrl + "brand/" + brand.UrlParam;
                 
                var encoded = HttpUtility.UrlPathEncode(url);
                AddToSiteMap(sm, encoded, 0.8D, Location.eChangeFrequency.monthly, brand.SitemapLastModified ?? brand.CreationDate);
            }
        }
        public void BlogSiteMap(Sitemap sm)
        {
            List<Blog> blogs = _service._blog.GetActiveEntites(current => current.IsDeleted == false && current.IsActive).ToList();

            foreach (Blog blog in blogs)
            {

                string url = baseUrl + "blog/detail/" + blog.UrlParam;

                var encoded = HttpUtility.UrlPathEncode(url);
                AddToSiteMap(sm, encoded, 0.7D, Location.eChangeFrequency.monthly , blog.SitemapLastModified ?? blog.CreationDate);
            }
        }


        public void StaticPageSiteMap(Sitemap sm)
        {
            AddToSiteMap(sm, baseUrl, 0.9D, Location.eChangeFrequency.weekly);

            //AddToSiteMap(sm, baseUrl+"/about", 0.5D, Location.eChangeFrequency.yearly);

            AddToSiteMap(sm, baseUrl+ "blog", 0.5D, Location.eChangeFrequency.weekly);
            AddToSiteMap(sm, baseUrl+ "brand", 0.5D, Location.eChangeFrequency.monthly);
        }

        public void AddToSiteMap(Sitemap sm, string url, double? priority, Location.eChangeFrequency frequency , DateTime? lastModified = null)
        {
            if (lastModified == null)
                lastModified = DateTime.UtcNow;
            else
            {
                DateTime parsedDate = DateTime.ParseExact(
                    lastModified.ToString(),
                    "M/d/yyyy h:mm:ss tt",
                    CultureInfo.InvariantCulture
                );

                DateTime utcTime = DateTime.SpecifyKind(parsedDate, DateTimeKind.Local).ToUniversalTime();

                lastModified = utcTime;
            }
            sm.Add(new Location()
            {
                Url = url,
                LastModified = lastModified,
                Priority = priority,
                ChangeFrequency = frequency
            });
        }
    }
}