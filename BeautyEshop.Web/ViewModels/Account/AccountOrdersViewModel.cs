using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BeautyEshop.Web.ViewModels.Account
{
    public class AccountOrdersViewModel
    {
        public List<Models.Entities.Order.Order> Orders { get; set; } = new List<Models.Entities.Order.Order>();
        public Models.Entities.Order.Order SelectedOrder { get; set; }
        public List<Models.Entities.Order.OrderDetail> OrderDetails { get; set; } = new List<Models.Entities.Order.OrderDetail>();
    }
    public class AccountOrderDetailsViewModel
    {
        public Models.Entities.Order.Order Order { get; set; }
        public List<Models.Entities.Order.OrderDetail> OrderDetails { get; set; }
    }
}
