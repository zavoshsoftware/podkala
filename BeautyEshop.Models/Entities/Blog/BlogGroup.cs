using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
 
namespace BeautyEshop.Models.Entities.Blog
{
    [DisplayName("گروه مقاله")]
    public class BlogGroup : BaseEntity
    {
        public BlogGroup()
        {
            Blogs = new List<Blog>();
        }
        [Display(Name = "عنوان گروه مقاله")]
        [Required(ErrorMessage = "فیلد {0} الزامی است.")]
        public string Title { get; set; }

        [Display(Name = "خلاصه گروه مقاله")]
        [Required(ErrorMessage = "فیلد {0} الزامی است.")]
        public string Summary { get; set; }

        [Display(Name = "پارامتر url")]
        [Required(ErrorMessage = "فیلد {0} الزامی است.")]
        public string UrlParam { get; set; }
        public virtual ICollection<Blog> Blogs { get; set; }
    }
}
