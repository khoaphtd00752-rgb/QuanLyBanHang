using System.ComponentModel.DataAnnotations;

namespace QuanLyDoAn.Areas.Admin.Models.ViewModels
{
    public class UserViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Bạn cần nhập Email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Bạn cần nhập tên người dùng")]
        [Display(Name = "Tên người dùng")]
        public string Username { get; set; }

        [StringLength(100, ErrorMessage = "{0} phải dài tối thiểu {2} kí tự.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string? Password { get; set; }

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

        [Required(ErrorMessage = "Bạn cần chọn vai trò")]
        [Display(Name = "Vai trò")]
        public string Role { get; set; }

        [Required(ErrorMessage = "Bạn cần chọn trạng thái")]
        [Display(Name = "Trạng thái")]
        public bool IsActive { get; set; }
    }
}