using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.User
{
   public class UserAddress:BaseEntity
    {
        public UserAddress()
        {
            Orders = new List<Order.Order>();
        }
        [DisplayName("عنوان آدرس")]
        [MaxLength(256, ErrorMessage = "کد پستی باید حداکثر 10 رقم باشد")]
        public string Title { get; set; }
 
        [DisplayName("آدرس کاربر")]
        [Required(ErrorMessage = "آدرس اجباری است")]
        public string Address { get; set; }

        [DisplayName("کد پستی")]
        [MaxLength(10, ErrorMessage = "کد پستی باید حداکثر 10 رقم باشد")]
        public string PostalCode { get; set; }

        [DisplayName("کاربر")]
        public long UserId { get; set; }

        [DisplayName("شهر")]
        public long CityId { get; set; }

        [DisplayName("شماره تلفن")]
        public string PhoneNumber { get; set; }

        #region Relations
        [ForeignKey("CityId")]
        public virtual City City { get; set; }
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        public virtual ICollection<Order.Order> Orders { get; set; }
        #endregion
    }
}
