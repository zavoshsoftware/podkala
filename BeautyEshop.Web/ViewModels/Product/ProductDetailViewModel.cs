using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BeautyEshop.Models.Entities.Content;
using BeautyEshop.Models.Entities.Product;

namespace BeautyEshop.Web.ViewModels.Product
{
    public class ProductDetailViewModel : _BaseViewModel
    {
        public Models.Entities.Product.Product Product { get; set; }
        public List<_BreadcrumpViewModel> Breadcrump { get; set; }
        public List<ProductSpec> ProductSpecs { get; set; }
        public List<Models.Entities.Product.Product> RelatedProducts { get; set; }
        public List<Models.Entities.Product.Product> ChildProducts { get; set; }
        public List<ProductImage> ProductImages { get; set; }
        public List<ProductComment> ProductComments { get; set; }
        public Models.Entities.Product.Product TodayProduct { get; set; }
        public bool IsUserLikedProduct { get; set; }
        public Video Video { get; set; }
    }
}