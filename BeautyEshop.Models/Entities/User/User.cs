


using BeautyEshop.Models.Entities.Order;

namespace BeautyEshop.Models.Entities.User
{
    using BeautyEshop.Models.Entities.Product;
    using Core.Enums;
    using Models.Entities;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    using System.Globalization;
    using System.Linq;
    using System.Reflection;

    public class User : BaseEntity
    {
        public User()
        {
            Orders = new List<Order.Order>();
            DiscountCodes = new List<DiscountCode>();
            UserWalletItems = new List<UserWalletItem>();
            UserProductLikes = new List<UserProductLike>();
            UsersProductVisits = new List<UsersProductVisit>();
        }

        [Display(Name = "شماره همراه")]
        [StringLength(12, ErrorMessage = "طول {0} نباید بیشتر از {1} باشد")]
        public string PhoneNumber { get; set; }

        [Display(Name = "رمز عبور")]
        [StringLength(20, ErrorMessage = "طول {0} نباید بیشتر از {1} باشد")]
        public string Password { get; set; }

        [NotMapped]
        [Display(Name = "نام و نام خانوادگی")]
        public string FullName
        {
            get
            {
                return FirstName + " " + LastName;
            }
        }

        [Display(Name = "نام")]
        [StringLength(300, ErrorMessage = "طول {0} نباید بیشتر از {1} باشد")]
        public string FirstName { get; set; }

        [Display(Name = "نام خانوادگی")]
        [StringLength(300, ErrorMessage = "طول {0} نباید بیشتر از {1} باشد")]
        public string LastName { get; set; }


        [StringLength(256, ErrorMessage = "طول {0} نباید بیشتر از {1} باشد")]
        //[RegularExpression(@"^([a-zA-Z0-9_\-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([a-zA-Z0-9\-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$", ErrorMessageResourceName = "EmailExpersionValidation", ErrorMessageResourceType = typeof(Messages))]
        [Display(Name = "ایمیل")]
        public string Email { get; set; }

        [Display(Name = "نقش کاربر")]
        public string SecurityRole { get; set; }


        public virtual ICollection<Order.Order> Orders { get; set; }
        public virtual ICollection<DiscountCode> DiscountCodes { get; set; }
        public virtual ICollection<UserWalletItem> UserWalletItems { get; set; }
        public virtual ICollection<UserAddress> UserAddresses { get; set; }
        public virtual ICollection<UserProductLike> UserProductLikes { get; set; }
        public virtual ICollection<UsersProductVisit> UsersProductVisits { get; set; }
        public virtual ICollection<UserWalletHistory> UserWalletHistories { get; set; }

        [Display(Name = "موجودی کیف پول")]
        public decimal? WalletAmount { get; set; }

        [StringLength(8, ErrorMessage = "طول {0} نباید بیشتر از {1} باشد")]
        public string Code { get; set; }


        [NotMapped]
        public string SecurityRoleStr
        {
            get
            {
                var type = typeof(SecurityRole);
                var field = type.GetField(SecurityRole);
                if (field != null)
                {
                    var displayAttr = field.GetCustomAttribute<DisplayAttribute>();
                    if (displayAttr != null)
                    {
                        return displayAttr.Name;
                    }
                }
                return SecurityRole;
            }
        }

        [Display(Name = "کد ملی")]
        public string NationalCode { get; set; }
        [Display(Name = "جنسیت")]
        public bool? IsMale { get; set; }

        [Display(Name = "تاریخ تولد")]
        public DateTime? BirthDate { get; set; }
        [NotMapped]
        [Display(Name = "جنسیت")]
        public string IsMaleStr
        {
            get
            {
                if (IsMale != null)
                {
                    if (IsMale == true)
                        return "مرد";
                    else
                        return "زن";
                }
                else
                    return String.Empty;
            }
        }

        [NotMapped]
        [Display(Name = "تاریخ تولد")]
        public string BirthDateStr
        {
            get
            {
                if (BirthDate.HasValue)
                {
                    System.Globalization.PersianCalendar pc = new System.Globalization.PersianCalendar();
                    string year = pc.GetYear(BirthDate.Value).ToString().PadLeft(4, '0');
                    string month = pc.GetMonth(BirthDate.Value).ToString().PadLeft(2, '0');
                    string day = pc.GetDayOfMonth(BirthDate.Value).ToString().PadLeft(2, '0');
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

