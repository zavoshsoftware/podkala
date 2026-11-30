using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.Order
{
    [DisplayName("کدتخفیف")]
    public class DiscountCode : BaseEntity
    {
        public DiscountCode()
        {
            Orders = new List<Order>();
        }

        [Display(Name = "کد تخفیف")]
        [Required(ErrorMessage = "لطفا {0} را وارد نمایید.")]
        [StringLength(50, ErrorMessage = "طول {0} نباید بیشتر از {1} باشد")]
        public string Code { get; set; }

        [Display(Name = "تاریخ انقضا")]
        [Required(ErrorMessage = "لطفا {0} را وارد نمایید.")]
        public DateTime ExpireDate { get; set; }

        //[Display(Name = "درصدی؟")]
        //public bool IsPercent { get; set; }

        [Display(Name = "درصد تخفیف")]
        [Required(ErrorMessage = "لطفا {0} را وارد نمایید.")]
        public decimal Amount { get; set; }


        [Display(Name = "حداکثر مبلغ سفارش")]
        [Required(ErrorMessage = "لطفا {0} را وارد نمایید.")]
        public decimal MaxAmount { get; set; }

        [Display(Name = "چند بار مصرف")]
        public bool IsMultiUsing { get; set; }

        [Display(Name = "کد عمومی است؟")]
        public bool IsPublic { get; set; }

        [Display(Name = "استفاده شده است؟")]
        public bool IsUsed { get; set; }

        [Display(Name = "امکان استفاده برای محصولات در پروموشن")]
        public bool AvailableInPromotion { get; set; }



        [Display(Name = "امکان استفاده از کد هدیه")]
        public bool IsGiftCode { get; set; }

        public long? UserId { get; set; }
        public virtual User.User User { get; set; }

        public virtual ICollection<Order> Orders { get; set; }

        [NotMapped]
        public string ExpireDateStr
        {
            get
            {
                System.Globalization.PersianCalendar pc = new System.Globalization.PersianCalendar();
                string year = pc.GetYear(ExpireDate).ToString().PadLeft(4, '0');
                string month = pc.GetMonth(ExpireDate).ToString().PadLeft(2, '0');
                string day = pc.GetDayOfMonth(ExpireDate).ToString().PadLeft(2, '0');
                return String.Format("{0}/{1}/{2}", year, month, day);
            }
        }

    }
}
