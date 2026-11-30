using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.Order
{
  public  class ShipmentType:BaseEntity
    {
        public ShipmentType()
        {
            Orders = new List<Order>();
            HasSms = false;
        }
        [StringLength(100, ErrorMessage = "طول {0} نباید بیشتر از {1} باشد")]
        [Required]
        [Display(Name = "عنوان")]
        public string Title { get; set; }
        [Display(Name = "قیمت")]
        public decimal? Price { get; set; }

        [Display(Name = "اس ام اس دارد")]
        [DefaultValue(false)]
        public bool HasSms { get; set; }

        [Display(Name = "اس ام اس دارد/اس ام اس ندارد")]
        public string HasSmsStr
        {
            get
            {
                return HasSms ? "بله" : "خیر";
            }
        }
        public virtual ICollection<Order> Orders { get; set; }
    }
}
