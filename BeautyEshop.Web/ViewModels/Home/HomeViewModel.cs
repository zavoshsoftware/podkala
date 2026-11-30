using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BeautyEshop.Models.Entities.Content;
using BeautyEshop.Models.Entities.Product;

namespace BeautyEshop.Web.ViewModels.Home
{
    public class HomeViewModel:_BaseViewModel
    {
        public List<SliderItem> MainSlider { get; set; }
        public List<SliderItem> SecondSlider { get; set; }
        public List<SliderItem> ThirdSlider { get; set; }

        public List<Models.Entities.Product.Product> ProductsRow1 { get; set; }
        public List<Models.Entities.Product.Product> ProductsRow2 { get; set; }
        public List<Models.Entities.Product.Product> ProductsRow3 { get; set; }

        public List<Brand> Brands { get; set; }
        public List<Models.Entities.Blog.Blog> Blogs { get; set; }
    }
}