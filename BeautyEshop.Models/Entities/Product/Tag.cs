using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.Product
{
   public class Tag:BaseEntity
    {
        public Tag()
        {
            ProductTags = new List<ProductTag>();
        }
        [MaxLength(500, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        public string Title { get; set; }
        public virtual ICollection<ProductTag> ProductTags { get; set; }
    }
}
