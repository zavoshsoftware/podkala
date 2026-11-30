using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;


namespace BeautyEshop.Models.Entities.Product
{
    [DisplayName(  "رنگ")]
    public class Color:BaseEntity
    {
        public Color()
        {
            Products = new List<Product>();
        }

        [Display(Name = "رنگ")]
        [MaxLength(500, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        public string Title { get; set; }


        [Display(Name = "کد رنگ")]
        [MaxLength(500, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        public string Code { get; set; }

        [Display(Name = "هگزادسیمال")]
        [MaxLength(10, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        public string HexCode { get; set; }

        [MaxLength(200)]
        [Display(Name = "تصویر")]
        public string ImageUrl { get; set; }

        public virtual ICollection<Product> Products { get; set; }
    }
}