using BeautyEshop.Models.Entities.Order;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.User
{
    public class UserWalletHistory: BaseEntity
    {
        [Display(Name = "مقدار")]
        public decimal Amount { get; set; }
        [Display(Name = "وضعیت")]
        public string Status { get; set; }
        [Display(Name = "کاربر")]
        public long UserId { get; set; }
        [Display(Name = "کاربر")]
        public virtual User User { get; set; }
        [Display(Name = "سفارش")]
        public long? OrderId { get; set; }
        [Display(Name = "سفارش")]
        public virtual Order.Order Order { get; set; }
    }
}
