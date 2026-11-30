using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Api_ViewModels
{
    public class ZarehbinProductResponseViewModel
    {
        public string count { get; set; }
        public string total_pages_count { get; set; }
        public List<ZarehbinProductItemViewModel> products { get; set; }
    }

    public class ZarehbinProductItemViewModel
    {
        public string title { get; set; }
        public string subtitle { get; set; }
        public string id { get; set; }
        public string current_price { get; set; }
        public string old_price { get; set; }
        public string availability { get; set; }
        public string page_url { get; set; }
        public List<string> categories { get; set; }
        public string image_link { get; set; }
        public List<string> image_links { get; set; }
        public Dictionary<string, string> spec { get; set; }
        public string short_desc { get; set; }
    }

}