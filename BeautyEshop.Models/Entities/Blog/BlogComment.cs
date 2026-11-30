 
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
 

namespace BeautyEshop.Models.Entities.Blog
{
    [DisplayName("نظرات مقالات")]
    public class BlogComment : BaseEntity
    {



        [Display(Name = "نام")]
        [StringLength(200)]
        [Required(ErrorMessage = "فیلد {0} الزامی است.")]
        public string Name { get; set; }



        [Display(Name = "ایمیل")]
        [StringLength(256)]
        public string Email { get; set; }



        [Display(Name = "نظر")]
        [Required(ErrorMessage = "فیلد {0} الزامی است.")]
        public string Message { get; set; }



        [Display(Name = "پاسخ")]
        [DataType(DataType.MultilineText)]
        public string Response { get; set; }


        [Display(Name = "مقاله")]
        public long BlogId { get; set; }

        [ForeignKey("BlogId")]
        public virtual Blog Blog { get; set; }


    }
}
