using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Core.Enums;

namespace BeautyEshop.Web.ViewModels.Admin
{
    public class OrderByProductViewModel
    {
        [Display(Name = "عنوان محصول")]
        public string ProductTitle { get; set; }
        [Display(Name = "رنگ")]
        public string ProductColor { get; set; }
        [Display(Name = "تعداد")]
        public int Quantity { get; set; }
        [Display(Name = "شماره سفارش")]
        public long OrderNumber { get; set; }
        [Display(Name = "تاریخ سفارش")]
        public DateTime OrderDate { get; set; }
        [Display(Name = "نام مشتری")]
        public string CustomerName { get; set; }
        [Display(Name = "شماره مشتری")]
        public string CustomerPhone { get; set; }
        [Display(Name = "نوع سفارش")]
        public OrderType? OrderType { get; set; }


        [Display(Name = "تاریخ سفارش")]
        [NotMapped]
        public string OrderDateStr
        {
            get
            {
                System.Globalization.PersianCalendar pc = new System.Globalization.PersianCalendar();
                string year = pc.GetYear(OrderDate).ToString().PadLeft(4, '0');
                string month = pc.GetMonth(OrderDate).ToString().PadLeft(2, '0');
                string day = pc.GetDayOfMonth(OrderDate).ToString().PadLeft(2, '0');
                return String.Format("{0}/{1}/{2}", year, month, day);
            }
        }
    }

}