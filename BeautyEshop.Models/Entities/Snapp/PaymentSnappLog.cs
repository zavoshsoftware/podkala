using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.Snapp
{
    public class PaymentSnappLog : BaseEntity
    {
        public long OrderId { get; set; }
        public int UniqeOrderId { get; set; }
        public string PaymentToken { get; set; }
        public string Status { get; set; }
        public string JwtToken { get; set; }
    }
}
