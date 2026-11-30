using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.User
{
   public class UserRegisterRequest:BaseEntity
    {
        [StringLength(12, ErrorMessage = "طول {0} نباید بیشتر از {1} باشد")]
        [Required]
        public string PhoneNumber { get; set; }

        public bool IsUsed { get; set; }

        [StringLength(8, ErrorMessage = "طول {0} نباید بیشتر از {1} باشد")]
        [Required]
        public string ActivationCode { get; set; }

        public DateTime? UsingDate { get; set; }
        public string Ip { get; set; }
    }
}
