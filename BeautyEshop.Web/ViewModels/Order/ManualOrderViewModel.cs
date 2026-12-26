using BeautyEshop.Models.Entities.Order;
using BeautyEshop.Web.ViewModels.Report;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BeautyEshop.Web.ViewModels.Order
{
    public class ManualOrderViewModel
    {
        public List<ManualOrderProduct> SelectedProducts { get; set; }
        [Display(Name = "تاریخ سفارش")]
        [Required(ErrorMessage = "تاریخ سفارش را انتخاب کنید.")]
        public string OrderDateText { get; set; }
        [Display(Name = "درگاه پرداخت")]
        [Required(ErrorMessage = "درگاه پرداخت را انتخاب کنید.")]
        public long? PaymentGatewayId { get; set; }
        public SelectList PaymentGateways { get; set; }
        [Display(Name = "کد پستی")]
        public string PostalCode { get; set; }
        [Display(Name = "آدرس")]
        public string Address { get; set; }
        [Display(Name = "نام")]
        public string FirstName { get; set; }
        [Display(Name = "نام خانوادگی")]
        public string LastName { get; set; }
        [Display(Name = "شماره موبایل")]
        public string PhoneNumber { get; set; }
        [Display(Name = "هزینه ارسال")]
        public decimal ShipmentAmount { get; set; }
        [Display(Name = "مبلغ پرداختی")]
        public decimal PaymentAmount { get; set; }
        [Display(Name = "محصول")]
        public long ProductId { get; set; }
        [Display(Name = "محصولات")]
        public SelectList Products { get; set; }
        [Display(Name = "کدهای تخفیف")]
        public SelectList DiscountCodes { get; set; }
        [Display(Name = "شهرها")]
        public SelectList Cities { get; set; }

        [Display(Name = "کد تخفیف")]
        public long? DiscountCodeId { get; set; }
        [Display(Name = "شهر")]
        public long? CityId { get; set; }

        [Display(Name = "نوع سفارش")]
        public OrderType OrderType { get; set; }
        public List<OrderType> OrderTypes { get; set; }
        public bool IsTapsi { get; set; }
    }
    public class ManualOrderReturn
    {
        public Models.Entities.Order.Order Order { get; set; }
        public List<OrderDetail> OrderDetails { get; set; }
    }
    public class ManualOrderProduct
    {
        public long ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}