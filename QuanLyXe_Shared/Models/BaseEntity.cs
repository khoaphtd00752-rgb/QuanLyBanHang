using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

public abstract class BaseEntity
{
    public int Id { get; set; }

    [ValidateNever]
    [Display(Name = "Tạo từ")]
    public DateTime CreatedAt { get; set; }

    [ValidateNever]
    [Display(Name = "Lần cuối sửa")]
    public DateTime? ModifiedAt { get; set; }

    [Display(Name = "Đang hoạt động")]
    public bool IsActive { get; set; } = true;
}