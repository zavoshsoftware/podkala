using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace BeautyEshop.Web.ViewModels.Report
{
    public class BrandProductReportViewModel
    {
        public List<SelectListItem> Brands { get; set; } = new List<SelectListItem>();
        public List<BrandProductReportRow> Rows { get; set; }
    }

    public class BrandProductReportRow
    {
        public long ProductId { get; set; }
        public string Title { get; set; }
        public string Color { get; set; }
        public string BrandTitle { get; set; }
        public string ImageUrl { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime? FirstOrderDate { get; set; }
        public decimal Quantity { get; set; }
        public long TotalSold { get; set; }
    }
}
