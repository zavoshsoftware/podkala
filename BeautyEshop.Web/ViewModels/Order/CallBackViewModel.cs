using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BeautyEshop.Models.Entities.Order;


namespace BeautyEshop.Web.ViewModels.Order
{
    public class CallBackViewModel:_BaseViewModel
    {
        public bool IsSuccess { get; set; }
        public string RefrenceId { get; set; }
        public string OrderCode { get; set; }
        public List<OrderDetail> OrderDetails { get; set; }
        public Models.Entities.Order.Order Order { get; set; }
    }
}