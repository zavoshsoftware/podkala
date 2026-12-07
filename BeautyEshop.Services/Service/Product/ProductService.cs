using Service.IService;
using Services.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BeautyEshop.Models.Entities.Product;
using BeautyEshop.Models.Entities.User;
using BeautyEshop.Models.Entities.Order;
using System.Reflection;

namespace Services.Service
{
    public class ProductService : IProductService
    {
        private readonly IBaseService<Product> _product;
        private readonly IBaseService<Color> _color;
        private readonly IBaseService<ProductImage> _image;
        private readonly IBaseService<ProductGroup> _group;
        private readonly IBaseService<ProductComment> _comment;
        private readonly IBaseService<User> _user;
        private readonly IBaseService<Order> _order;
        private readonly IBaseService<OrderDetail> _orderDetail;

        public ProductService(
            IBaseService<Product> product,
            IBaseService<Color> color,
            IBaseService<ProductImage> image,
            IBaseService<ProductGroup> group,
            IBaseService<User> user,
            IBaseService<Order> order,
            IBaseService<OrderDetail> orderDetail,
            IBaseService<ProductComment> comment
            )
        {
            _product = product;
            _color = color;
            _image = image;
            _group = group;
            _comment = comment;
            _order = order;
            _user = user;
            _orderDetail = orderDetail;
        }

        public List<Product> GetProductChildrenByParentId(long id)
        {
            var products = _product.GetAll(p => p.ParentId == id).ToList();
            return products;
        }

        private static readonly List<string> ProductListIncludes = new List<string> { "Brand", "Products" };

        public IQueryable<Product> GetProductListLvl3(long productGroupId)
        {
            return _product.GetActiveEntites(
                p => p.ProductGroupId == productGroupId && p.ParentId == null,
                ProductListIncludes);
        }
        public IQueryable<Product> GetProductListLvl2(long productGroupId)
        {
            return _product.GetActiveEntites(
                p => (p.ProductGroupId == productGroupId || p.ProductGroup.ParentId == productGroupId)
                     && p.ParentId == null,
                ProductListIncludes);
        }
        public IQueryable<Product> GetProductListLvl1(long productGroupId)
        {
            return _product.GetActiveEntites(
                p => (p.ProductGroupId == productGroupId || p.ProductGroup.ParentId == productGroupId
                     || p.ProductGroup.Parent.ParentId == productGroupId)
                     && p.ParentId == null,
                ProductListIncludes);
        }
        public List<Product> GetProductListBySearch(string searchParam)
        {
            var products = _product.GetActiveEntites(p =>
                p.Title.Contains(searchParam)
                && p.ParentId == null).ToList();
            return products;
        }
        // نسخه‌ی IQueryable همون منطق GetSortedProdutcs، مخصوص صفحه‌ی لیست محصولات؛ چون
        // روی IQueryable (نه List) کار می‌کنه، Sort به SQL ORDER BY ترجمه می‌شه و می‌شه
        // بعدش Skip/Take هم روی همون کوئری زد (نه بعد از لود کل محصولات توی حافظه)
        public IQueryable<Product> GetSortedProductsQueryable(IQueryable<Product> products, string sort)
        {
            if (string.IsNullOrEmpty(sort))
            {
                return products.OrderByDescending(c => c.IsAvailable).ThenByDescending(p => p.Order);
            }

            switch (sort)
            {
                case "most-viewed":
                    return products.OrderByDescending(p => p.Visit).ThenBy(p => p.Order);

                case "cheapest":
                    return products
                        .OrderBy(p => p.IsInPromotion ? (p.DiscountAmount ?? p.Amount) : p.Amount)
                        .ThenBy(p => p.Order);

                case "most-expensive":
                    return products
                        .OrderByDescending(p => p.IsInPromotion ? (p.DiscountAmount ?? p.Amount) : p.Amount)
                        .ThenBy(p => p.Order);

                case "newest":
                    return products.OrderByDescending(p => p.CreationDate).ThenBy(p => p.Order);

                default:
                    return products.OrderByDescending(c => c.IsAvailable).ThenByDescending(p => p.Order);
            }
        }

        public List<Product> GetSortedProdutcs(List<Product> products, string sort)
        {
            if (string.IsNullOrEmpty(sort))
            {
                return products.OrderByDescending(c => c.IsAvailable).ThenByDescending(p => p.Order).ToList();
            }

            switch (sort)
            {
                case "most-viewed":
                    return products.OrderByDescending(p => p.Visit).ThenBy(p => p.Order).ToList();

                case "cheapest":
                    return products
                        .OrderBy(p => p.IsInPromotion ? (p.DiscountAmount ?? p.Amount) : p.Amount)
                        .ThenBy(p => p.Order)
                        .ToList();

                case "most-expensive":
                    return products
                        .OrderByDescending(p => p.IsInPromotion ? (p.DiscountAmount ?? p.Amount) : p.Amount)
                        .ThenBy(p => p.Order)
                        .ToList();

                case "newest":
                    return products.OrderByDescending(p => p.CreationDate).ThenBy(p => p.Order).ToList();

                default:
                    return products.OrderByDescending(c=>c.IsAvailable).ThenByDescending(p => p.Order).ToList();
            }
        }


    }
}
