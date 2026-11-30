using BeautyEshop.Models.Entities.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Dto
{
    public class OrderDetailDto
    {
        public Order Order { get; set; }
        public List<OrderDetail> OrderDetails { get; set; }
        public List<Order> UserOtherOrders { get; set; }
    }
}
