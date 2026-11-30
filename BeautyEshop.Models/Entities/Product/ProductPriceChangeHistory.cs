using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.Product
{
    public class ProductPriceChangeHistory:BaseEntity
    {
        [Display(Name = "قیمت قدیم")]
        public decimal OldPrice { get; set; }
        [Display(Name = "قیمت جدید")]
        public decimal NewPrice { get; set; }
        [Display(Name = "محصول")]
        public long ProductId { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }
    }
}
