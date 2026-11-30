using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Enums;

namespace BeautyEshop.Models.Entities.User
{
  public  class UserWalletItem:BaseEntity
    {
        [Display(Name = "جزییات")]
        [StringLength(1000, ErrorMessage = "طول {0} نباید بیشتر از {1} باشد")] 
        public string Title { get; set; }
        public decimal Amount { get; set; }
        public UserWalletType UserWalletType { get; set; }

        public long UserId { get; set; }
        public virtual User User { get; set; }
    }
}
