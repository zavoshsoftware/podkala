using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BeautyEshop.Models.Entities.Product;

namespace BeautyEshop.Web.ViewModels.Product
{
    public class ProductListViewModel:_BaseViewModel
    {
        public ProductGroup ProductGroup { get; set; }
        public List<Models.Entities.Product.Product> Products { get; set; }
        public List<_BreadcrumpViewModel> Breadcrump { get; set; }
        public List<_PageItem> PageItems { get; set; }
        public List<Brand> SidebarBrands { get; set; }
        public List<ProductGroup> SidebarProductGroups { get; set; }
    }
}