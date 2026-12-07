using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BeautyEshop.Models.Entities.Product;
using BeautyEshop.Web.Helpers;

namespace BeautyEshop.Web.ViewModels
{
    public class _BaseViewModel
    {
        private BaseViewModelHelper baseviewmodel = new BaseViewModelHelper();

        public List<MenuProductGroup> ProductGroups { get { return baseviewmodel.GetMenuProductGroup(); } }
        public List<PopularProductGroup> PopularProductGroups
        {
            get { return baseviewmodel.GetPopularProductGroup(); }
        }
        public int BasketCount
        {
            get
            {
                return baseviewmodel.GetBasketCount(null);
            }
        }

    }

    public class MenuProductGroup
    {
        public ProductGroup ParentProductGroup { get; set; }
        public List<ProductGroup> ChildProductGroups { get; set; }

    }

    public class PopularProductGroup
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Url { get; set; }
    }
}
