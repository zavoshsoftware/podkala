using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Web;

namespace Core.Enums
{
    public enum SliderType
    {
        [Display(Name = "اسلایدر اصلی")]
        MainSlider = 1,
        [Display(Name = "اسلایدر ردیف دوم صفحه اصلی")]
        Second = 2,
        [Display(Name = "اسلایدر ردیف سوم صفحه اصلی")]
        Third = 3
    }
}