using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.Product
{
  public  class ProductSpec:BaseEntity
    {
        public long ProductId { get; set; }
        public virtual Product Product { get; set; }

        [MaxLength(500, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        [Display(Name = "نام ویژگی")]
        public string Key { get; set; }
        [MaxLength(500, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        [Display(Name = "مقدار ویژگی")]
        public string Value { get; set; }
    }
}
