using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BeautyEshop.Models.Entities.Product
{
    [DisplayName("تصویر محصول")]
    public class ProductImage : BaseEntity
    {

        [Display(Name = "تصویر")]
        [MaxLength(1000, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        public string ImageUrl { get; set; }

        [MaxLength(1000)]
        public string TabletImageUrl { get; set; }

        [MaxLength(1000)]
        public string MobileImageUrl { get; set; }


        [Display(Name = "الویت")]
        public int Order { get; set; }


        [Display(Name = "محصول")]
        public long ProductId { get; set; }

        [Display(Name = "محصول")]
        public virtual Product Product { get; set; }
    }
}
