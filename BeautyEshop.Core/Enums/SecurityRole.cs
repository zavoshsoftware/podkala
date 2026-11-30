using System.ComponentModel.DataAnnotations;

namespace Core.Enums
{
    public class SecurityRole
    {
        [Display(Name ="مدیر کل")]
        public const string SuperAdmin = "SuperAdmin";

        [Display(Name ="مدیر")]
        public const string Admin = "Admin";
        [Display(Name ="مانیتورینگ")]
        public const string Monitoring = "Monitoring";
         

        [Display(Name = "مشتری")]
        public const string Customer = "Customer";

        [Display(Name = "پیام رسان")]
        public const string MessageUser = "MessageUser";
    }
}
