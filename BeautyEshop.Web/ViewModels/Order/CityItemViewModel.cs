using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BeautyEshop.Web.ViewModels.Order
{
    public class CityItemViewModel
    {
        public string Text { get; set; }
        public string Value { get; set; }
        public bool CanUseCourier { get; set; }
    }
}