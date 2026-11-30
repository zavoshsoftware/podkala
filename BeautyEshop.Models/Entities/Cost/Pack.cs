using BeautyEshop.Models.Entities.Order;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.Cost
{
    public class Pack : BaseEntity
    {
        [Display(Name = "بسته بندی")]
        public string Title { get; set; }
        [Display(Name = "قیمت")]
        public decimal Amount { get; set; }
        public virtual ICollection<Order.Order> Orders { get; set; }
    }
}
