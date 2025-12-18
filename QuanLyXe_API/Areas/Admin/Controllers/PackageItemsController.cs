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
    public class PackageItemsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PackageItemsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/admin/packageitems
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PackageItem>>> GetAll()
        {
            var list = await _context.PackageItems
                .Include(pi => pi.Item)
                .Include(pi => pi.Package)
                .OrderBy(pi => pi.PackageId)
                .ThenBy(pi => pi.ItemId)
                .ToListAsync();

            return Ok(list);
        }

        // GET: api/admin/packageitems/package/{packageId}
        [HttpGet("package/{packageId}")]
        public async Task<ActionResult<IEnumerable<PackageItem>>> GetByPackage(int packageId)
        {
            var items = await _context.PackageItems
                .Include(pi => pi.Item)
                .Include(pi => pi.Package)
                .Where(pi => pi.PackageId == packageId)
                .ToListAsync();

            return Ok(items);
        }

        // GET: api/admin/packageitems/{packageId}/{itemId}
        [HttpGet("{packageId}/{itemId}")]
        public async Task<ActionResult<PackageItem>> GetPackageItem(int packageId, int itemId)
        {
            var packageItem = await _context.PackageItems
                .Include(pi => pi.Item)
                .Include(pi => pi.Package)
                .FirstOrDefaultAsync(pi => pi.PackageId == packageId && pi.ItemId == itemId);

            if (packageItem == null) return NotFound();
            return Ok(packageItem);
        }

        // GET: api/admin/packageitems/available-items/{packageId}
        [HttpGet("available-items/{packageId}")]
        public async Task<ActionResult<IEnumerable<Item>>> GetAvailableItems(int packageId)
        {
            var existingItemIds = await _context.PackageItems
                .Where(pi => pi.PackageId == packageId)
                .Select(pi => pi.ItemId)
                .ToListAsync();

            var items = await _context.Items
                .Where(i => i.IsActive && !existingItemIds.Contains(i.Id))
                .OrderBy(i => i.Name)
                .ToListAsync();

            return Ok(items);
        }

        // POST: api/admin/packageitems
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PackageItem packageItem)
        {
            if (packageItem == null)
                return BadRequest("Invalid payload");

            // validate package & item exist
            var packageExists = await _context.Packages.AnyAsync(p => p.Id == packageItem.PackageId);
            var itemExists = await _context.Items.AnyAsync(i => i.Id == packageItem.ItemId);
            if (!packageExists || !itemExists)
                return BadRequest(new { errors = new[] { "Package or Item not found" } });

            // check composite uniqueness
            var exists = await _context.PackageItems
                .AnyAsync(pi => pi.PackageId == packageItem.PackageId && pi.ItemId == packageItem.ItemId);
            if (exists)
                return BadRequest(new { errors = new[] { "This item is already part of the package" } });

            packageItem.CreatedAt = DateTime.Now;
            packageItem.IsActive = true;

            _context.PackageItems.Add(packageItem);
            await _context.SaveChangesAsync();

            // reload with includes
            var created = await _context.PackageItems
                .Include(pi => pi.Item)
                .Include(pi => pi.Package)
                .FirstOrDefaultAsync(pi => pi.PackageId == packageItem.PackageId && pi.ItemId == packageItem.ItemId);

            return CreatedAtAction(nameof(GetPackageItem), new { packageId = created.PackageId, itemId = created.ItemId }, created);
        }

        // PUT: api/admin/packageitems/{packageId}/{itemId}
        [HttpPut("{packageId}/{itemId}")]
        public async Task<IActionResult> Update(int packageId, int itemId, [FromBody] PackageItem packageItem)
        {
            if (packageItem == null || packageId != packageItem.PackageId || itemId != packageItem.ItemId)
                return BadRequest();

            var existing = await _context.PackageItems
                .FirstOrDefaultAsync(pi => pi.PackageId == packageId && pi.ItemId == itemId);
            if (existing == null) return NotFound();

            // update allowed fields
            existing.Quantity = packageItem.Quantity;
            existing.IndividualDiscount = packageItem.IndividualDiscount;
            existing.IsActive = packageItem.IsActive;
            existing.ModifiedAt = DateTime.Now;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.PackageItems.AnyAsync(e => e.PackageId == packageId && e.ItemId == itemId))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/admin/packageitems/{packageId}/{itemId}
        [HttpDelete("{packageId}/{itemId}")]
        public async Task<IActionResult> Delete(int packageId, int itemId)
        {
            var packageItem = await _context.PackageItems
                .FirstOrDefaultAsync(pi => pi.PackageId == packageId && pi.ItemId == itemId);
            if (packageItem == null) return NotFound();

            _context.PackageItems.Remove(packageItem);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}