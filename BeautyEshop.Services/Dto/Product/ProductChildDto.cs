using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Dto
{
    public class ProductChildDto
    {
        public long? ChildId { get; set; }
        public long? ChildColorId { get; set; }
        [Required(ErrorMessage = "فیلد {0} الزامی است.")]
        [Display(Name = "موجودی")]
        public int ChildQuantity { get; set; }
        [Required(ErrorMessage = "فیلد {0} الزامی است.")]
        [Display(Name = "قیمت")]
        public decimal ChildAmount { get; set; }
        public decimal? ChildDiscountAmount { get; set; }
        [Display(Name = "بارکد")]
        public string ChildBarcode { get; set; }
    }
}
