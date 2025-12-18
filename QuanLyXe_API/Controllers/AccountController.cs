using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDoAn_API.Data;
using QuanLyDoAn_API.Services;
using QuanLyDoAn_Shared.Models;
using QuanLyDoAn_Shared.Models.ViewModels;
using System.Security.Claims;

namespace QuanLyDoAn_API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuthService _authService;

        public AccountController(ApplicationDbContext context, IAuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        [HttpGet("orders")]
        public async Task<ActionResult<List<Order>>> GetOrders()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var orders = await _context.Orders
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Item)
                .Include(o => o.OrderPackages).ThenInclude(op => op.Package)
                    .ThenInclude(p => p.PackageItems).ThenInclude(pi => pi.Item)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return Ok(orders);
        }

        [HttpGet("profile")]
        public async Task<ActionResult<AccountViewModel>> GetProfile()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var user = await _context.Users.FindAsync(userId);
            
            if (user == null)
                return NotFound();

            return Ok(new AccountViewModel
            {
                Username = user.Username,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address
            });
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile(AccountViewModel model)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            model.Id = userId;

            if (string.IsNullOrEmpty(model.Password))
            {
                ModelState.Remove("Password");
                ModelState.Remove("ConfirmPassword");
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (success, errors, shouldLogout) = await _authService.EditUserAsync(model);
            if (!success)
                return BadRequest(new { errors });

            return Ok(new { shouldLogout });
        }
    }
}