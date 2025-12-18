using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDoAn_API.Data;
using QuanLyDoAn_API.Services;
using QuanLyDoAn_Shared.Models;
using QuanLyDoAn_Shared.Models.ViewModels;
using System.Security.Claims;

namespace QuanLyDoAn_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ApplicationDbContext _context;

        public AuthController(IAuthService authService, ApplicationDbContext context)
        {
            _authService = authService;
            _context = context;
        }

        [HttpPost("token")]
        public async Task<IActionResult> Token(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!await _authService.ValidateLoginAsync(model.Email, model.Password))
                return Unauthorized();

            var user = await _context.Users.FirstAsync(u => u.Email == model.Email);
            var token = _authService.GenerateJwtToken(user);
            
            return Ok(new { token });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (success, errors) = await _authService.RegisterUserAsync(model);
            if (!success)
                return BadRequest(new { errors });

            return Ok(new { message = "Registration successful" });
        }

        [HttpGet("verify-email")]
        public async Task<IActionResult> VerifyEmail(string email)
        {
            var exists = await _context.Users.AnyAsync(u => u.Email == email);
            return Ok(new { exists });
        }

        [HttpGet("verify-username")]
        public async Task<IActionResult> VerifyUsername(string username)
        {
            var exists = await _context.Users.AnyAsync(u => u.Username == username);
            return Ok(new { exists });
        }
    }
}