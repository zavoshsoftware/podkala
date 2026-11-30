using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.User
{
    public class UserProductLike:BaseEntity
    {
        [Display(Name = "کاربر")]
        public long UserId { get; set; }
        [Display(Name = "محصول")]
        public long ProductId { get; set; }

        #region Relations
        [ForeignKey("ProductId")]
        public virtual Product.Product Product { get; set; }
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
        #endregion
    }
}
