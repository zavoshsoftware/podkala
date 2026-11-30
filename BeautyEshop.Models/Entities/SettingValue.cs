using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities
{
   public  class SettingValue:BaseEntity
    {
        [MaxLength(256, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        [Required(ErrorMessage = "فیلد {0} الزامی است.")]
        public string Title { get; set; }

        [MaxLength(100, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        [Required(ErrorMessage = "فیلد {0} الزامی است.")]
        public string Key { get; set; }

        [MaxLength(256, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        [Required(ErrorMessage = "فیلد {0} الزامی است.")]
        public string Value { get; set; }
    }
}
