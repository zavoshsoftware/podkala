
using Core.Enums;

namespace BeautyEshop.Models.Entities.Content
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;


    [DisplayName("اسلایدر")]
    public class SliderItem : BaseEntity
    {
        [MaxLength(500)]
        [Display(Name = "آدرس تصویر")]
        public string ImageUrl { get; set; }
        [Display(Name = "آدرس تصویر سایز موبایل")]
        public string MobileImageUrl { get; set; }
        
        [Required]
        [Display(Name = "اولویت")]
        public string Priority { get; set; }
 
        [Required]
        [MaxLength(200)]
        [Display(Name = "عنوان")]
        public string Title { get; set; }

        [Display(Name = "نوع اسلایدر")]
        public SliderType SliderType { get; set; }
    
        [MaxLength(200)]
        [Display(Name = "لینک دکمه")]
        public string ButtonLink { get; set; }
    }
}
