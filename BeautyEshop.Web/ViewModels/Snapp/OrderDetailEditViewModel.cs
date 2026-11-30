using BeautyEshop.Models.Entities.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BeautyEshop.Web.ViewModels.Snapp
{
    public class OrderDetailEditViewModel
    {
        public OrderDetailEditViewModel()
        {
            OrderDetailViewModelList = new List<OrderDetailUpdateViewModel>();
        }
        public string CellNumber { get; set; }
        public string FullName { get; set; }
        public string Address { get; set; }
        public DateTime OrderDate { get; set; }
        public List<OrderDetail> OrderDetails { get; set; }
        public string PostalCode { get; set; }
        public string SubTotal { get; set; }
        public decimal? DiscountAmount { get; set; }
        public string TotalAmount { get; set; }
        public string PaymentAmount { get; set; }
        public string RemainAmount { get; set; }
        public string DetailDescription { get; set; }
        public int Code { get; set; }
        public decimal? ShippmentAmount { get; set; }
        public string DiscountAmountStr { get; set; }
        public string ShippmentAmountStr { get; set; }
        public List<OrderDetailUpdateViewModel> OrderDetailViewModelList { get; set; }
    }

    public class OrderDetailUpdateViewModel
    {
        public long Id { get; set; }
        public string ProductTitle { get; set; }
        public decimal Price { get; set; }
        public decimal Amount { get; set; }
        public string Color { get; set; }
        public string Size { get; set; }
        public int Qty { get; set; }
        public bool IsSent { get; set; }
        public string AmountStr { get; set; }
        public string PriceStr { get; set; }
    }
}