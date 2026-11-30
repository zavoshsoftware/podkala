using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.Product
{
    public  class ProductTag:BaseEntity
    {
        public long TagId { get; set; }
        public long ProductId { get; set; }
        public virtual Product Product { get; set; }
        public virtual Tag Tag { get; set; }
    }
}
