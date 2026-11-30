using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BeautyEshop.Web.ViewModels.Order
{
    public class ProductInCart
    {
        public Models.Entities.Product.Product Product { get; set; }
        public string RowAmount
        {
            get
            {
                if (Product.IsInPromotion && Product.DiscountAmount != null)
                    return ((Product.DiscountAmount.Value)*Quantity).ToString("n0") + " تومان";

                return ((Product.Amount.Value)*Quantity).ToString("n0") + " تومان";
            }
        }
        public int Quantity { get; set; }
        public string Amount
        {
            get
            {
                if (Product.IsInPromotion && Product.DiscountAmount != null)
                    return (Product.DiscountAmount.Value).ToString("n0") + " تومان";

                return Product.Amount.Value.ToString("n0") + " تومان";
            }
        }
    }
}