using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeautyEshop.Models.Entities.Order
{
    [DisplayName("آیتم سبد خرید")]
    public class CartItem : BaseEntity
    {
        [Display(Name = "سبد خرید")]
        [Required(ErrorMessage = "شناسه سبد ضروری است")]
        public long CartId { get; set; }

        [Display(Name = "محصول")]
        [Required(ErrorMessage = "شناسه محصول ضروری است")]
        public long ProductId { get; set; }

        [Display(Name = "تعداد")]
        public int Quantity { get; set; }

        // منبع افزوده شدنِ این آیتم به سبد؛ null یعنی از مسیر عادی (صفحه‌ی محصول و...).
        // مثلاً "basket-suggestion" یعنی از بلوک پیشنهادهای صفحه‌ی سبد اضافه شده.
        [Display(Name = "منبع افزودن")]
        [MaxLength(50, ErrorMessage = "طول {0} نباید بیشتر از {1} باشد")]
        public string Source { get; set; }

        [ForeignKey("CartId")]
        public virtual Cart Cart { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product.Product Product { get; set; }
    }
}
