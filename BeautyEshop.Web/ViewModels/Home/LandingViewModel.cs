using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BeautyEshop.Web.ViewModels.Home
{
    public class LandingViewModel:_BaseViewModel
    {
        public List<Models.Entities.Product.Product> Products { get; set; }
    }
}