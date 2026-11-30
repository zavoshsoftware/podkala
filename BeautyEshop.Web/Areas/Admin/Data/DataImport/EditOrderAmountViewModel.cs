using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BeautyEshop.Web.Areas.Admin.Data.DataImport
{
    public class EditOrderAmountViewModel
    {
        public long OrderId { get; set; }
        public decimal? SubAmount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? ShipmentAmount { get; set; }
        public decimal? PaymentAmount { get; set; }
        public decimal? TotalAmount { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string Description { get; set; }
        public bool IsPaid { get; set; }
    }
}