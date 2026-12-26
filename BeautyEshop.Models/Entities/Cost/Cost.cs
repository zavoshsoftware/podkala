using BeautyEshop.Models.Entities.Order;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.Cost
{
    public class Cost : BaseEntity
    {
        public static Cost CreateSnappCommission(decimal totalAmount, DateTime costDate)
        {
            return new Cost
            {
                Amount = totalAmount * 0.11m,
                CreationDate = DateTime.Now,
                CostDate = costDate,
                CostTypeId = 2,
                IsActive = true,
                IsDeleted = false,
                Title = "کارمزد اسنپ"
            };
        }

        [Display(Name = "عنوان")]
        public string Title { get; set; }
        [Display(Name = "نوع هزینه")]
        public long CostTypeId { get; set; }
        [Display(Name = "قیمت")]
        public decimal Amount { get; set; }
        [Display(Name = "تاریخ هزینه")]
        public DateTime CostDate { get; set; }

        public virtual CostType CostType { get; set; }
        public virtual Order.Order Order { get; set; }
        [Display(Name = "کد سفارش")]
        public long? OrderId { get; set; }
        [Display(Name = "پیوست")]
        public string Attachment { get; set; }
        [Display(Name = "تاریخ هزینه")]
        [NotMapped]
        public string CostDateStr
        {
            get
            {
                System.Globalization.PersianCalendar pc = new System.Globalization.PersianCalendar();
                string year = pc.GetYear(CostDate).ToString().PadLeft(4, '0');
                string month = pc.GetMonth(CostDate).ToString().PadLeft(2, '0');
                string day = pc.GetDayOfMonth(CostDate).ToString().PadLeft(2, '0');
                return String.Format("{0}/{1}/{2}", year, month, day);
            }
        }
        [NotMapped]
        public string AmountStr
        {
            get
            {
                return Amount.ToString("n0");
            }
        }
    }
}
