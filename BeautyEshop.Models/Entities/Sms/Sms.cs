using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace BeautyEshop.Models.Entities.Sms
{
   public class Sms:BaseEntity
    {
        public Sms()
        {
            SmsRecievers = new List<SmsReciever>();
        }
        [AllowHtml]
        [DataType(DataType.MultilineText)]
        public string Message { get; set; }
        public string Source { get; set; }
        public virtual ICollection<SmsReciever> SmsRecievers { get; set; }
    }
}
