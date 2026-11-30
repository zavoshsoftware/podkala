using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BeautyEshop.Web.ViewModels.Order
{
    public class OrderDetailReportViewModel
    {
        public long OrderId { get; set; }
        public string ImageUrl { get; set; }
        public string Title { get; set; }
        public string OrderType { get; set; }
        public string CreationDate { get; set; }
        public int Quantity { get; set; }
        public decimal Amount { get; set; }
        public decimal RowAmount { get; set; }
        public string IsPaid { get; set; }
    }
}