using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.Digipay
{
    public class PaymentDigipayLog : BaseEntity
    {
        public long OrderId { get; set; }


        public string Status { get; set; }


        public string providerId { get; set; }


        public string trackingCode { get; set; }


        public decimal amount { get; set; }
        [DefaultValue(0)]


        public int? Type { get; set; }


    }
}
