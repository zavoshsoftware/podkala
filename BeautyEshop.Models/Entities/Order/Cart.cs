using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Enums;

namespace BeautyEshop.Models.Entities.Order
{
    // این جدول صرفاً آینه‌ی وضعیت سبدِ کوکی‌محور است؛ منبع حقیقت برای فرایند خرید
    // (Basket/Checkout/Finalize) همچنان کوکی basket-podkala می‌ماند و هیچ‌جا عوض نمی‌شود.
    // این جدول فقط برای دیده‌شدنِ سبدهای در حال تکمیل در ادمین و یادآوری سبدهای
    // رهاشده استفاده می‌شود و هیچ‌وقت به‌عنوان ورودیِ فرایند سفارش خوانده نمی‌شود.
    [DisplayName("سبد خرید")]
    public class Cart : BaseEntity
    {
        public Cart()
        {
            CartItems = new List<CartItem>();
            Status = CartStatus.Active;
        }

        [Display(Name = "کاربر")]
        public long? UserId { get; set; }

        [Display(Name = "شناسه مهمان")]
        [MaxLength(64, ErrorMessage = "طول {0} نباید بیشتر از {1} باشد")]
        public string GuestToken { get; set; }

        [Display(Name = "وضعیت سبد")]
        public CartStatus Status { get; set; }

        [Display(Name = "کد تخفیف")]
        public long? DiscountCodeId { get; set; }

        [Display(Name = "سفارش نهایی")]
        public long? ConvertedOrderId { get; set; }

        [Display(Name = "ریفرر")]
        public string Referrer { get; set; }

        [ForeignKey("UserId")]
        public virtual User.User User { get; set; }

        [ForeignKey("DiscountCodeId")]
        public virtual DiscountCode DiscountCode { get; set; }

        [ForeignKey("ConvertedOrderId")]
        public virtual Order ConvertedOrder { get; set; }

        public virtual ICollection<CartItem> CartItems { get; set; }
    }
}
