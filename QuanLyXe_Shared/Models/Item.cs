using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace QuanLyDoAn_Shared.Models
{
    public class Item : BaseEntity
    {
        [Display(Name = "Tên sản phẩm")]
        public string Name { get; set; }

        [Display(Name = "Mô tả")]
        public string Description { get; set; }

        [Display(Name = "Giá")]
        public decimal BasePrice { get; set; }

        [Display(Name = "Đường dẫn ảnh")]
        public string ImageUrl { get; set; }

        [ValidateNever]
        public virtual ICollection<PackageItem> PackageItems { get; set; }
        [ValidateNever]
        public virtual ICollection<CartItem> CartItems { get; set; }
        [ValidateNever]
        public virtual ICollection<OrderItem> OrderItems { get; set; }
    }
}
