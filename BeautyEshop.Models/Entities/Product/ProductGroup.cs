using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; 
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc; 

namespace BeautyEshop.Models.Entities.Product
{  
    [DisplayName("گروه محصولات")]
    public class ProductGroup : BaseEntity
    {
        public ProductGroup()
        {
            Products = new List<Product>();
            ProductGroups = new List<ProductGroup>();

        }


        [Display(Name = "عنوان گروه")]
        [Required(ErrorMessage = "فیلد {0} الزامی است.")]
        [MaxLength(500, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        public string Title { get; set; }

        [MaxLength(100, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        [Display(Name = "پارامتر url")]
        public string UrlParam { get; set; }


        [Display(Name = "عنوان صفحه")]
        [MaxLength(700, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        public string TitleTag { get; set; }


        [Display(Name = "توضیحات صفحه")]
        [MaxLength(1000, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        public string MetaDescriptionTag { get; set; }


        [Display(Name = "الویت")]
        public int Order { get; set; }


        [MaxLength(500, ErrorMessage = "حداکثر طول مجاز برای {0} {1} کاراکتر است.")]
        [Display(Name = "تصویر")]
        public string ImageUrl { get; set; }
 
 

        [Display(Name = "توضیحات گروه محصول")]
        [DataType(DataType.Html)]
        [AllowHtml]
        [Column(TypeName = "ntext")]
        [UIHint("RichText")]
        public string Body { get; set; }


 
         

        [Display(Name="در صفحه اصلی است")]
        public bool IsInHome { get; set; }


        

        [Display(Name= "دسته بندی‌های محبوب")]
        public bool IsPopularCategory { get; set; }

         

        [Display(Name = "والد")]
        public long? ParentId { get; set; }

        [ForeignKey("ParentId")]
        public virtual ProductGroup Parent { get; set; }

        public virtual ICollection<ProductGroup> ProductGroups { get; set; }

        public virtual ICollection<Product> Products { get; set; }
        public virtual ICollection<ProductComment> Comments { get; set; }
 
 

        [Display(Name = "تصویر راهنمای انتخاب سایز دسته بندی")]
        public string SizeGuideImageUrl { get; set; }


        [Display(Name = "نمایش در ساید بار محصولات؟")]
        public bool IsInSidebar { get; set; }

        public DateTime? SitemapLastModified { get; set; }


    }
}
