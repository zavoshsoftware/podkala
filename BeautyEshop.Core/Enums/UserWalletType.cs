using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Web;

namespace Core.Enums
{
    public enum UserWalletType
    {
        [Display(Name = "پرداخت")]
        Debit = 1,
        [Display(Name = "دریافت")]
        Credit = 2
    }
}