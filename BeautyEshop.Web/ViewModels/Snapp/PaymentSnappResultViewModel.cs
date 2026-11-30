using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BeautyEshop.Web.ViewModels.Snapp
{
    public class PaymentSnappResultViewModel
    {
        public bool successful { get; set; }
        public Response response { get; set; }

    }

    public class Response
    {
        public string paymentToken { get; set; }
        public string paymentPageUrl { get; set; }
    }
}