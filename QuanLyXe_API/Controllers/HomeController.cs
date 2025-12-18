using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDoAn_API.Data;
using QuanLyDoAn_Shared.Models;

namespace QuanLyDoAn_API.Controllers
{
    [ApiController]
    [Route("api")]
    public class HomeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("items/active")]
        public async Task<ActionResult<List<Item>>> GetActiveItems()
        {
            var items = await _context.Items
                .Where(i => i.IsActive)
                .ToListAsync();
            return Ok(items);
        }

        [HttpGet("packages/active")]
        public async Task<ActionResult<List<Package>>> GetActivePackages()
        {
            var packages = await _context.Packages
                .Where(p => p.IsActive)
                .Include(p => p.PackageItems)
                .ThenInclude(pi => pi.Item)
                .ToListAsync();
            return Ok(packages);
        }
    }
}