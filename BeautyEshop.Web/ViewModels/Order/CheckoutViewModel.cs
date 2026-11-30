using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BeautyEshop.Models.Entities;
using BeautyEshop.Models.Entities.Payment;
using BeautyEshop.Models.Entities.User;

namespace BeautyEshop.Web.ViewModels.Order
{
    public class CheckoutViewModel : _BaseViewModel
    {
        public List<ProductInCart> Products { get; set; }
        public string SubTotal { get; set; }
        public string ShipmentAmount { get; set; }
        public string WalletAmount { get; set; }
        public decimal RemailToFreeShipmentAmount { get; set; }
        public string Total { get; set; }
        public string DiscountAmount { get; set; }
        public User User { get; set; }
        public List<Province> Provinces { get; set; }
        public List<PaymentGateway> PaymentGateways { get; set; }
    }
}