using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace Api_ViewModels
{
    public class TorobProductViewModel
    {
        public long product_id { get; set; }
        public string page_url { get; set; }
        public decimal price { get; set; }
        public decimal old_price { get; set; }
        //[DefaultValue("instock")]
        public string availability { get; set; }
    }

    public class TorobList
    {
        public List<TorobProductViewModel> products { get; set; }
    }
}