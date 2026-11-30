using BeautyEshop.Models.Entities.Order;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BeautyEshop.Web.ViewModels.Report
{
    public class FactorReportViewModel
    {
        public int StartCode { get; set; }
        public int EndCode { get; set; }

        public List<FactorAddress> FactorAddresses { get; set; }
        public List<FactorDetail> FactorDetails { get; set; }
        //public string PrintDate { get; set; }
        public List<FactorStatus> FactorStatuses { get; set; }
    }

    public class FactorAddress
    {
        public string ReceiverFullName { get; set; }
        public string ReceiverPhoneNumber { get; set; }
        public string ReceiverAddress { get; set; }
        public string ReceiverProvince { get; set; }
        public string ReceiverCity { get; set; }
        public string ReceiverPostalCode { get; set; }
        public string ReceiverDescription { get; set; }
        public long OrderId { get; set; }
    }
    public class FactorDetail
    {
        public Models.Entities.Order.Order Order { get; set; }
        public List<Models.Entities.Order.OrderDetail> OrderDetails { get; set; }

    }
    public class FactorStatus
    {
        public int Id { get; set; }
        public string Title { get; set; }
    }
}