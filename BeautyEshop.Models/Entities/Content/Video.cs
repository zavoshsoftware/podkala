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
    public class Video : BaseEntity
    {
        [Display(Name = "عنوان")]
        public string Title { get; set; }
         
         
        [Display(Name="توضیحات")]
        [DataType(DataType.MultilineText)]
        public string Summary { get; set; }

        
        [Display(Name = "نام")]
        public string Name { get; set; }

        [Display(Name = "تصویر")]
        [AllowHtml]
        public string ImageUrl { get; set; }

        public string UploadDate { get; set; }
        public string Duration { get; set; }
        public string ContentUrl { get; set; }
        public string EmbedUrl { get; set; }

        public long ProductId { get; set; }

    }
}