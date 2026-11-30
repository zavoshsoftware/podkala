using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.Blog
{
    public class BlogFaq:BaseEntity
    {
        [Display(Name = "مقاله")]
        public long BlogId { get; set; }
        [Display(Name = "سوال")]
        public string Question { get; set; }
        [Display(Name = "پاسخ")]
        public string Response { get; set; }
        [ForeignKey("BlogId")]
        [Display(Name = "مقاله")]
        public virtual Blog Blog { get; set; }
    }
}
