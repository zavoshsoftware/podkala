using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.Inventory
{
    public class Inventory : BaseEntity
   {
        [Display(Name = "محصول")]
        public long ProductId { get; set; }
        public virtual Product.Product Product { get; set; }
        [Display(Name = "تعداد")]
        public int Stock { get; set; }
    }
}
