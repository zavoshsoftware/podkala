using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BeautyEshop.Web.ViewModels.Snapp
{
    public class PaymentSnappUpdateViewModel
    {
        public decimal amount { get; set; }
        public List<CartList> cartList { get; set; }
        public decimal discountAmount { get; set; }
        public string paymentMethodTypeDto { get; set; }
        public string paymentToken { get; set; }
        public int externalSourceAmount { get; set; }
    }
}