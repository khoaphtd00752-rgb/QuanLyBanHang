using System.ComponentModel.DataAnnotations;

namespace QuanLyDoAn_Shared.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Bạn cần nhập Email")]
        [EmailAddress(ErrorMessage = "Địa chỉ Email không hợp lệ")]
        public string Email { get; set; }

        [Display(Name = "Mật khẩu")]
        [Required(ErrorMessage = "Bạn cần nhập mật khẩu")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Ghi nhớ đăng nhập?")]
        public bool RememberMe { get; set; }
    }
}