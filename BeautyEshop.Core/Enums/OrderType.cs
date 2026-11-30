using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Enums
{
    public enum OrderType
    {
        [Display(Name = "سفارش داخل سایت")]
        Site = 1,
        [Display(Name = "سفارش از اینستاگرام")]
        Instagram = 2,
        [Display(Name = "سفارش از واتسپ")]
        Whatsapp = 3,
        [Display(Name = "سفارش از تپسی")]
        TapsiShop = 4,
        [Display(Name = "سفارش از اسنپ شاپ")]
        SnapShop = 5
    }
}
