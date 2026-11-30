using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Enums;

namespace BeautyEshop.Models.Entities.Inventory
{
    public class InventoryDetail : BaseEntity
    {
        [Display(Name = "انبار")]
        public long InventoryId { get; set; }
        [Display(Name = "انبار")]
        public virtual Inventory Inventory { get; set; }
        [Display(Name = "کد سفارش")]
        public long? RefrenceId { get; set; }
        [Display(Name = "تعداد")]
        public int Stock { get; set; }
        [Display(Name = "نوع عملیات")]
        public InventoryDetailType InventoryDetailType { get; set; }
        [Display(Name = "تاریخ عملیات")]
        public DateTime TransactionDate { get; set; }

        [Column(TypeName = "Money")]
        [Display(Name = "قیمت خرید")]
        public decimal? PurchasePrice { get; set; }

        [Display(Name = "بار کد محصول")]
        public string Barcode { get; set; }

        [Display(Name = "فاکتور")]
        public long? InventoryEntryId { get; set; }

        public virtual InventoryEntry InventoryEntry { get; set; }

        [NotMapped]
        public string TransactionDateStr
        {
            get
            {
                System.Globalization.PersianCalendar pc = new System.Globalization.PersianCalendar();
                string year = pc.GetYear(TransactionDate).ToString().PadLeft(4, '0');
                string month = pc.GetMonth(TransactionDate).ToString().PadLeft(2, '0');
                string day = pc.GetDayOfMonth(TransactionDate).ToString().PadLeft(2, '0');
                return String.Format("{0}/{1}/{2}", year, month, day);
            }
        }
        [NotMapped]
        public string InventoryDetailTypeStr
        {
            get
            {
                return EnumExtensions.GetDisplayName(InventoryDetailType);
            }
        }
    }
}
