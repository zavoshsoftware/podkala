using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.Inventory
{
    public class InventoryEntry:BaseEntity
    {
        [Display(Name = "شماره فاکتور")]
        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        public string FactorCode { get; set; }
        [Display(Name = "فروشنده")]
        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        public string Supplier { get; set; }
        [Display(Name = "تاریخ فاکتور")]
        public DateTime? FactorDate { get; set; }
        [Display(Name = "قیمت کل")]
        [Required(ErrorMessage = "لطفا {0} را وارد کنید")]
        public decimal Amount { get; set; }
        [Display(Name = "تصویر فاکتور")]
        public string FactorAttachment { get; set; }
        [Display(Name = "تصویر رسید")]
        public string PaymentAttachment { get; set; }

        public ICollection<InventoryDetail> InventoryDetails { get; set; }
    }
}
