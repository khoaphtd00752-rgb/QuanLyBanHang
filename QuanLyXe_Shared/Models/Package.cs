using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace QuanLyDoAn_Shared.Models
{
    public class Package : BaseEntity
    {
        [Display(Name = "Tên gói")]
        public string Name { get; set; }

        [Display(Name = "Mô tả")]
        public string Description { get; set; }

        [Display(Name = "Phần trăm giảm")]
        public decimal DiscountPercentage { get; set; }

        [ValidateNever]
        public virtual ICollection<PackageItem> PackageItems { get; set; }
        [ValidateNever]
        public virtual ICollection<CartPackage> CartPackages { get; set; }
        [ValidateNever]
        public virtual ICollection<OrderPackage> OrderPackages { get; set; }
    }
}