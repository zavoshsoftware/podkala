using BeautyEshop.Models.Entities.Blog;
using BeautyEshop.Web.ViewModels.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BeautyEshop.Web.ViewModels.Blog
{
    public class BlogListViewModel : _BaseViewModel
    {
        public List<Models.Entities.Blog.Blog> Blogs { get; set; }
        public BlogGroup BlogGroup { get; set; }
        public List<_PageItem> PageItems { get; set; }
    }
}