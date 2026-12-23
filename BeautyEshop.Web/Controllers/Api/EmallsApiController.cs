using Api_ViewModels;
using BeautyEshop.Models.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http;
using Api_Utilities;

namespace BeautyEshop.Web.Controllers.Api
{
    [RoutePrefix("api")]
    public class EmallsApiController : BaseApiController
    {
        public EmallsApiController(ServiceCollections service) : base(service)
        {
        }

        [HttpGet, Route("list")]
        public IHttpActionResult List(int page = 1, int item_per_page = 10000)
        {
            try
            {
                var allProducts = _service._product.GetActiveEntites(p=>p.ParentId == null).ToList();
                int totalItems = allProducts.Count;
                int pageCount = (int)Math.Ceiling((double)totalItems / item_per_page);

                var pagedProducts = allProducts
                    .OrderByDescending(p => p.CreationDate)
                    .Skip((page - 1) * item_per_page)
                    .Take(item_per_page)
                    .ToList();

                var result = pagedProducts.Select(p => new EmallsProductItemViewModel
                {
                    title = p.Title,
                    id = p.Id.ToString(),
                    price = p.IsInPromotion == true && p.DiscountAmount != null ? Convert.ToInt32(p.DiscountAmount)
                    : Convert.ToInt32(p.Amount),
                    old_price = Convert.ToInt32(p.Amount),
                    category = p.ProductGroup != null ? p.ProductGroup.Title : "",
                    image = $"https://podkala.com{p.ImageUrl}",
                    color = p.Color != null ? p.Color.Title : string.Empty,
                    guarantee = string.Empty,
                    is_available = p.IsAvailable && p.Quantity > 0,
                    url = GenerateProductUrl(p)
                }).ToList();

                return Ok(new EmallsProductResponseViewModel
                {
                    success = true,
                    products = result,
                    total_items = totalItems,
                    pages_count = pageCount,
                    item_per_page = item_per_page,
                    page_num = page
                });
            }
            catch (Exception)
            {
                return Ok(new EmallsProductResponseViewModel
                {
                    success = false,
                    products = new List<EmallsProductItemViewModel>(),
                    total_items = 0,
                    pages_count = 0,
                    item_per_page = item_per_page,
                    page_num = page
                });
            }
        }
        [HttpGet, Route("ListTorob")]
        public IHttpActionResult ListTorob(int page = 1, int item_per_page = 100)
        {
            try
            {
                var allProducts = _service._product.GetActiveEntites(p=>p.ParentId == null).ToList();
                int totalItems = allProducts.Count;
                int pageCount = (int)Math.Ceiling((double)totalItems / item_per_page);

                var pagedProducts = allProducts
                    .OrderBy(p => p.CreationDate)
                    .Skip((page - 1) * item_per_page)
                    .Take(item_per_page)
                    .ToList();

                var result = pagedProducts.Select(p => new TorobProductViewModel()
                {
                    product_id = p.Id,
                    price = p.IsInPromotion == true && p.DiscountAmount != null ? Convert.ToInt32(p.DiscountAmount)
                    : Convert.ToInt32(p.Amount),
                    old_price = Convert.ToInt32(p.Amount),
                    page_url = "https://podkala.com" + BeautyEshop.Web.Helpers.BaseViewModelHelper.GetProductUrl(p),
                    availability = p.IsAvailable && p.Quantity > 0 ? "instock" : ""
                }).ToList();

                return Ok(new TorobList
                {
                    products = result,
                });
            }
            catch (Exception)
            {
                return Ok(new EmallsProductResponseViewModel
                {
                    success = false,
                    products = new List<EmallsProductItemViewModel>(),
                    total_items = 0,
                    pages_count = 0,
                    item_per_page = item_per_page,
                    page_num = page
                });
            }
        }

        private string GenerateProductUrl(Product p)
        {
            return "https://podkala.com" + BeautyEshop.Web.Helpers.BaseViewModelHelper.GetProductUrl(p);
        }

        [HttpGet, Route("products/getproducts")]
        public IHttpActionResult GetProducts(int page = 1, int size = 100000)
        {
            // احراز هویت
            //var authHeader = Request.Headers.Authorization;
            //if (authHeader == null || authHeader.Scheme != "Basic")
            //{
            //    return Redirect("https://podkala.com"); // هدایت به صفحه اصلی در صورت عدم احراز هویت
            //}

            //var credentials = Encoding.UTF8.GetString(Convert.FromBase64String(authHeader.Parameter)).Split(':');
            //if (credentials.Length != 2 || credentials[0] != "Torob" || credentials[1] != "zav@shZheen")
            //{
            //    return Redirect("https://podkala.com"); // هدایت به صفحه اصلی در صورت عدم تطابق اعتبار
            //}

            try
            {
                var products = _service._product.GetActiveEntites(p => p.ParentId == null && p.Quantity > 0
                        && p.IsAvailable && !string.IsNullOrEmpty(p.UrlParam))
                    .OrderBy(p => p.Id)
                    .Skip((page - 1) * size)
                    .Take(size)
                    .ToList();

                var result = products.Select(p => new TorobProductViewModel
                {
                    product_id = p.Id,
                    page_url = GenerateProductUrl(p),
                    old_price = (decimal)p.Amount,
                    price = (decimal)(p.IsInPromotion == true ? p.DiscountAmount : p.Amount),
                    availability = "instock",
                }).ToList();

                return Ok(new CustomResponseViewModel
                {
                    Ok = true,
                    Extra = result,
                    Messages = new List<MessageViewModel>()
                });
            }
            catch (Exception ex)
            {
                var a = ex.ToCustomException(401);
                return Ok(a);
            }
        }

    }
}
