using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Web;

namespace BeautyEshop.Models.Entities.Payment

{
    public class ZarinpallAuthority:BaseEntity
    {
        [MaxLength(100, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        public string Authority { get; set; }
        public long OrderId { get; set; }
        public virtual Order.Order Order { get; set; }
        public decimal Amount { get; set; }
        
    }
}