using BeautyEshop.Models.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BeautyEshop.Web.ViewModels.Admin
{
    public class UnavailableProductFormViewModel
    {
        public List<UnavailableProductForm> UnavailableProductForms { get; set; }
        public List<Models.Entities.Product.Product> UniqueProducts { get; set; }
    }
}