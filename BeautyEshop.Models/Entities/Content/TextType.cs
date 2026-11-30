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
    [DisplayName("گروه متنی")]
    public class TextType:BaseEntity
    {
        [Display(Name = "عنوان")]
        public string Title { get; set; }

        [Display(Name = "نام")]
        public string Name { get; set; }



        [Display(Name = "تصویر")]
        [AllowHtml]
        public string ImageUrl { get; set; } 

        [NotMapped]
        public bool IsImageHtml
        {
            get
            {
                return IsHtmlContent(ImageUrl);
            }
        }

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





        public virtual ICollection<TextItem> Texts { get; set; }    
    }
}