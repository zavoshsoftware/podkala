using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using Core.Enums;

namespace BeautyEshop.Models.Entities.Sms
{
   public class SmsLog : BaseEntity
    {
        [StringLength(12, ErrorMessage = "طول {0} نباید بیشتر از {1} باشد")]
        public string PhoneNumber { get; set; }
        public SmsType SmsType { get; set; }
        public int? SmsPatternCode { get; set; }
        public int SmsCount { get; set; }
    }
}
