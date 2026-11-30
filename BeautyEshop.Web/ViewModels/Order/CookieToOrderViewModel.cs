using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BeautyEshop.Models.Entities.Order;


namespace BeautyEshop.Web.ViewModels.Order
{
    public class CookieToOrderViewModel
    {
        public Models.Entities.Order.Order Order { get; set; }
        public List<OrderDetail> OrderDetails { get; set; }
    }
}