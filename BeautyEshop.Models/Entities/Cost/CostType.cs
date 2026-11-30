using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.Cost
{
    public class CostType:BaseEntity
    {
        [Display(Name = "نوع هزینه")]
        [Required(ErrorMessage = "لطفا {0} را وارد کنید ")]
        public string Title { get; set; }

        public virtual ICollection<Cost> Costs { get; set; }
    }
}
