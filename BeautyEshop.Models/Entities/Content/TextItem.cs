using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;


namespace BeautyEshop.Models.Entities.Content
{
    [DisplayName(" متن وبسایت")]
    public class TextItem : BaseEntity
    {
        [Display(Name = "عنوان")]
        public string Title { get; set; }




        [Display(Name = "متن اصلی")]
        [DataType(DataType.Html)]
        [AllowHtml]
        [Column(TypeName = "ntext")]
        [UIHint("RichText")]
        public string Body { get; set; }



        [Display(Name="متن کوتاه")]
        [DataType(DataType.MultilineText)]
        public string Summery { get; set; }



        [Display(Name = "نام")]
        public string Name { get; set; }

        [Display(Name = "تصویر")]
        [AllowHtml]
        public string ImageUrl { get; set; }

        [Display(Name = "دسته")]
        public long? TextTypeId { get; set; }

        [Display(Name = "گروه")]
        public virtual TextType TextType { get; set; }

        [NotMapped]
        public bool IsImageHtml { get {
                return IsHtmlContent(ImageUrl);
            } }
         
        public static bool IsHtmlContent(string input)
        {
            // Regex to detect HTML tags
            if (string.IsNullOrEmpty(input))
            {
                return false;
            }
            else
            {
                Regex tagRegex = new Regex("<.*?>");
                return tagRegex.IsMatch(input);
            }
        }



        [Display(Name = "ترتیب")]
        public int Priority { get; set; }

    }
}