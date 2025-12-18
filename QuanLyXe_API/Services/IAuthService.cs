using Microsoft.EntityFrameworkCore.Infrastructure;
using QuanLyDoAn_Shared.Models;
using QuanLyDoAn_Shared.Models.ViewModels;

namespace QuanLyDoAn_API.Services
{
    public interface IAuthService
    {
        Task<bool> ValidateLoginAsync(string email, string password);
        Task<(bool success, List<string> errors)> RegisterUserAsync(RegisterViewModel model);
        Task<(bool success, List<string> errors, bool shouldLogout)> EditUserAsync(AccountViewModel model);
        string GenerateJwtToken(User user);
        string HashPassword(string password);
        bool VerifyPassword(string password, string hash);
    }
}