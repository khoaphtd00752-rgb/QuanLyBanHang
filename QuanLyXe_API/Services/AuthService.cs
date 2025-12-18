using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuanLyDoAn_API.Data;
using QuanLyDoAn_Shared.Models;
using QuanLyDoAn_Shared.Models.ViewModels;

namespace QuanLyDoAn_API.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<bool> ValidateLoginAsync(string email, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return false;

            return VerifyPassword(password, user.PasswordHash);
        }

        public async Task<(bool success, List<string> errors)> RegisterUserAsync(RegisterViewModel model)
        {
            var errors = new List<string>();

            if (await _context.Users.AnyAsync(u => u.Email == model.Email))
                errors.Add("Email already registered");

            if (await _context.Users.AnyAsync(u => u.Username == model.Username))
                errors.Add("Username already taken");

            if (errors.Any())
                return (false, errors);

            var user = new User
            {
                Email = model.Email,
                Username = model.Username,
                PasswordHash = HashPassword(model.Password),
                FirstName = model.FirstName, LastName = model.LastName,
                PhoneNumber = model.PhoneNumber,
                Address = model.Address,
                Role = "User",
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return (true, new List<string>());
        }

        public string GenerateJwtToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username ?? user.Email),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role ?? "User"),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(8),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                // Convert the password string to bytes
                var passwordBytes = Encoding.UTF8.GetBytes(password);
                
                // Compute the hash
                var hashBytes = sha256.ComputeHash(passwordBytes);
                
                // Convert the hash bytes to a hex string
                var hash = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
                
                return hash;
            }
        }

        public bool VerifyPassword(string password, string hash)
        {
            // Hash the input password
            var inputHash = HashPassword(password);
            
            // Compare the hashes
            return inputHash.Equals(hash, StringComparison.OrdinalIgnoreCase);
        }

        public async Task<(bool success, List<string> errors, bool shouldLogout)> EditUserAsync(AccountViewModel model)
        {
            var errors = new List<string>();
            var shouldLogout = false;

            var user = await _context.Users.FindAsync(model.Id);
            if (user == null)
            {
                errors.Add("User not found");
                return (false, errors, shouldLogout);
            }

            // Check if email is changed and not already taken
            if (user.Email != model.Email && 
                await _context.Users.AnyAsync(u => u.Email == model.Email))
            {
                errors.Add("Email already taken");
            }

            // Check if username is changed and not already taken
            if (user.Username != model.Username && 
                await _context.Users.AnyAsync(u => u.Username == model.Username))
            {
                errors.Add("Username already taken");
            }

            if (errors.Any())
                return (false, errors, shouldLogout);

            // Update basic info
            user.Username = model.Username;
            user.Email = model.Email;
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.PhoneNumber = model.PhoneNumber;
            user.Address = model.Address;

            // If password is changed
            if (!string.IsNullOrEmpty(model.Password))
            {
                user.PasswordHash = HashPassword(model.Password);
                shouldLogout = true; // Force re-login when password is changed
            }

            user.ModifiedAt = DateTime.Now;

            try
            {
                await _context.SaveChangesAsync();
                return (true, new List<string>(), shouldLogout);
            }
            catch (Exception)
            {
                errors.Add("Error updating user");
                return (false, errors, shouldLogout);
            }
        }
    }
}