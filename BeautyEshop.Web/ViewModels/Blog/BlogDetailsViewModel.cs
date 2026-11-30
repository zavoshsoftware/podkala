using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BeautyEshop.Web.ViewModels.Blog
{
    public class BlogDetailsViewModel : _BaseViewModel
    {
        public Models.Entities.Blog.Blog Blog { get; set; }
        public List<Models.Entities.Blog.Blog> NewestBlogs { get; set; }
        public List<Models.Entities.Blog.Blog> MostPopularBlogs { get; set; }
        public List<Models.Entities.Blog.BlogComment> BlogComments { get; set; }
        public List<Models.Entities.Blog.BlogFaq> BlogFaqs { get; set; }
        public List<Models.Entities.Product.Product> SuggestionProducts { get; set; }
        public string BodyWithProductSliders { get; set; }
    }
}