using BeautyEshop.Models.Entities.User;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.Product
{
    public class UsersProductVisit:BaseEntity
    {
        [Display(Name = "کاربر")]
        public long? UserId { get; set; }
        [Display(Name = "محصول")]
        public long ProductId { get; set; }

        public virtual Product Product { get; set; }
        public virtual User.User User { get; set; }

        [MaxLength(100)]
        public string Ip { get; set; }
    }
}
