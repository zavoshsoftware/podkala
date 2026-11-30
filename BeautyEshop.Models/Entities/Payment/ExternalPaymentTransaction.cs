using System;
using System.ComponentModel.DataAnnotations;
using BeautyEshop.Models.Entities;

namespace BeautyEshop.Models.Entities.Payment
{
    /// <summary>
    /// یک تراکنش پرداخت زرین‌پال که از یک پروژه‌ی بیرونی از طریق API ساخته می‌شود.
    /// این پروژه فقط نقش واسط درگاه را دارد و بعد از پرداخت، کاربر را به
    /// <see cref="ClientCallbackUrl"/> برمی‌گرداند.
    /// </summary>
    public class ExternalPaymentTransaction : BaseEntity
    {
        /// <summary>مبلغ به تومان (همان واحدی که به SDK زرین‌پال پاس داده می‌شود).</summary>
        public long Amount { get; set; }

        [MaxLength(20)]
        public string Mobile { get; set; }

        /// <summary>توضیح تراکنش که روی صفحه‌ی درگاه نمایش داده می‌شود.</summary>
        [MaxLength(500)]
        public string PaymentDescription { get; set; }

        /// <summary>
        /// آدرسی در پروژه‌ی فراخواننده که کاربر بعد از پایان پرداخت (موفق یا ناموفق)
        /// به آن ریدایرکت می‌شود.
        /// </summary>
        [MaxLength(1000)]
        public string ClientCallbackUrl { get; set; }

        /// <summary>شناسه‌ی تراکنش/سفارش در سمت پروژه‌ی فراخواننده.</summary>
        [MaxLength(200)]
        public string ClientReference { get; set; }

        /// <summary>Authority دریافتی از زرین‌پال در مرحله‌ی درخواست پرداخت.</summary>
        [MaxLength(100)]
        public string Authority { get; set; }

        /// <summary>وضعیت تراکنش: Pending | Success | Failed</summary>
        [MaxLength(20)]
        public string Status { get; set; }

        /// <summary>شماره‌ی پیگیری (RefID) دریافتی از زرین‌پال بعد از verify موفق.</summary>
        [MaxLength(50)]
        public string RefId { get; set; }

        /// <summary>کد وضعیت خام برگشتی از زرین‌پال در مرحله‌ی verify.</summary>
        public int? GatewayStatusCode { get; set; }

        public DateTime? VerifiedDate { get; set; }
    }
}
