using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace QuanLyDoAn_Shared.Models
{
    public class PackageItem : BaseEntity
    {
        [Key]
        [Column(Order = 0)]
        [Display(Name = "Mã gói")]
        public int PackageId { get; set; }

        [Key]
        [Column(Order = 1)]
        [Display(Name = "Mã sản phẩm")]
        public int ItemId { get; set; }

        [Display(Name = "Số lượng")]
        public int Quantity { get; set; }

        [Display(Name = "Giảm giá")]
        public decimal IndividualDiscount { get; set; }

        [ValidateNever]
        public virtual Package Package { get; set; }
        
        [ValidateNever]
        public virtual Item Item { get; set; }
    }
}
