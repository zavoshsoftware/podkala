using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; 
using System.Linq;
using System.Web;

namespace BeautyEshop.Models.Entities.Payment
{
    public class PaymentUniqueCodes:BaseEntity
    {
         
        public long OrderId { get; set; }
        public virtual Order.Order Order { get; set; }

        public string Token { get; set; }

     
    }
}