using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BeautyEshop.Web.ViewModels.Order
{
    public class CartViewModel:_BaseViewModel
    {
        public List<ProductInCart> Products { get; set; }
        public List<Models.Entities.Payment.PaymentGateway> PaymentGateways { get; set; }
        public List<System.Web.Mvc.SelectListItem> Provinces { get; set; }
        public Models.Entities.User.User CheckoutCustomer { get; set; }
        public string SubTotal { get; set; }
        public string ShipmentAmount { get; set; }
        public decimal RemailToFreeShipmentAmount { get; set; }
        public string Total { get; set; }
        public string DiscountAmount { get; set; }
        public List<Models.Entities.Product.Product> RelatedProducts { get; set; }
        public string SuggestionTitle { get; set; }
        public string SuggestionSubtitle { get; set; }
        public decimal FreeShipmentAmountMaxLimit { get; set; }
    }
}