using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDoAn_API.Data;
using QuanLyDoAn_API.Services;
using QuanLyDoAn_Shared.Models;
using QuanLyDoAn_Shared.Models.ViewModels;

namespace QuanLyDoAn_API.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuthService _authService;

        public UsersController(ApplicationDbContext context, IAuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            var users = await _context.Users
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();

            // Remove sensitive data
            foreach (var user in users)
            {
                user.PasswordHash = null;
            }

            return users;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            // Remove sensitive data
            user.PasswordHash = null;
            return user;
        }

        [HttpPost]
        public async Task<ActionResult<User>> CreateUser(UserViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Check for existing email/username
            if (await _context.Users.AnyAsync(u => u.Email == model.Email))
                return BadRequest(new { errors = new[] { "Email already registered" } });

            if (await _context.Users.AnyAsync(u => u.Username == model.Username))
                return BadRequest(new { errors = new[] { "Username already taken" } });

            var user = new User
            {
                Username = model.Username,
                Email = model.Email,
                PasswordHash = _authService.HashPassword(model.Password),
                FirstName = model.FirstName,
                LastName = model.LastName,
                PhoneNumber = model.PhoneNumber,
                Address = model.Address,
                Role = model.Role,
                IsActive = model.IsActive,
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            user.PasswordHash = null;
            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, UserViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            // Check for duplicate email/username
            if (user.Email != model.Email && 
                await _context.Users.AnyAsync(u => u.Email == model.Email))
                return BadRequest(new { errors = new[] { "Email already taken" } });

            if (user.Username != model.Username && 
                await _context.Users.AnyAsync(u => u.Username == model.Username))
                return BadRequest(new { errors = new[] { "Username already taken" } });

            user.Username = model.Username;
            user.Email = model.Email;
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.PhoneNumber = model.PhoneNumber;
            user.Address = model.Address;
            user.Role = model.Role;
            user.IsActive = model.IsActive;
            user.ModifiedAt = DateTime.Now;

            if (!string.IsNullOrEmpty(model.Password))
            {
                user.PasswordHash = _authService.HashPassword(model.Password);
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await UserExists(id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            // Check if user has related records
            var hasOrders = await _context.Orders.AnyAsync(o => o.UserId == id);
            if (hasOrders)
                return BadRequest("Cannot delete user with existing orders");

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private async Task<bool> UserExists(int id)
        {
            return await _context.Users.AnyAsync(e => e.Id == id);
        }
    }
}