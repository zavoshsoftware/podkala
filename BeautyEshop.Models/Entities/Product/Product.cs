using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Web.Mvc;
using BeautyEshop.Models.Entities.Order;
using BeautyEshop.Models.Entities.User;

namespace BeautyEshop.Models.Entities.Product
{
    [DisplayName("محصول")]
    public class Product : BaseEntity
    {

        public Product()
        {
            OrderDetails = new List<OrderDetail>();
            Products = new List<Product>();
            ProductImages = new List<ProductImage>();
            ProductTags = new List<ProductTag>();
            ProductSpecs = new List<ProductSpec>();
            UserProductLikes = new List<UserProductLike>();
            UsersProductVisits = new List<UsersProductVisit>();
            IsUpsell = false;
            ProductPriceChangeHistories = new List<ProductPriceChangeHistory>();
            UnavailableProductForms = new List<UnavailableProductForm>();
        }

        [Display(Name = "الویت")]
        public int Order { get; set; }

        [Display(Name = "الویت در صفحه تخفیف")]
        public int OrderInSale { get; set; }

        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "فیلد {0} الزامی است.")]
        [MaxLength(500, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        public string Title { get; set; }

        [Display(Name = "عنوان انگلیسی")]
        [MaxLength(500, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        public string TitleEn { get; set; }

        [Display(Name = "پارامتر Url")]
        [MaxLength(500, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        public string UrlParam { get; set; }

        [MaxLength(200)]
        [Display(Name = "تصویر")]
        public string ImageUrl { get; set; }

        [MaxLength(200)]
        public string TabletImageUrl { get; set; }

        [MaxLength(200)]
        public string MobileImageUrl { get; set; }

        [Display(Name = "تصویر دوم")]
        public string SecondImageUrl { get; set; }

        [MaxLength(200)]
        public string TabletSecondImageUrl { get; set; }

        [MaxLength(200)]
        public string MobileSecondImageUrl { get; set; }

        [Display(Name = "بار کد محصول")]
        public string Barcode { get; set; }

        [Column(TypeName = "Money")]
        [Display(Name = "قیمت خالص")]
        public decimal? NetAmount { get; set; }


        [Column(TypeName = "Money")]
        [Display(Name = "ارزش افزوده")]
        public decimal? VatAmount { get; set; }

        [Column(TypeName = "Money")]
        [Display(Name = "قیمت")]
        public decimal? Amount { get; set; }

        [Display(Name = "پروموشن فعال")]
        public bool IsInPromotion { get; set; }

        [Column(TypeName = "Money")]
        [Display(Name = "تخفیف")]
        public decimal? DiscountAmount { get; set; }


        [Display(Name = "درصد تخفیف")]
        public decimal? DiscountPercent { get; set; }


        [Display(Name = "موجودی")]
        public decimal Quantity { get; set; }
        [Display(Name = "تگ داشته باشد؟")]
        public bool HasTag { get; set; }

        [Display(Name = "عنوان تگ")]
        public string TagTitle { get; set; }

        [Display(Name = "تعداد بازدید")]
        public int? Visit { get; set; }

        [Display(Name = "موجود؟")]
        public bool IsAvailable { get; set; }


        [Display(Name = "متن اصلی")]
        [DataType(DataType.Html)]
        [AllowHtml]
        [Column(TypeName = "ntext")]
        [UIHint("RichText")]
        public string Body { get; set; }

        [Display(Name = "نحوه مصرف")]
        [DataType(DataType.Html)]
        [AllowHtml]
        [Column(TypeName = "ntext")]
        [UIHint("RichText")]
        public string UsingMethod { get; set; }

        [Display(Name = "کشور مبدا برند")]
        public string MadeInBy { get; set; }

        [Display(Name = "والد")]
        public long? ParentId { get; set; }

        [Display(Name = "گروه محصول")]
        public long? ProductGroupId { get; set; }


        [Display(Name = "رنگ")]
        public long? ColorId { get; set; }

        [Display(Name = "برند")]
        public long? BrandId { get; set; }

        [Display(Name = "اندازه")]
        public string Size { get; set; }

        [Column(TypeName = "Money")]
        [Display(Name = "قیمت خرید")]
        public decimal? PurchasePrice { get; set; }
        [Display(Name = "تعداد لایک ها")]
        [DefaultValue(0)]
        public int? Like { get; set; }

        [DefaultValue(false)]
        [Display(Name = "محصول جز الزامات سبد خرید است")]
        public bool IsUpsell { get; set; }

        [DefaultValue(false)]
        [Display(Name = "نمایش در پرفروش‌های صفحه اصلی (تب همه)")]
        public bool IsHomeBestSellerAll { get; set; }

        [DefaultValue(false)]
        [Display(Name = "نمایش در پرفروش‌های صفحه اصلی (تب اقساطی)")]
        public bool IsHomeBestSellerInstallment { get; set; }

        [DefaultValue(false)]
        [Display(Name = "نمایش در پرفروش‌های صفحه اصلی (تب جدیدها)")]
        public bool IsHomeBestSellerNew { get; set; }
        public virtual ProductGroup ProductGroup { get; set; }
        public virtual Product Parent { get; set; }
        public virtual Color Color { get; set; }

        public virtual Brand Brand { get; set; }
        public virtual ICollection<ProductTag> ProductTags { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
        public virtual ICollection<ProductComment> ProductComments { get; set; }
        public virtual ICollection<Product> Products { get; set; }
        public virtual ICollection<ProductImage> ProductImages { get; set; }
        public virtual ICollection<ProductSpec> ProductSpecs { get; set; }
        public virtual ICollection<UserProductLike> UserProductLikes { get; set; }
        public virtual ICollection<UsersProductVisit> UsersProductVisits { get; set; }
        public virtual ICollection<ProductPriceChangeHistory> ProductPriceChangeHistories { get; set; }
        public virtual ICollection<UnavailableProductForm> UnavailableProductForms { get; set; }

        [MaxLength(500)]
        public string SeoTitleTag { get; set; }
        [MaxLength(1500)]
        public string SeoMetaDesc { get; set; }
        #region notMappedProperties   
        [NotMapped]
        [Display(Name = "قیمت")]
        public string AmountStr
        {
            get
            {
                if (Amount != null)
                    return Amount.Value.ToString("N0");

                return String.Empty;
            }
        }



        [Display(Name = "تخفیف")]
        public string DiscountAmountStr
        {
            get
            {
                if (DiscountAmount != null)
                    return DiscountAmount.Value.ToString("N0");

                return String.Empty;
            }
        }
        [NotMapped]
        [Display(Name = "خرید")]
        public string PurchasePriceStr
        {
            get
            {
                if (PurchasePrice != null)
                    return PurchasePrice.Value.ToString("N0");

                return String.Empty;
            }
        }
        #endregion

        public DateTime? SitemapLastModified { get; set; }
        [Display(Name = "تاریخ انقضا")]
        public string ExpireDate { get; set; }
    }
}
