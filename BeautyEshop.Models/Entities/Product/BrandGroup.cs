using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.Product
{
   public class BrandGroup:BaseEntity
    {
        public BrandGroup()
        {
            Brands = new List<Brand>();
        }
        public string Title { get; set; }
        public virtual ICollection<Brand> Brands { get; set; }
    }
}
