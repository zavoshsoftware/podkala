using BeautyEshop.Models.Entities.Content;
using BeautyEshop.Web.Helpers;
using BeautyEshop.Web.ViewModels.Home;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Core.Enums;
using System.ComponentModel.DataAnnotations;
using BeautyEshop.Models.Entities.Payment;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class HomeController : BaseController
    {
        public HomeController(ServiceCollections service) : base(service)
        {
        }
        // GET: Admin/Home
        [Authorize(Roles = "SuperAdmin,Admin,Monitoring")]
        public ActionResult Index(int? year = null, int? month = null)
        {
            // تنظیم شروع و پایان امروز
            DateTime todayStart = DateTime.Today;
            DateTime todayEnd = todayStart.AddDays(1).AddSeconds(-1);

            // تنظیم شروع و پایان دیروز
            DateTime yesterdayStart = todayStart.AddDays(-1);
            DateTime yesterdayEnd = todayStart.AddSeconds(-1);

            // تعداد کاربران
            var usersCount = _service._user.ActivteCount();

            // تعداد سفارشات امروز
            var todayOrdersCount = _service._order.ActivteCount(o => o.CreationDate >= todayStart && o.CreationDate <= todayEnd && (o.IsPaid == true && (o.OrderStatus == OrderStatus.Delivered || o.OrderStatus == OrderStatus.Sent || o.OrderStatus == OrderStatus.InProgress || o.OrderStatus == OrderStatus.ReadyToSend)));

            // جمع کل سفارشات امروز
            var todayTotalOrdersAmount = _service._order.GetActiveEntites(o => o.CreationDate >= todayStart && o.CreationDate <= todayEnd && (o.IsPaid == true && (o.OrderStatus == OrderStatus.Delivered || o.OrderStatus == OrderStatus.Sent || o.OrderStatus == OrderStatus.InProgress || o.OrderStatus == OrderStatus.ReadyToSend)))?.Sum(o => o.TotalAmount);

            PersianCalendar persianCalendar = new PersianCalendar();
            DateTime now = DateTime.Now;

            // اگر سال و ماه مشخص نشده، ماه جاری را در نظر بگیر
            int currentYear = year ?? persianCalendar.GetYear(now);
            int currentMonth = month ?? persianCalendar.GetMonth(now);

            // اگر ماه آینده انتخاب شده، سال را کم کن
            int persianCurrentYear = persianCalendar.GetYear(now);
            int persianCurrentMonth = persianCalendar.GetMonth(now);

            if (currentMonth > persianCurrentMonth && currentYear == persianCurrentYear)
            {
                currentYear = persianCurrentYear - 1;
            }

            DateTime firstDayOfMonth = persianCalendar.ToDateTime(currentYear, currentMonth, 1, 0, 0, 0, 0);
            int lastDayOfMonthNumber = persianCalendar.GetDaysInMonth(currentYear, currentMonth);
            DateTime lastDayOfMonth = persianCalendar.ToDateTime(currentYear, currentMonth, lastDayOfMonthNumber, 23, 59, 59, 999);

            // جمع کل سفارشات این ماه (ماه انتخاب شده)
            var selectedMonthTotalOrdersAmount = _service._order.GetActiveEntites(o => o.CreationDate <= lastDayOfMonth &&
                o.CreationDate >= firstDayOfMonth && (o.IsPaid == true && (o.OrderStatus == OrderStatus.Delivered || o.OrderStatus == OrderStatus.Sent || o.OrderStatus == OrderStatus.InProgress || o.OrderStatus == OrderStatus.ReadyToSend)))?
                .Sum(o => o.TotalAmount);

            // محاسبات ماه جاری برای سایر آمار ها (بدون تغییر)
            DateTime currentMonthFirst = persianCalendar.ToDateTime(persianCurrentYear, persianCurrentMonth, 1, 0, 0, 0, 0);
            int currentMonthLastDay = persianCalendar.GetDaysInMonth(persianCurrentYear, persianCurrentMonth);
            DateTime currentMonthLast = persianCalendar.ToDateTime(persianCurrentYear, persianCurrentMonth, currentMonthLastDay, 23, 59, 59, 999);

            var thisMonthTotalOrdersAmount = _service._order.GetActiveEntites(o => o.CreationDate <= currentMonthLast &&
                o.CreationDate >= currentMonthFirst && (o.IsPaid == true && (o.OrderStatus == OrderStatus.Delivered || o.OrderStatus == OrderStatus.Sent || o.OrderStatus == OrderStatus.InProgress || o.OrderStatus == OrderStatus.ReadyToSend)))?
                .Sum(o => o.TotalAmount);

            // تعداد سفارشات دیروز
            var yesterdayOrdersCount = _service._order.ActivteCount(o => o.CreationDate >= yesterdayStart && o.CreationDate <= yesterdayEnd && (o.IsPaid == true && (o.OrderStatus == OrderStatus.Delivered || o.OrderStatus == OrderStatus.Sent || o.OrderStatus == OrderStatus.InProgress || o.OrderStatus == OrderStatus.ReadyToSend)));

            // جمع کل سفارشات دیروز
            var yesterdayTotalOrdersAmount = _service._order.GetActiveEntites(o => o.CreationDate >= yesterdayStart && o.CreationDate <= yesterdayEnd && (o.IsPaid == true && (o.OrderStatus == OrderStatus.Delivered || o.OrderStatus == OrderStatus.Sent || o.OrderStatus == OrderStatus.InProgress || o.OrderStatus == OrderStatus.ReadyToSend)))?.Sum(o => o.TotalAmount);

            // ماه گذشته
            int lastMonth = persianCurrentMonth == 1 ? 12 : persianCurrentMonth - 1;
            int lastMonthYear = persianCurrentMonth == 1 ? persianCurrentYear - 1 : persianCurrentYear;

            // اولین و آخرین روز ماه گذشته
            DateTime firstDayOfLastMonth = persianCalendar.ToDateTime(lastMonthYear, lastMonth, 1, 0, 0, 0, 0);
            int lastDayOfLastMonthNumber = persianCalendar.GetDaysInMonth(lastMonthYear, lastMonth);
            DateTime lastDayOfLastMonth = persianCalendar.ToDateTime(lastMonthYear, lastMonth, lastDayOfLastMonthNumber, 23, 59, 59, 999);

            // جمع کل سفارشات ماه گذشته
            var lastMonthTotalOrdersAmount = _service._order.GetActiveEntites(o => o.CreationDate <= lastDayOfLastMonth &&
                o.CreationDate >= firstDayOfLastMonth && (o.IsPaid == true && (o.OrderStatus == OrderStatus.Delivered || o.OrderStatus == OrderStatus.Sent || o.OrderStatus == OrderStatus.InProgress || o.OrderStatus == OrderStatus.ReadyToSend)))?.Sum(o => o.TotalAmount);

            // تعداد کل سفارشات ماه گذشته
            var lastMonthTotalOrdersCount = _service._order.GetActiveEntites(o => o.CreationDate <= lastDayOfLastMonth &&
                o.CreationDate >= firstDayOfLastMonth && (o.IsPaid == true && (o.OrderStatus == OrderStatus.Delivered || o.OrderStatus == OrderStatus.Sent || o.OrderStatus == OrderStatus.InProgress || o.OrderStatus == OrderStatus.ReadyToSend)))?.Count();

            // تعداد کل سفارشات این ماه (ماه انتخاب شده)
            var thisMonthTotalOrdersCount = _service._order.GetActiveEntites(o => o.CreationDate <= lastDayOfMonth &&
                o.CreationDate >= firstDayOfMonth && (o.IsPaid == true && (o.OrderStatus == OrderStatus.Delivered || o.OrderStatus == OrderStatus.Sent || o.OrderStatus == OrderStatus.InProgress || o.OrderStatus == OrderStatus.ReadyToSend)))?
                .Count();

            // جمع کل هزینه های امروز
            var todayTotalCostsAmount = _service._cost.GetActiveEntites(o => o.CostDate >= todayStart && o.CostDate <= todayEnd)?.Sum(o => o.Amount);
            // جمع کل هزینه های دیروز
            var yesterdayTotalCostsAmount = _service._cost.GetActiveEntites(o => o.CostDate >= yesterdayStart && o.CostDate <= yesterdayEnd)?.Sum(o => o.Amount);

            // جمع کل هزینه های این ماه
            var thisMonthTotalCostsAmount = _service._cost.GetActiveEntites(o => o.CostDate <= currentMonthLast &&
                o.CostDate >= currentMonthFirst)?.Sum(o => o.Amount);
            // جمع کل هزینه های ماه گذشته
            var lastMonthTotalCostsAmount = _service._cost.GetActiveEntites(o => o.CostDate <= lastDayOfLastMonth &&
                o.CostDate >= firstDayOfLastMonth)?.Sum(o => o.Amount);

            // دیتای نمودار خطی فروش برای ماه انتخاب شده
            var orders = _service._order.GetActiveEntites(o => o.CreationDate <= lastDayOfMonth &&
                                                   o.CreationDate >= firstDayOfMonth &&
                                                   (o.IsPaid == true && (o.OrderStatus == OrderStatus.Delivered || o.OrderStatus == OrderStatus.Sent || o.OrderStatus == OrderStatus.InProgress || o.OrderStatus == OrderStatus.ReadyToSend)))
                           .GroupBy(o => o.CreationDate.Date)
                           .Select(g => new
                           {
                               Date = g.Key,
                               TotalAmount = g.Sum(o => o.TotalAmount)
                           })
                           .ToList();

            var dailyOrders = new List<ChartData>();

            // استفاده از تعداد روزهای ماه انتخاب شده
            for (int i = 0; i < lastDayOfMonthNumber; i++)
            {
                DateTime day = firstDayOfMonth.AddDays(i);
                var order = orders.FirstOrDefault(o => o.Date == day);
                dailyOrders.Add(new ChartData
                {
                    Date = $"{persianCalendar.GetDayOfMonth(day)} {GetPersianMonthName(persianCalendar.GetMonth(day))}",
                    TotalAmount = (decimal)(order != null ? order.TotalAmount : 0)
                });
            }

            // سایر کدها بدون تغییر...
            // (کد پرفروش ترین محصولات، برترین مشتریان و غیره)

            // تولید لیست ماه‌ها برای dropdown
            var monthsList = new List<SelectListItem>();
            string[] persianMonthNames = { "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور", "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند" };

            for (int i = 1; i <= 12; i++)
            {
                monthsList.Add(new SelectListItem
                {
                    Value = i.ToString(),
                    Text = persianMonthNames[i - 1],
                    Selected = (i == currentMonth)
                });
            }
            // پرفروش ترین محصولات
            var bestSellingProducts = _service._order.GetActiveEntites(o => (o.IsPaid == true && (o.OrderStatus == OrderStatus.Delivered || o.OrderStatus == OrderStatus.Sent || o.OrderStatus == OrderStatus.InProgress || o.OrderStatus == OrderStatus.ReadyToSend)))
        .SelectMany(o => o.OrderDetails)
        .GroupBy(od => od.ProductId)
        .Select(g => new BestSellingProduct
        {
            Barcode = g.First().Product.Barcode,
            Color = g.First().Product.Color != null ? g.First().Product.Color.Title : "-",
            Quantity = Convert.ToInt32(g.First().Product.Quantity),
            Title = g.First().Product.Title,
            ImageUrl = g.First().Product.Parent.ImageUrl,
            Amount = (decimal)(g.First().Product.IsInPromotion ? g.First().Product.DiscountAmount : g.First().Product.Amount),
            SellCount = g.Sum(od => od.Quantity)
        })
        .OrderByDescending(p => p.SellCount)
        .Take(10)
        .ToList();

            // برترین مشتریان
            var topCustomers = _service._order.GetActiveEntites(o => (o.IsPaid == true && (o.OrderStatus == OrderStatus.Delivered || o.OrderStatus == OrderStatus.Sent || o.OrderStatus == OrderStatus.InProgress || o.OrderStatus == OrderStatus.ReadyToSend)))
        .GroupBy(o => o.UserId)
        .Select(g => new
        {
            CustomerName = g.First().User.FullName,
            TotalPurchaseAmount = g.Sum(o => o.TotalAmount)
        })
        .OrderByDescending(c => c.TotalPurchaseAmount)
        .Take(10)
        .ToList();

            // لیست آخرین مقالات
            var latestArticles = _service._blog.GetActiveEntites()
                .OrderByDescending(a => a.CreationDate)
                .Take(10)
                .Select(a => new
                {
                    BlogId = a.Id,
                    Title = a.Title,
                    UrlParam = a.UrlParam
                })
                .ToList();


            // گرفتن سفارشات پرداخت‌شده برای تفکیک
            var paidOrders = _service._order.GetActiveEntites(o =>
                o.IsPaid == true &&
                (o.OrderStatus == OrderStatus.Delivered || o.OrderStatus == OrderStatus.Sent || o.OrderStatus == OrderStatus.InProgress || o.OrderStatus == OrderStatus.ReadyToSend));

            // محاسبه مجموع کل مبلغ سفارشات
            decimal totalAmountSum = paidOrders.Sum(o => o.TotalAmount);

            // گروه‌بندی بر اساس OrderType
            var orderTypeGroups = paidOrders
                .GroupBy(o => o.OrderType)
                .ToList();

            var orderTypePercentages = new List<OrderTypePercentageViewModel>();

            foreach (var group in orderTypeGroups)
            {
                string orderTypeTitle = "نامشخص";

                if (group.Key.HasValue)
                {
                    var enumValue = (OrderType)group.Key.Value;
                    var displayAttr = enumValue.GetType()
                        .GetField(enumValue.ToString())
                        .GetCustomAttributes(typeof(DisplayAttribute), false)
                        .FirstOrDefault() as DisplayAttribute;

                    orderTypeTitle = displayAttr?.Name ?? enumValue.ToString();
                }

                decimal groupAmountSum = group.Sum(o => o.TotalAmount);

                orderTypePercentages.Add(new OrderTypePercentageViewModel
                {
                    OrderTypeTitle = orderTypeTitle,
                    OrdersCount = group.Count(),
                    TotalAmount = groupAmountSum,
                    Percentage = totalAmountSum == 0 ? 0 : Math.Round(groupAmountSum * 100 / totalAmountSum, 2)
                });
            }

            //order by payment gateway

            // گرفتن لیست درگاه‌ها برای دستیابی به عنوان
            var gateways = _service._paymentGateway.GetAll().ToList();

            var orderByGatewayGroups = paidOrders
                .GroupBy(o => o.PaymentGatewayId)
                .ToList();

            var orderByGatewayPercentages = new List<OrderPaymentGatewayPercentageViewModel>();

            foreach (var group in orderByGatewayGroups)
            {
                string gatewayTitle = "نامشخص";

                if (group.Key.HasValue)
                {
                    var gateway = gateways.FirstOrDefault(g => g.Id == group.Key.Value);
                    if (gateway != null)
                    {
                        gatewayTitle = gateway.Title;
                    }
                }

                decimal groupAmountSum = group.Sum(o => o.TotalAmount);

                orderByGatewayPercentages.Add(new OrderPaymentGatewayPercentageViewModel
                {
                    GatewayTitle = gatewayTitle,
                    OrdersCount = group.Count(),
                    TotalAmount = groupAmountSum,
                    Percentage = totalAmountSum == 0 ? 0 : Math.Round(groupAmountSum * 100 / totalAmountSum, 2)
                });
            }

            //هزینه ها به تفکیک نوع هزینه

            var costs = _service._cost.GetActiveEntites().ToList();

            // مجموع کل هزینه‌ها
            decimal totalCostsAmount = costs.Sum(c => c.Amount);

            // گرفتن لیست کاست‌تایپ‌ها
            var costTypes = _service._costType.GetActiveEntites().ToList();

            // گروه‌بندی هزینه‌ها بر اساس CostTypeId
            var costTypeGroups = costs
                .GroupBy(c => c.CostTypeId)
                .ToList();

            var costTypePercentages = new List<CostTypePercentageViewModel>();

            foreach (var group in costTypeGroups)
            {
                string costTypeTitle = "";


                var costType = costTypes.FirstOrDefault(ct => ct.Id == group.Key);
                if (costType != null)
                {
                    costTypeTitle = costType.Title;
                }


                decimal groupAmountSum = group.Sum(c => c.Amount);

                costTypePercentages.Add(new CostTypePercentageViewModel
                {
                    CostTypeTitle = costTypeTitle,
                    CostsCount = group.Count(),
                    TotalAmount = groupAmountSum,
                    Percentage = totalCostsAmount == 0 ? 0 : Math.Round(groupAmountSum * 100 / totalCostsAmount, 2)
                });
            }

            //جمع کل هزینه ها
            var totalCostAmount = _service._cost.GetActiveEntites()?.Sum(o => o.Amount);


            //جمع کل فروش ها
            var totalSaleAmount = _service._order.GetActiveEntites(c => c.IsPaid)?.Sum(o => o.TotalAmount);


            //تعداد کل فروش ها
            var totalSaleCount = _service._order.GetActiveEntites(c => c.IsPaid)?.Count();


            //میانگین سبد خرید
            var paidOrdersCount = paidOrders.Count();
            var avrageBasketSize = paidOrdersCount == 0 ? 0 : totalAmountSum / paidOrdersCount;

            //تعداد کل محصولات
            var totalProductCount = _service._product.GetActiveEntites(c => c.Quantity > 0 && c.IsAvailable && c.ParentId != null)?.Sum(c => c.Quantity);


            //تعداد کل محصولات یوینیک
            var totalUniqeProductCount = _service._product.GetActiveEntites(c => c.Quantity > 0 && c.IsAvailable && c.ParentId != null)?.Count();

            //جمع مبلغ کل محصولات یوینیک
            var totalProductAmount = _service._product.GetActiveEntites(c => c.Quantity > 0 && c.IsAvailable && c.ParentId != null)?.Sum(c => c.Quantity * c.Amount);
            // تعداد کل محصولات فروخته شده این ماه (ماه انتخاب شده)
            var thisMonthTotalOrderedProductCount = paidOrders
                .Where(o =>
                    o.CreationDate >= firstDayOfMonth &&
                    o.CreationDate <= lastDayOfMonth)
                .SelectMany(o => o.OrderDetails)
                .Sum(od => (int?)od.Quantity) ?? 0;
            // تعداد کل محصولات فروخته شده ماه گذشته
            var lastMonthTotalOrderedProductCount = paidOrders
                .Where(o =>
                    o.CreationDate >= firstDayOfLastMonth &&
                    o.CreationDate <= lastDayOfLastMonth)
                .SelectMany(o => o.OrderDetails)
                .Sum(od => (int?)od.Quantity) ?? 0;

            DashboardViewModel dashboardViewModel = new DashboardViewModel();

            dashboardViewModel.TotalProductCount = (int)totalProductCount;
            dashboardViewModel.TotalUniqeProductCount = (int)totalUniqeProductCount;
            dashboardViewModel.TotalProductAmount = (decimal)totalProductAmount;
            dashboardViewModel.AvrageBasketAmount = avrageBasketSize;
            dashboardViewModel.TotalCostAmount = (decimal)(totalCostAmount ?? 0);
            dashboardViewModel.TotalSaleAmount = (decimal)(totalSaleAmount ?? 0);
            dashboardViewModel.TotalSaleCount = (int)(totalSaleCount);
            dashboardViewModel.UsersCount = usersCount;
            dashboardViewModel.YesterdayOrdersCount = yesterdayOrdersCount;
            dashboardViewModel.TodayOrdersCount = todayOrdersCount;
            dashboardViewModel.YesterdayTotalOrdersAmount = (decimal)(yesterdayTotalOrdersAmount ?? 0);
            dashboardViewModel.TodayOrdersTotalAmount = (decimal)(todayTotalOrdersAmount ?? 0);
            dashboardViewModel.ThisMonthOrdersTotalAmount = (decimal)(thisMonthTotalOrdersAmount ?? 0);
            dashboardViewModel.TodayTotalCostsAmount = (decimal)(todayTotalCostsAmount ?? 0);
            dashboardViewModel.YesterdayTotalCostsAmount = (decimal)(yesterdayTotalCostsAmount ?? 0);
            dashboardViewModel.LastMonthTotalOrdersAmount = (decimal)(lastMonthTotalOrdersAmount ?? 0);
            dashboardViewModel.ThisMonthTotalCostsAmount = (decimal)(thisMonthTotalCostsAmount ?? 0);
            dashboardViewModel.LastMonthTotalCostsAmount = (decimal)(lastMonthTotalCostsAmount ?? 0);
            dashboardViewModel.DailyOrders = dailyOrders;
            dashboardViewModel.SelectedYear = currentYear;
            dashboardViewModel.SelectedMonth = currentMonth;
            dashboardViewModel.MonthsList = monthsList;
            dashboardViewModel.SelectedMonthName = persianMonthNames[currentMonth - 1];
            dashboardViewModel.BestSellingProducts = bestSellingProducts;
            dashboardViewModel.TopCustomers = topCustomers.Select(c => new TopCustomer
            {
                Name = c.CustomerName,
                TotalPurchaseAmount = (decimal)c.TotalPurchaseAmount
            }).ToList();

            dashboardViewModel.LatestArticles = latestArticles.Select(a => new LatestArticle
            {
                Id = a.BlogId,
                Title = a.Title,
                UrlParam = a.UrlParam
            }).ToList();
            dashboardViewModel.OrderByTypePercentages = orderTypePercentages;
            dashboardViewModel.OrderByPaymentGatewayPercentages = orderByGatewayPercentages;
            dashboardViewModel.CostTypePercentages = costTypePercentages;
            dashboardViewModel.ThisMountTotalOrderCount = (int)thisMonthTotalOrdersCount;
            dashboardViewModel.LastMountTotalOrderCount = (int)lastMonthTotalOrdersCount;
            dashboardViewModel.ThisMountTotalOrderedProductCount = thisMonthTotalOrderedProductCount;
            dashboardViewModel.LastMountTotalOrderedProductCount = lastMonthTotalOrderedProductCount;
            return View(dashboardViewModel);
        }


        public JsonResult SaveEditorImage(HttpPostedFileBase fileupload_ImageUrl)
        {
            if (fileupload_ImageUrl != null)
            {
                string filename = Path.GetFileName(fileupload_ImageUrl.FileName);
                string newFilename = Guid.NewGuid().ToString().Replace("-", string.Empty)
                                     + Path.GetExtension(filename);

                string uploadsPath = Path.Combine(Server.MapPath("~/Uploads/TextEditor"));
                Directory.CreateDirectory(uploadsPath);

                string newFilenameUrl = Path.Combine("/Uploads/TextEditor", newFilename);
                string physicalFilename = Path.Combine(uploadsPath, newFilename);

                fileupload_ImageUrl.SaveAs(physicalFilename);

                return Json(new { success = true, fileUrl = newFilenameUrl }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { success = false, fileUrl = string.Empty }, JsonRequestBehavior.AllowGet);
            }
        }

        private string GetPersianMonthName(int month)
        {
            string[] monthNames = { "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور", "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند" };
            return monthNames[month - 1];
        }

        [Authorize(Roles = "SuperAdmin,Monitoring")]
        public ActionResult OrdersByDateReport(string fromDateText = null, string toDateText = null)
        {
            //گزارشات بر اساس تاریخ
            var yesterday = DateTime.Now.AddDays(-1);
            var tomorrow = DateTime.Now.AddDays(1);
            DashboardViewModel dashboardViewModel = new DashboardViewModel();


            ViewBag.StartDate = string.IsNullOrEmpty(fromDateText) ? DateConvertor.ToPersianDate(yesterday) : fromDateText;
            ViewBag.EndDate = string.IsNullOrEmpty(toDateText) ? DateConvertor.ToPersianDate(tomorrow) : toDateText;

            var fromDate = string.IsNullOrEmpty(fromDateText) ? yesterday : DateConvertor.ToGregorianDate(fromDateText);
            var toDate = string.IsNullOrEmpty(toDateText) ? tomorrow : DateConvertor.ToGregorianDate(toDateText);

            // سفارشات بر اساس تاریخ انتخاب شده
            var ordersInDateRange = _service._order.GetActiveEntites(o => o.CreationDate >= fromDate && o.CreationDate <= toDate && (o.IsPaid == true || o.OrderStatus == OrderStatus.Delivered || o.OrderStatus == OrderStatus.Sent || o.OrderStatus == OrderStatus.InProgress || o.OrderStatus == OrderStatus.ReadyToSend));
            var ordersCount = ordersInDateRange.Count();
            var totalOrdersAmount = ordersInDateRange.Sum(o => o.TotalAmount);
            var totalProductsCount = ordersInDateRange.SelectMany(o => o.OrderDetails).Sum(od => od.Quantity);
            var customersCount = ordersInDateRange.Select(o => o.UserId).Distinct().Count();
            var totalShippingCost = ordersInDateRange.Sum(o => o.ShipmentAmount);
            var totalDiscountAmount = ordersInDateRange.Sum(o => o.DiscountAmount);
            var totalPurchaseCost = ordersInDateRange.SelectMany(o => o.OrderDetails)
                                                     .Where(od => od.Product.PurchasePrice.HasValue)
                                                     .Sum(od => od.Quantity * od.Product.PurchasePrice.Value);
            var profit = totalOrdersAmount - totalPurchaseCost;

            ReportDataViewModel reportData = new ReportDataViewModel
            {
                OrdersCount = ordersCount,
                TotalOrdersAmount = totalOrdersAmount,
                TotalProductsCount = totalProductsCount,
                CustomersCount = customersCount,
                TotalShippingCost = (decimal)totalShippingCost,
                TotalDiscountAmount = (decimal)totalDiscountAmount,
                TotalPurchaseCost = totalPurchaseCost,
                Profit = profit
            };


            return View(reportData);
        }

    }
}