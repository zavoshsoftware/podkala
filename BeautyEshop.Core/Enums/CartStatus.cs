using System.ComponentModel.DataAnnotations;

namespace Core.Enums
{
    public enum CartStatus
    {
        [Display(Name = "فعال")]
        Active = 1,

        [Display(Name = "رهاشده")]
        Abandoned = 2,

        [Display(Name = "یادآوری ارسال شده")]
        Reminded = 3,

        [Display(Name = "تبدیل به سفارش")]
        Converted = 4,
    }
}
