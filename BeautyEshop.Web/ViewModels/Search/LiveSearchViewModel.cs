using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls.Expressions;
using BeautyEshop.Web.ViewModels.Product;
using Core.Enums;

namespace BeautyEshop.Web.ViewModels.Search
{
    public class LiveSearchViewModel
    {
        public SearchResultType SearchType { get; set; }
        public List<LiveSearchItemViewModel> SearchItems { get; set; }
    }
}