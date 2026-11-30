

namespace BeautyEshop.Models.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using BeautyEshop.Models.Entities.User;


    [DisplayName("شهر")]
    public class City : BaseEntity
    {
        public City()
        {
            Orders = new List<Order.Order>();
        }
         
        public long ProvinceId { get; set; }

        [StringLength(100)] 
        [Required(ErrorMessage = "لطفا {0} را وارد نمایید.")]
        [Display(Name = "شهر")]
        public string Title { get; set; }
         
        public bool IsCenter { get; set; }

        public virtual Province Province { get; set; }
        public virtual ICollection<Order.Order> Orders { get; set; }
        public virtual ICollection<UserAddress> UserAddresses { get; set; }


    }
}
