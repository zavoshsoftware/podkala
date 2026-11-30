using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Core.Enums;

namespace BeautyEshop.Web.ViewModels.Admin
{
    // یک ردیف = یک سبد، با همه‌ی آیتم‌هاش کنار هم؛ تا معلوم باشه چند محصولِ داخل یه سبد
    // مال یک کاربرن، نه اینکه هر آیتم یه ردیف جدا بشه و معلوم نباشه به کدوم کاربر تعلق داره.
    public class CartListItemViewModel
    {
        [Display(Name = "شناسه سبد")]
        public long CartId { get; set; }

        [Display(Name = "وضعیت سبد")]
        public CartStatus Status { get; set; }

        [Display(Name = "وضعیت سبد")]
        [NotMapped]
        public string StatusStr => Status.GetDisplayName();

        [Display(Name = "مهمان است؟")]
        public bool IsGuest { get; set; }

        [Display(Name = "شناسه کاربر")]
        public long? UserId { get; set; }

        [Display(Name = "شناسه سفارش نهایی")]
        public long? ConvertedOrderId { get; set; }

        [Display(Name = "نام مشتری")]
        public string CustomerName { get; set; }

        [Display(Name = "شماره مشتری")]
        public string CustomerPhone { get; set; }

        [Display(Name = "ریفرر")]
        public string Referrer { get; set; }

        [Display(Name = "تاریخ ایجاد")]
        public DateTime CreationDate { get; set; }

        [Display(Name = "تاریخ ایجاد")]
        [NotMapped]
        public string CreationDateStr =>
            BeautyEshop.Web.Helpers.DateConvertor.ToPersianDate(CreationDate) + " " + CreationDate.ToString("HH:mm");

        [Display(Name = "آخرین فعالیت")]
        public DateTime LastModifiedDate { get; set; }

        [Display(Name = "آخرین فعالیت")]
        [NotMapped]
        public string LastModifiedDateStr =>
            BeautyEshop.Web.Helpers.DateConvertor.ToPersianDate(LastModifiedDate) + " " + LastModifiedDate.ToString("HH:mm");

        [Display(Name = "محصولات")]
        public List<CartItemLineViewModel> Items { get; set; } = new List<CartItemLineViewModel>();

        [Display(Name = "تعداد اقلام")]
        [NotMapped]
        public int TotalQuantity => Items.Sum(i => i.Quantity);
    }

    public class CartItemLineViewModel
    {
        [Display(Name = "عنوان محصول")]
        public string ProductTitle { get; set; }

        [Display(Name = "رنگ")]
        public string ProductColor { get; set; }

        [Display(Name = "تعداد")]
        public int Quantity { get; set; }

        [Display(Name = "منبع افزودن")]
        public string Source { get; set; }

        public bool IsFromBasketSuggestion => Source == "basket-suggestion";
    }
}
