using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; 
using System.Linq;
using System.Web;

namespace BeautyEshop.Models.Entities.Payment
{
    [DisplayName("پرداخت")]
    public class Payment:BaseEntity
    {
        [Display(Name = "شماره مرجع")]
        [StringLength(100, ErrorMessage = "شماره مرجع نباید از 50 کاراکتر تجاوز کند")]
        public string ReferenceNumber { get; set; }

        [Display(Name = "شماره مرجع فروش")]
        public Int64 SaleReferenceId { get; set; }

        [Display(Name = "وضعیت پرداخت")]
        [StringLength(30, ErrorMessage = "وضعیت پرداخت نباید از 30 کاراکتر تجاوز کند")]
        public string PaymentStatus { get; set; }

        [Display(Name = "عملیات موفق بود؟")]
        public bool IsSuccess { get; set; }

        [Display(Name = "مبلغ")]
        [DataType(DataType.Currency)]
        [Column(TypeName = "money")]
        public decimal Amount { get; set; }

        [Display(Name = "شماره سفارش")]
        public long OrderId { get; set; }

        [ForeignKey("OrderId")]
        [Display(Name = "سفارش")]
        public virtual Order.Order Order { get; set; }


    }
}