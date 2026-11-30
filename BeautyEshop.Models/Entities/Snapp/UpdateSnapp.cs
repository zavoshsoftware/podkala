using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.Snapp
{
    public class UpdateSnapp : BaseEntity
    {
        public long OrderDetailId { get; set; }
        public int OldQty { get; set; }
        public int NewQty { get; set; }
    }
}
