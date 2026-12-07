using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeautyEshop.Models.Entities.Content
{
    public class StorefrontRequest : BaseEntity
    {
        [Required]
        [StringLength(11)]
        [Index("IX_StorefrontRequest_Phone_Type", 1, IsUnique = true)]
        public string PhoneNumber { get; set; }

        [Index("IX_StorefrontRequest_Phone_Type", 2, IsUnique = true)]
        public bool IsWholesale { get; set; }

        [StringLength(100)]
        public string FullName { get; set; }
    }
}
