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
        public Dictionary<string, TextItem> HomeBanners { get; set; } = new Dictionary<string, TextItem>();

        public List<SliderItem> MainSliderItems { get; set; } = new List<SliderItem>();

        public SliderItem TopSideSliderItem { get; set; }
        public SliderItem BottomSideSliderItem { get; set; }

        public TextItem GetHomeBanner(string name)
        {
            return HomeBanners.TryGetValue(name, out var banner) ? banner : null;
        }

        public List<Models.Entities.Product.Product> ProductsRow1 { get; set; }
        public List<Models.Entities.Product.Product> ProductsRow2 { get; set; }
        public ProductGroup FeaturedProductGroup { get; set; }
        public List<Models.Entities.Product.Product> ProductsRow3 { get; set; }

        public List<Brand> Brands { get; set; }
        public List<Models.Entities.Blog.Blog> Blogs { get; set; }
    }
}
