
namespace BeautyEshop.Models.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [DisplayName("استان")]
    public class Province : BaseEntity
    {
        public Province()
        {
            Cities = new List<City>();
        }

        [StringLength(100)] 
        [Required(ErrorMessage = "لطفا {0} را وارد نمایید.")]
        public string Title { get; set; }

        public virtual ICollection<City> Cities { get; set; }

    }
}
