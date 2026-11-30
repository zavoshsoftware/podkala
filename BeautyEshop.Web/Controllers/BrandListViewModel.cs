using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BeautyEshop.Models.Entities.Product;
using BeautyEshop.Web.ViewModels;

namespace BeautyEshop.Web.Controllers
{
    public class BrandListViewModel:_BaseViewModel
    {
        public List<BrandGroup> BrandGroups { get; set; }
    }
}