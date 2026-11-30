using BeautyEshop.Models.Entities.Order;
using BeautyEshop.Models.Entities.Payment;
using BeautyEshop.Models.Entities.Product;
using BeautyEshop.Web.Helpers;
using BeautyEshop.Web.ViewModels.Order;
using BeautyEshop.Web.ViewModels.Report;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using System.Data;
using System.Data.Entity;

namespace BeautyEshop.Web.Areas.Admin.Controllers
{
    public class ReportsController : BaseController
    {
        public ReportsController(ServiceCollections service) : base(service)
        {
        }
        [Authorize(Roles = "SuperAdmin,Admin,Monitoring")]
        public ActionResult FactorReport(int? startCode, int? endCode, FactorType? factorType, OrderStatus? orderStatus)
        {
            var model = new FactorReportViewModel();
            model.FactorStatuses = GetFactorStatuses();
            if (startCode.HasValue && endCode.HasValue && factorType.HasValue)
            {
                if (orderStatus == null)
                    orderStatus = OrderStatus.InProgress;
                var orders = _service._order.GetActiveEntites(o => o.IsPaid && o.OrderStatus == orderStatus).ToList();

                orders = orders.Where(o => o.Id >= startCode && o.Id <= endCode).ToList();

                if (factorType == FactorType.FactorAddress)
                {
                    model.FactorAddresses = orders.Select(o => new FactorAddress
                    {
                        ReceiverFullName = o.User?.FullName,
                        ReceiverPhoneNumber = o.User?.PhoneNumber,
                        ReceiverAddress = o.Address,
                        ReceiverCity = o.UserAddress?.City?.Title,
                        ReceiverProvince = o.UserAddress?.City?.Province?.Title,
                        ReceiverPostalCode = o.PostalCode,
                        ReceiverDescription = o.CustomerDescription,
                        OrderId = o.Id
                    }).ToList();
                }
                else if (factorType == FactorType.FullOrderFactor)
                {
                    model.FactorDetails = orders.Select(o => new FactorDetail
                    {
                        Order = o,
                        OrderDetails = o.OrderDetails.Where(od => od.IsDeleted == false && od.IsActive).ToList()
                    }).ToList();
                }

                //model.PrintDate = Helpers.DateConvertor.ToPersianDate(DateTime.Now);
            }

            return View(model);
        }

        public List<FactorStatus> GetFactorStatuses()
        {
            return Enum.GetValues(typeof(OrderStatus))
                       .Cast<OrderStatus>()
                       .Select(e => new FactorStatus
                       {
                           Id = (int)e,
                           Title = e.GetType()
                                    .GetMember(e.ToString())
                                    .FirstOrDefault()?
                                    .GetCustomAttribute<DisplayAttribute>()?
                                    .Name ?? e.ToString()
                       })
                       .ToList();
        }



