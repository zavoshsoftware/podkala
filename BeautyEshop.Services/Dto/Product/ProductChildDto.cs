using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Dto
{
    public class ProductChildDto : IValidatableObject
    {
        public long? ChildId { get; set; }
        public long? ChildColorId { get; set; }
        [Required(ErrorMessage = "فیلد {0} الزامی است.")]
        [Display(Name = "موجودی")]
        public int ChildQuantity { get; set; }
        [Display(Name = "قیمت")]
        public decimal? ChildAmount { get; set; }
        public decimal? ChildDiscountAmount { get; set; }
        [Display(Name = "بارکد")]
        public string ChildBarcode { get; set; }

        // رنگ‌های ناموجود می‌توانند بدون قیمت باشند؛ رنگی که موجودی دارد باید قیمت داشته باشد
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (ChildQuantity > 0 && ChildAmount == null)
                yield return new ValidationResult("برای رنگی که موجودی دارد قیمت الزامی است.", new[] { nameof(ChildAmount) });
        }
    }
}
