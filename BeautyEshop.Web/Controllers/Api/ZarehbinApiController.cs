using Api_ViewModels;
using BeautyEshop.Models.Entities.Product;
using BeautyEshop.Web.Controllers.Api;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

[RoutePrefix("api")]
public class ZarehbinApiController : BaseApiController
{
    private const int DefaultPageSize = 100;

    public ZarehbinApiController(ServiceCollections service) : base(service)
    {
    }

    /// <summary>
    /// GET /api/zarehbin?page=1
    /// GET /api/zarehbin?product_id=13452
    /// GET /api/zarehbin?page=2
    /// </summary>
    [HttpGet, Route("zarehbin")]
    public IHttpActionResult List(int page = 1, string product_id = null)
    {
        try
        {
            if (page <= 0) page = 1;

            var allProductsQuery = _service._product.GetActiveEntites(p => p.ParentId == null);

            if (!string.IsNullOrWhiteSpace(product_id))
            {
                int pid;
                if (int.TryParse(product_id, out pid))
                {
                    allProductsQuery = allProductsQuery.Where(p => p.Id == pid);
                }
                else
                {
                    allProductsQuery = allProductsQuery.Where(p => p.Id.ToString() == product_id);
                }

                var single = allProductsQuery.ToList();

                return Ok(new ZarehbinProductResponseViewModel
                {
                    count = single.Count.ToString(),
                    total_pages_count = "1",
                    products = single.Select(MapToZarehbinItem).ToList()
                });
            }

            var allProducts = allProductsQuery.ToList();
            int totalItems = allProducts.Count;
            int totalPages = (int)Math.Ceiling((double)totalItems / DefaultPageSize);

            var paged = allProducts
                .OrderByDescending(p => p.CreationDate)
                .Skip((page - 1) * DefaultPageSize)
                .Take(DefaultPageSize)
                .ToList();

            return Ok(new ZarehbinProductResponseViewModel
            {
                count = totalItems.ToString(),
                total_pages_count = totalPages.ToString(),
                products = paged.Select(MapToZarehbinItem).ToList()
            });
        }
        catch (Exception)
        {
            return Ok(new ZarehbinProductResponseViewModel
            {
                count = "0",
                total_pages_count = "0",
                products = new List<ZarehbinProductItemViewModel>()
            });
        }
    }

    private ZarehbinProductItemViewModel MapToZarehbinItem(Product p)
    {
        var currentPrice = (p.IsInPromotion == true && p.DiscountAmount != null)
            ? Convert.ToInt64(p.DiscountAmount)
            : Convert.ToInt64(p.Amount);

        var oldPrice = Convert.ToInt64(p.Amount);

        var isInStock = p.IsAvailable && p.Quantity > 0;
        var availability = isInStock ? "instock" : "";

        var pageUrl = GenerateProductUrl(p);

        var mainImage = BuildAbsoluteUrl(p.ImageUrl);

        var imageLinks = new List<string>();
        if (!string.IsNullOrWhiteSpace(mainImage))
            imageLinks.Add(mainImage);

        if(p.ProductImages!=null && p.ProductImages.Count > 0)
        {
            foreach(var image in p.ProductImages)
            {
                imageLinks.Add(BuildAbsoluteUrl(image.ImageUrl));
            }
        }

        var categories = new List<string>();
        if (p.ProductGroup != null)
        {
            categories.Add(p.ProductGroup.Title);
        }

        Dictionary<string, string> spec = null;

        if (p.ProductSpecs != null && p.ProductSpecs.Any())
        {
            spec = new Dictionary<string, string>();

            foreach (var item in p.ProductSpecs)
            {
                if (string.IsNullOrWhiteSpace(item.Key) || string.IsNullOrWhiteSpace(item.Value))
                    continue;

                if (spec.ContainsKey(item.Key))
                {
                    spec[item.Key] = $"{spec[item.Key]}, {item.Value}";
                }
                else
                {
                    spec.Add(item.Key, item.Value);
                }
            }
        }


        var subtitle = p.TitleEn;
        var shortDesc = p.SeoMetaDesc;

        var title = LimitLen(p.Title, 500);
        subtitle = LimitLen(subtitle, 500);
        mainImage = LimitLen(mainImage, 1000);

        return new ZarehbinProductItemViewModel
        {
            title = title,
            subtitle = string.IsNullOrWhiteSpace(subtitle) ? null : subtitle,
            id = p.Id.ToString(),
            current_price = currentPrice.ToString(),
            old_price = oldPrice.ToString(),
            availability = availability,
            page_url = pageUrl,
            categories = categories,
            image_link = mainImage,
            image_links = imageLinks,
            spec = spec,
            short_desc = string.IsNullOrWhiteSpace(shortDesc) ? null : shortDesc,

        };
    }

    private string GenerateProductUrl(Product p)
    {
        return "https://podkala.com" + BeautyEshop.Web.Helpers.BaseViewModelHelper.GetProductUrl(p);
    }

    private string BuildAbsoluteUrl(string relativeOrAbsolute)
    {
        if (string.IsNullOrWhiteSpace(relativeOrAbsolute))
            return "";

        if (relativeOrAbsolute.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            relativeOrAbsolute.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return relativeOrAbsolute;

        return $"https://podkala.com{relativeOrAbsolute}";
    }

    private string LimitLen(string input, int maxLen)
    {
        if (string.IsNullOrEmpty(input)) return input;
        return input.Length <= maxLen ? input : input.Substring(0, maxLen);
    }
}
