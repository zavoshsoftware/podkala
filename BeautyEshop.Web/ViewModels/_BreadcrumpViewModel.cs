using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BeautyEshop.Web.ViewModels
{
    public class _BreadcrumpViewModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
        public bool IsLast { get; set; }
        public int Priority { get; set; }
    }
}