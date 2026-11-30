using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BeautyEshop.Web.ViewModels.Snapp
{
    public class PaymentSnappViewModel
    {
        public long amount { get; set; }
        public List<CartList> cartList { get; set; }
        public long discountAmount { get; set; }
        public long externalSourceAmount { get; set; }
        public string mobile { get; set; }
        public string paymentMethodTypeDto { get; set; }
        public string returnURL { get; set; }
        public int transactionId { get; set; }
    }
    public class cartItem
    {
        public long amount { get; set; }
        public string category { get; set; }
        public int count { get; set; }
        public int id { get; set; }
        public string name { get; set; }
        public int commissionType { get; set; }
    }
    public class CartList
    {
        public int cartId { get; set; }
        public List<cartItem> cartItems { get; set; }
        public bool isShipmentIncluded { get; set; }
        public bool isTaxIncluded { get; set; }
        public long shippingAmount { get; set; }
        public long taxAmount { get; set; }
        public long totalAmount { get; set; }
    }
}