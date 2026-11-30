using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Web;

namespace Core.Enums
{
    public enum SmsType
    {
        [Display(Name = "رمز یکبار مصرف")]
        OTP = 1,
        [Display(Name = "سفارش موفق")]
        OrderSuccess = 2,
        [Display(Name = "ارسال سفارش")]
        OrerSent = 3,
        [Display(Name = "پیگیری سبد خرید رها شده")]
        FollowBasket = 4
    }
}