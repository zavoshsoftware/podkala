using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.Payment
{
    public class PaymentGateway:BaseEntity
    {
        public PaymentGateway()
        {
            IsAvailableWithDiscount = true;
            IsAvailableWithWallet = false;
        }
        [Display(Name = "عنوان")]
        [MaxLength(500, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        public string Title { get; set; }
        [Display(Name = "تصویر")]
        [MaxLength(500, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        public string ImageUrl { get; set; }
        [Display(Name = "ترتیب")]
        public int Order { get; set; }
        [Display(Name = "خلاصه")]
        [MaxLength(2000, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        public string Summary { get; set; }


        public virtual ICollection<Order.Order> Orders { get; set; }
        [Display(Name = "قابل خرید با کد تخفیف؟")]
        [DefaultValue(true)]
        public bool IsAvailableWithDiscount { get; set; }
        [Display(Name = "قابل خرید با اعتبار؟")]
        [DefaultValue(false)]
        public bool IsAvailableWithWallet { get; set; }
        [Display(Name = "قابل خرید با اعتبار؟")]
        public string IsAvailableWithWalletStr 
        { 
            get 
            {
                return IsAvailableWithWallet == false ? "بله" : "خیر";
            } 
        }
    }
}
