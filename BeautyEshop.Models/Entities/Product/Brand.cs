using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace BeautyEshop.Models.Entities.Product
{
 public   class Brand:BaseEntity
    {
        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "فیلد {0} الزامی است.")]
        [MaxLength(500, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        public string Title { get; set; }
        [MaxLength(500, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        [Display(Name = "عنوان انگلیسی")]
        public string TitleEn { get; set; }
        [MaxLength(500, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        [Display(Name = "تصویر")]
        public string ImageUrl { get; set; }
        [Display(Name = "توضیحات")]
        [DataType(DataType.Html)]
        [AllowHtml]
        [Column(TypeName = "ntext")]
        [UIHint("RichText")]
        public string Body { get; set; }

        [Display(Name = "نمایش در ساید بار محصولات؟")]
        public bool IsInSidebar { get; set; }

        [MaxLength(500, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        public string UrlParam { get; set; }

        public long? BrandGroupId { get; set; } 
        public virtual BrandGroup BrandGroup { get; set; }

        [Display(Name = "ص اصلی؟")]
        public bool IsInHome { get; set; }


        [Display(Name = "عنوان صفحه")]
        [MaxLength(700, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        public string TitleTag { get; set; }


        [Display(Name = "توضیحات صفحه")]
        [MaxLength(1000, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        public string MetaDescriptionTag { get; set; }

        public DateTime? SitemapLastModified { get; set; }

    }
}
