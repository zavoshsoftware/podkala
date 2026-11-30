using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.Product
{
    public class UnavailableProductForm : BaseEntity
    {
        public UnavailableProductForm()
        {
            IsAnswered = false;
        }
        [Display(Name = "محصول")]
        public long ProductId { get; set; }
        [Display(Name = "شماره موبایل")]
        public string PhoneNumber { get; set; }
        [Display(Name = "پاسخ داده شده")]
        [DefaultValue(false)]
        public bool IsAnswered { get; set; }

        [Display(Name = "پاسخ داده شده/نشده")]
        public string IsAnsweredStr
        {
            get
            {
                return IsAnswered ? "بله" : "خیر";
            }
        }
        [ForeignKey("ProductId")]
        [Display(Name = "محصول")]
        public virtual Product Product { get; set; }
    }
}