using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BeautyEshop.Web.ViewModels.Home
{
    public class DashboardViewModel
    {
        public int UsersCount { get; set; }
        public int TodayOrdersCount { get; set; }
        public int YesterdayOrdersCount { get; set; }
        public decimal TodayOrdersTotalAmount { get; set; }
        public decimal YesterdayTotalOrdersAmount { get; set; }
        public decimal ThisMonthOrdersTotalAmount { get; set; }
        public decimal LastMonthTotalOrdersAmount { get; set; }
        public List<ChartData> DailyOrders { get; set; }
        public List<BestSellingProduct> BestSellingProducts { get; set; }
        public List<TopCustomer> TopCustomers { get; set; }
        public List<LatestArticle> LatestArticles { get; set; }
        public decimal TodayTotalCostsAmount { get; set; }
        public decimal YesterdayTotalCostsAmount { get; set; }
        public decimal ThisMonthTotalCostsAmount { get; set; }
        public decimal LastMonthTotalCostsAmount { get; set; }
        public List<OrderTypePercentageViewModel> OrderByTypePercentages { get; set; }
        public List<OrderPaymentGatewayPercentageViewModel> OrderByPaymentGatewayPercentages { get; set; }
        public List<CostTypePercentageViewModel> CostTypePercentages { get; set; }
        public int SelectedYear { get; set; }
        public int SelectedMonth { get; set; }
        public List<SelectListItem> MonthsList { get; set; }
        public string SelectedMonthName { get; set; }
        public decimal TotalSaleAmount { get; set; }
        public int TotalSaleCount { get; set; }
        public decimal TotalCostAmount { get; set; }
        public decimal AvrageBasketAmount { get; set; }
        public int TotalProductCount { get; set; }
        public int TotalUniqeProductCount { get; set; }
        public decimal TotalProductAmount { get; set; }
        public int ThisMountTotalOrderCount { get; set; }
        public int LastMountTotalOrderCount { get; set; }
        public int ThisMountTotalOrderedProductCount { get; set; }
        public int LastMountTotalOrderedProductCount { get; set; }
    }
    public class ReportDataViewModel
    {
        public int OrdersCount { get; set; } // تعداد سفارشات
        public decimal TotalOrdersAmount { get; set; } // جمع کل سفارشات
        public int TotalProductsCount { get; set; } // تعداد محصولات
        public int CustomersCount { get; set; } // تعداد مشتریان
        public decimal TotalShippingCost { get; set; } // جمع هزینه‌های ارسال
        public decimal TotalDiscountAmount { get; set; } // جمع تخفیفات
        public decimal TotalPurchaseCost { get; set; } // مجموع هزینه خرید
        public decimal Profit { get; set; } // سود کل
    }
    public class ChartData
    {
        public string Date { get; set; }
        public decimal TotalAmount { get; set; }
    }
    public class BestSellingProduct
    {
        public string Barcode { get; set; }
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public decimal Amount { get; set; }
        public int SellCount { get; set; }
        public string Color { get; set; }
        public int Quantity { get; set; }
    }

    public class TopCustomer
    {
        public string Name { get; set; }
        public decimal TotalPurchaseAmount { get; set; }
    }

    public class LatestArticle
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string UrlParam { get; set; }
    }
    public class OrderTypePercentageViewModel
    {
        public string OrderTypeTitle { get; set; }
        public int OrdersCount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Percentage { get; set; }
    }
    public class OrderPaymentGatewayPercentageViewModel
    {
        public string GatewayTitle { get; set; }
        public int OrdersCount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Percentage { get; set; }
    }
    public class CostTypePercentageViewModel
    {
        public string CostTypeTitle { get; set; }
        public int CostsCount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Percentage { get; set; }
    }
}