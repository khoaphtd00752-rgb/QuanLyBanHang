using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDoAn_API.Data;
using QuanLyDoAn_Shared.Models;

namespace QuanLyDoAn_API.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin/[controller]")]
    public class PackagesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PackagesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Package>>> GetPackages()
        {
            return await _context.Packages
                .Include(p => p.PackageItems)
                    .ThenInclude(pi => pi.Item)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Package>> GetPackage(int id)
        {
            var package = await _context.Packages
                .Include(p => p.PackageItems)
                    .ThenInclude(pi => pi.Item)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (package == null)
                return NotFound();

            return package;
        }

        [HttpPost]
        public async Task<ActionResult<Package>> CreatePackage(Package package)
        {
            // Clear navigation properties to avoid creation attempts
            package.PackageItems = null;
            
            _context.Packages.Add(package);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPackage), new { id = package.Id }, package);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePackage(int id, Package package)
        {
            if (id != package.Id)
                return BadRequest();

            // Clear navigation properties to avoid update conflicts
            package.PackageItems = null;

            _context.Entry(package).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await PackageExists(id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePackage(int id)
        {
            var package = await _context.Packages
                .Include(p => p.PackageItems)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (package == null)
                return NotFound();

            // Check for related orders
            var hasOrders = await _context.OrderPackages.AnyAsync(op => op.PackageId == id);
            if (hasOrders)
                return BadRequest("Cannot delete package with existing orders");

            // Remove related package items
            _context.PackageItems.RemoveRange(package.PackageItems);
            _context.Packages.Remove(package);
            
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private async Task<bool> PackageExists(int id)
        {
            return await _context.Packages.AnyAsync(e => e.Id == id);
        }
    }
}