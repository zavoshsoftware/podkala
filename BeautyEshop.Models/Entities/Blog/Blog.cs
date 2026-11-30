using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace BeautyEshop.Models.Entities.Blog
{
    [DisplayName("مقاله")]
    public class Blog : BaseEntity
    {
        public Blog()
        {
            BlogComments = new List<BlogComment>();
        }

        [Display(Name = "عنوان مقاله")]
        [Required(ErrorMessage = "فیلد {0} الزامی است.")]
        public string Title { get; set; }

        [Display(Name = "خلاصه")]
        [DataType(DataType.MultilineText)]
        [Required(ErrorMessage = "فیلد {0} الزامی است.")]
        public string Summary { get; set; }


        [Display(Name = "تصویر")]
        public string ImageUrl { get; set; }
         

        [Display(Name = "در صفحه اصلی؟")]
        public bool IsInHome { get; set; }


        [Display(Name = "پارامتر url")]
        public string UrlParam { get; set; }



        [Display(Name = "بازدید")]
        public int Visit { get; set; }

        [Display(Name = "متن اصلی")]
        [DataType(DataType.Html)]
        [AllowHtml]
        [UIHint("RichText")]
        [Required(ErrorMessage = "فیلد {0} الزامی است.")]
        public string Body { get; set; }

        [Display(Name = "گروه مقاله")]
        [Required(ErrorMessage = "فیلد {0} الزامی است.")]
        public long BlogGroupId { get; set; }

        public virtual BlogGroup BlogGroup { get; set; }

        public virtual ICollection<BlogComment> BlogComments { get; set; }
        public virtual ICollection<BlogFaq> BlogFaqs { get; set; }

        public string TitleTag { get; set; }
        public string MetaDescriptionTag { get; set; }

        public DateTime? SitemapLastModified { get; set; }

    }
}
