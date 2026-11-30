using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc; 
namespace BeautyEshop.Models.Entities
{
    public class BaseEntity : object
    {

        public BaseEntity()
        { 
        }


        [Display(Name = "شناسه اصلی")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [DefaultValue(true)]
        [Display(Name = "فعال")]
        public bool IsActive { get; set; }


        [Display(Name = "فعال/غیرفعال")]
        public string IsActiveStr {
            get
            {
                return IsActive ? "بله" : "خیر";
            } 
        }


        [Display(Name = "تاریخ ایجاد")]
        public System.DateTime CreationDate { get; set; }
        [Display(Name = "کاربر سازنده")]
        public long? CreatorUserId { get; set; }
        [Display(Name = "آخرین کاربر ویرایش کننده")]
        public long? LastModifierUserId { get; set; }
        [Display(Name = "تاریخ آخرین ویرایش")]
        public System.DateTime? LastModifiedDate { get; set; }


        [System.ComponentModel.DefaultValue(false)]
        [Display(Name = "حذف شده؟")]
        public bool IsDeleted { get; set; }



        [Display(Name = "حذف شده؟")]
        [NotMapped]
        public string IsDeletedStr {
            
            get 
            { 
                return IsDeleted?"بله":"خیر";
            } 
        }


        [Display(Name = "تاریخ حذف")]
        public System.DateTime? DeletionDate { get; set; }
      
        [AllowHtml]
        [DataType(DataType.MultilineText)]
        [Display(Name = "یادداشت")]
        public string Description { get; set; }


        [Display(Name = "تاریخ ایجاد")]
        [NotMapped]
        public string CreationDateStr
        {
            get
            {
                System.Globalization.PersianCalendar pc = new System.Globalization.PersianCalendar();
                string year = pc.GetYear(CreationDate).ToString().PadLeft(4, '0');
                string month = pc.GetMonth(CreationDate).ToString().PadLeft(2, '0');
                string day = pc.GetDayOfMonth(CreationDate).ToString().PadLeft(2, '0');
                return String.Format("{0}/{1}/{2}", year, month, day);
            }
        }


        [Display(Name = "تاریخ آخرین ویرایش")]
        [NotMapped]
        public string LastModifiedDateStr
        {
            get
            {
                if (LastModifiedDate.HasValue)
                {
                    System.Globalization.PersianCalendar pc = new System.Globalization.PersianCalendar();
                    string year = pc.GetYear(LastModifiedDate.Value).ToString().PadLeft(4, '0');
                    string month = pc.GetMonth(LastModifiedDate.Value).ToString().PadLeft(2, '0');
                    string day = pc.GetDayOfMonth(LastModifiedDate.Value).ToString().PadLeft(2, '0');
                    return String.Format("{0}/{1}/{2}", year, month, day);
                }

                else
                {
                    return string.Empty;
                }
            }
        }
 



    }
}
