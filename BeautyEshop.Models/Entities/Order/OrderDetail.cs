using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.Order
{

    [DisplayName("جزئیات سفارش")]
    public class OrderDetail : BaseEntity
    {
        [Display(Name = "سفارش")]
        [Required(ErrorMessage = "شماره سفارش ضروری است")]
        public long OrderId { get; set; }

        [Display(Name = "محصول")]
        [Required(ErrorMessage = "شماره محصول ضروری است")]
        public long ProductId { get; set; }

        [Display(Name = "تعداد")]
        [Range(1, 100, ErrorMessage = "تعداد باید بزرگتر از صفر باشد")]
        public int Quantity { get; set; }

        [Column(TypeName = "money")]
        [Display(Name = "قیمت")]
        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
        public decimal Amount { get; set; }

        [Column(TypeName = "money")]
        [Display(Name = "تخفیف کالا")]
        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
        public decimal DiscountAmount { get; set; }

  
        [Column(TypeName = "money")]
        [Display(Name = "مقدار")]
        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
        public decimal RowAmount { get; set; }

        [Display(Name = "ارسال شده؟")]
        public bool IsSent { get; set; }

 

        public virtual Order Order { get; set; }
        public virtual Product.Product Product { get; set; }

        [Display(Name = "اطلاعات اضافی")]
        [StringLength(500, ErrorMessage = "اطلاعات اضافی نباید از 500 کاراکتر تجاوز کند")]
        public string AdditionalInfo { get; set; }
    }
}
