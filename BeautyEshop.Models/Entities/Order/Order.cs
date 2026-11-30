using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BeautyEshop.Models.Entities.Cost;
using BeautyEshop.Models.Entities.Payment;
using BeautyEshop.Models.Entities.User;
using Core.Enums;


namespace BeautyEshop.Models.Entities.Order
{
    [DisplayName("سفارش")]
    public class Order : BaseEntity
    {
        public Order()
        {
            OrderDetails = new List<OrderDetail>();
            Payments = new List<Payment.Payment>();
            PaymentUniqeCodes = new List<PaymentUniqueCodes>();
            Costs = new List<Cost.Cost>();
            IsImmediateDelivery = false;
            IsSmsSent = false;
        }

        [Display(Name = "کاربر")]
        public long UserId { get; set; }

        [MaxLength(1000, ErrorMessage = "طول {0} نباید بیشتر از {1} باشد")]
        [Display(Name = "کد رهگیری پرداخت")]
        public string ReferenceId { get; set; }

        [Display(Name = "آدرس")]
        public string Address { get; set; }

        [Display(Name = "کد پستی")]
        [MaxLength(20, ErrorMessage = "طول {0} نباید بیشتر از {1} باشد")]
        public string PostalCode { get; set; }

        [Display(Name = "وضعیت سفارش")]
        public OrderStatus OrderStatus { get; set; }

        [DisplayName("شماره تلفن")]
        [MaxLength(12, ErrorMessage = "طول {0} نباید بیشتر از {1} باشد")]
        public string PhoneNumber { get; set; }

        [Display(Name = "درگاه")]
        public long? PaymentGatewayId { get; set; }

        [Display(Name = "پرداخت شده")]
        public bool IsPaid { get; set; }

        [Display(Name = "کد تخفیف")]
        public long? DiscountCodeId { get; set; }

        [Display(Name = "نحوه ارسال")]
        public long? ShipmentTypeId { get; set; }

        [Display(Name = "تاریخ ارسال")]
        public DateTime? SentDate { get; set; }

        [Display(Name = "کد رهگیری ارسال")]
        [MaxLength(200, ErrorMessage = "طول {0} نباید بیشتر از {1} باشد")]
        public string SendRefrenceCode { get; set; }

        [MaxLength(256, ErrorMessage = "طول {0} نباید بیشتر از {1} باشد")]
        public string FirstName { get; set; }
        [MaxLength(256, ErrorMessage = "طول {0} نباید بیشتر از {1} باشد")]
        public string LastName { get; set; }

        [Display(Name = "تاریخ لغو")]
        public DateTime? CancelDate { get; set; }

        public virtual UserAddress UserAddress { get; set; }
        public long? UserAddressId { get; set; }

        [Display(Name = "نوع سفارش")]
        public OrderType? OrderType { get; set; }

        #region Amounts

        [Column(TypeName = "money")]
        [DataType(DataType.Currency)]
        [Display(Name = "مبلغ")]
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
        public decimal? SubAmount { get; set; }

        [Column(TypeName = "money")]
        [DataType(DataType.Currency)]
        [Display(Name = "مبلغ حمل و نقل")] // Persian display name for "Shipment Amount"
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
        public decimal? ShipmentAmount { get; set; } // Optional decimal property to store monetary value in Rials

        [Column(TypeName = "money")]
        [DataType(DataType.Currency)]
        [Display(Name = "مبلغ تخفیف")] // Persian display name for "Discount Amount"
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
        public decimal? DiscountAmount { get; set; } // Optional decimal property to store monetary value in Rials

        [Display(Name = "مبلغ استفاده شده از کیف پول")] // Persian display name for "Amount Used from Wallet"
        [Column(TypeName = "money")]
        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
        public decimal? UsedWalletAmount { get; set; } // Optional decimal property to store monetary value in Rials

        [Display(Name = "مبلغ پرداختی")] // Persian display name for "Payment Amount"
        [Column(TypeName = "money")]
        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
        public decimal? PaymentAmount { get; set; } // Optional decimal property to store monetary value in Rials

        [Display(Name = "جمع کل")]
        [Column(TypeName = "Money")]
        public decimal TotalAmount { get; set; }


        [Display(Name = "اعتبار قابل استفاده کیف پول")]  // Persian display name for "Available Credit from Wallet"
        [Column(TypeName = "money")]
        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
        public decimal? UserWallet { get; set; }  // Optional decimal property to store monetary value in Rials

        [Display(Name = "رهگیری")]  // Persian display name for "Available Credit from Wallet"
        public string SaleReferenceId { get; set; }
        public DateTime? PaymentDate { get; set; }
        #endregion


        public long? PackId { get; set; }

        #region Relation
        public virtual User.User User { get; set; }
        public virtual Cost.Pack Pack { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }


        public virtual ICollection<Payment.Payment> Payments { get; set; }
        public virtual ICollection<PaymentUniqueCodes> PaymentUniqeCodes { get; set; }
        public virtual ICollection<UserWalletHistory> UserWalletHistories { get; set; }
        public virtual ICollection<Cost.Cost> Costs { get; set; }
        [ForeignKey("PaymentGatewayId")]
        public virtual PaymentGateway PaymentGateway { get; set; }

        public virtual DiscountCode DiscountCode { get; set; }
        public virtual ShipmentType ShipmentType { get; set; }


        #endregion
        #region NotMapped

        [NotMapped]
        [Display(Name = "وضعیت سفارش")]
        public virtual string OrderStatusStr
        {
            get
            {
                return EnumExtensions.GetDisplayName(OrderStatus);
            }
        }
        [NotMapped]
        [Display(Name = "نوع سفارش")]
        public virtual string OrderTypeStr
        {
            get
            {
                if (OrderType != null)
                    return EnumExtensions.GetDisplayName(OrderType);
                else
                    return string.Empty;
            }
        }
        
        [NotMapped]
        [Display(Name = "پرداخت شده")]
        public virtual string IsPaidStr
        {
            get
            {
                if (IsPaid == true)
                    return "بله";
                else
                    return "خیر";
            }
        }

        [NotMapped]
        [Display(Name = "تاریخ ارسال")]
        public string SentDateStr {
            get
            {
                if (SentDate.HasValue)
                {
                    System.Globalization.PersianCalendar pc = new System.Globalization.PersianCalendar();
                    string year = pc.GetYear(SentDate.Value).ToString().PadLeft(4, '0');
                    string month = pc.GetMonth(SentDate.Value).ToString().PadLeft(2, '0');
                    string day = pc.GetDayOfMonth(SentDate.Value).ToString().PadLeft(2, '0');
                    return String.Format("{0}/{1}/{2}", year, month, day);
                }

                else
                {
                    return string.Empty;
                }
            }
        }
        #endregion

        [Display(Name = "سفارش دستی")]
        [DefaultValue(false)]
        public bool IsManual { get; set; }
        [Display(Name = "سفارش ارسال فوری است")]
        [DefaultValue(false)]
        public bool IsImmediateDelivery { get; set; }


        [Display(Name = "توضیحات مشتری")]
        public string CustomerDescription { get; set; }



        [Display(Name = "اس ام اس ارسال شده است")]
        [DefaultValue(false)]
        public bool IsSmsSent { get; set; }
        [Display(Name = "تاریخ ارسال اس ام اس")]
        public DateTime? OrderSmsDate { get; set; }

        public string Referrer { get; set; }

    }
}
