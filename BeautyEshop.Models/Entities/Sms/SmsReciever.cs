using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.Sms
{
   public class SmsReciever:BaseEntity
    {
        public string Name { get; set; }
        [StringLength(12, ErrorMessage = "طول {0} نباید بیشتر از {1} باشد")]
        public string PhoneNumber { get; set; }

        public long SmsId { get; set; }
        public virtual Sms Sms { get; set; }
    }
}
