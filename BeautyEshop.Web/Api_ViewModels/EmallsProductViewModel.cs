using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Api_ViewModels
{
    public class EmallsProductItemViewModel
    {
        public string title { get; set; }
        public string id { get; set; }
        public int price { get; set; }
        public int? old_price { get; set; }
        public string category { get; set; }
        public string image { get; set; }
        public string color { get; set; }
        public string guarantee { get; set; }
        public bool is_available { get; set; }
        public string url { get; set; }
    }

    public class EmallsProductResponseViewModel
    {
        public bool success { get; set; }
        public List<EmallsProductItemViewModel> products { get; set; }
        public int total_items { get; set; }
        public int pages_count { get; set; }
        public int item_per_page { get; set; }
        public int page_num { get; set; }
    } 
   
}