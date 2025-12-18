using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace QuanLyDoAn_Shared.Models
{
    public class User : BaseEntity
    {
        [Display(Name = "Tên biệt danh")]
        public string Username { get; set; }

        [Display(Name = "Email")]
        public string Email { get; set; }

        public string PasswordHash { get; set; }

        [Display(Name = "Tên")]
        public string FirstName { get; set; }

        [Display(Name = "Họ")]
        public string LastName { get; set; }

        [Display(Name = "Số điện thoại")]
        public string PhoneNumber { get; set; }

        [Display(Name = "Địa chỉ")]
        public string Address { get; set; }

        [Display(Name = "Vai trò")]
        public string Role { get; set; }

        [ValidateNever]
        public virtual ICollection<Order> Orders { get; set; }
        [ValidateNever]
        public virtual ICollection<Cart> Carts { get; set; }
    }
}
