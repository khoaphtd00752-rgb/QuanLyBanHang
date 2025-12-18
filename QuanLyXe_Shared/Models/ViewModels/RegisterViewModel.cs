using System.ComponentModel.DataAnnotations;

namespace QuanLyDoAn_Shared.Models.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Bạn cần nhập Email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Bạn cần nhập tên người dùng")]
        [Display(Name = "Tên người dùng")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Bạn cần nhập mật khẩu")]
        [StringLength(100, ErrorMessage = "{0} phải dài tối thiểu {2} kí tự.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Nhập lại mật khẩu")]
        [Compare("Password", ErrorMessage = "Mật khẩu không trùng nhau.")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "Bạn cần nhập tên")]
        [Display(Name = "Tên")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Bạn cần nhập họ")]
        [Display(Name = "Họ")]
        public string LastName { get; set; }

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [Display(Name = "Số điện thoại")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Bạn cần nhập địa chỉ")]
        [Display(Name = "Địa chỉ")]
        public string Address { get; set; }
    }
}