        public ActionResult OrderDetailReportByType(string startDateString, string endDateString, OrderType? orderType)
        {
            DateTime startDate = string.IsNullOrEmpty(startDateString) ? DateTime.Now.AddDays(-1) : DateConvertor.ToGregorianDate(startDateString);
            DateTime endDate = string.IsNullOrEmpty(endDateString) ? DateTime.Now : DateConvertor.ToGregorianDate(endDateString);
            ViewBag.StartDateString = startDate;
            ViewBag.EndDateString = endDate;
            ViewBag.OrderType = orderType;
            var orderTypeList = Enum.GetValues(typeof(OrderType))
                .Cast<OrderType>()
                .Select(x => new SelectListItem { Value = ((int)x).ToString(), Text = x.GetDisplayName() })
                .ToList();
            orderTypeList.Insert(0, new SelectListItem { Value = "", Text = "همه" });
            ViewBag.OrderTypeList = orderTypeList;
            var orders = GetOrderDetails(startDate, endDate, orderType);
            return View(orders);
        }
        public List<OrderDetailReportViewModel> GetOrderDetails(DateTime startDate, DateTime endDate, OrderType? orderType)
        {
            endDate = endDate.AddDays(1);
            List<OrderDetail> orderDetails = _service._orderDetail.GetActiveEntites(o => o.Order!=null && o.Order.IsDeleted==false && o.Order.IsActive
            && o.Order.CreationDate >= startDate && o.Order.CreationDate < endDate).ToList();

            if (orderType != null)
                orderDetails = orderDetails.Where(o => o.Order.OrderType == orderType).ToList();

            orderDetails = orderDetails.OrderByDescending(o => o.CreationDate).ThenByDescending(o=>o.OrderId).ToList();
            List<OrderDetailReportViewModel> ordersExports = orderDetails.Select(orderDetail => new OrderDetailReportViewModel
            {
                OrderId = orderDetail.OrderId,
                Title = orderDetail.Product.Title,
                OrderType = orderDetail.Order.OrderTypeStr,
                ImageUrl = orderDetail.Product.ParentId!=null?orderDetail.Product.Parent.ImageUrl : orderDetail.Product.ImageUrl,
                Quantity = orderDetail.Quantity,
                Amount = orderDetail.Amount,
                RowAmount = orderDetail.RowAmount,
                CreationDate = orderDetail.Order.CreationDateStr,
                IsPaid = orderDetail.Order.IsPaid == true ? "تسویه شده" : "تسویه نشده"
            }).ToList();

            return ordersExports;
        }
        [Authorize(Roles = "SuperAdmin,Admin,Monitoring")]
        public ActionResult BrandProductReport(long[] brandIds)
        {
            var model = new BrandProductReportViewModel();
            var selected = brandIds ?? new long[0];
            model.Brands = _service._brand.GetActiveEntites()
                .OrderBy(b => b.Title)
                .Select(b => new SelectListItem { Value = b.Id.ToString(), Text = b.Title, Selected = selected.Contains(b.Id) })
                .ToList();

            if (selected.Length == 0)
                return View(model);

            // محصول اصلی هر برند به‌همراه فرزندانش (هر فرزند یک رنگ/مدل است و فروش روی آن ثبت می‌شود)
            var parents = _service._product
                .GetActiveEntites(p => p.ParentId == null && p.BrandId != null && selected.Contains(p.BrandId.Value))
                .ToList();
            var parentIds = parents.Select(p => p.Id).ToList();
            var children = _service._product
                .GetActiveEntites(p => p.ParentId != null && parentIds.Contains(p.ParentId.Value))
                .ToList();
            var allIds = parentIds.Concat(children.Select(c => c.Id)).ToList();

            // فقط سفارش‌های پرداخت‌شده و لغو‌نشده فروش حساب می‌شوند
            var sold = _service._orderDetail
                .GetActiveEntites(od => allIds.Contains(od.ProductId) && od.Order.IsPaid
                                        && od.Order.IsActive && !od.Order.IsDeleted
                                        && od.Order.OrderStatus != OrderStatus.Canceled)
                .Select(od => new { od.ProductId, od.Quantity, Date = od.Order.CreationDate })
                .ToList()
                .GroupBy(x => x.ProductId)
                .ToDictionary(g => g.Key, g => new { Total = g.Sum(x => (long)x.Quantity), First = g.Min(x => x.Date) });

            var childrenByParent = children.ToLookup(c => c.ParentId.Value);

            BrandProductReportRow MakeRow(Product parent, Product item, string color)
            {
                var s = sold.ContainsKey(item.Id) ? sold[item.Id] : null;
                return new BrandProductReportRow
                {
                    ProductId = item.Id,
                    Title = parent.Title,
                    Color = color,
                    BrandTitle = parent.Brand?.Title,
                    ImageUrl = !string.IsNullOrEmpty(item.ImageUrl) ? item.ImageUrl : parent.ImageUrl,
                    CreationDate = item.CreationDate,
                    FirstOrderDate = s?.First,
                    Quantity = item.Quantity,
                    TotalSold = s?.Total ?? 0
                };
            }

            var rows = new List<BrandProductReportRow>();
            foreach (var p in parents.OrderBy(p => p.Brand.Title).ThenBy(p => p.Title))
            {
                var kids = childrenByParent[p.Id].OrderBy(k => k.Id).ToList();
                if (!kids.Any() || sold.ContainsKey(p.Id))
                    rows.Add(MakeRow(p, p, kids.Any() ? "بدون رنگ" : (p.Color?.Title ?? "-")));
                foreach (var k in kids)
                    rows.Add(MakeRow(p, k, k.Color?.Title ?? k.Size ?? "-"));
            }
            model.Rows = rows;

            return View(model);
        }


        [HttpPost]
        public ActionResult OrderDetailByOrderTypePrint(List<OrderDetailReportViewModel> orderDetailsList)
        {
            return PartialView("_OrderDetailTablePartial", orderDetailsList);
        }
    }
}
