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
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private static readonly string[] _definedStatuses = new[] { "Chờ xử lý", "Đang giao", "Đã giao", "Đã hủy" };

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            return await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Item)
                .Include(o => o.OrderPackages).ThenInclude(op => op.Package)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        [HttpGet("statuses")]
        public ActionResult<IEnumerable<string>> GetStatuses()
        {
            return Ok(_definedStatuses);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Item)
                .Include(o => o.OrderPackages).ThenInclude(op => op.Package)
                    .ThenInclude(p => p.PackageItems).ThenInclude(pi => pi.Item)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            return order;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(int id, Order order)
        {
            if (id != order.Id)
                return BadRequest();

            var orderToUpdate = await _context.Orders.FindAsync(id);
            if (orderToUpdate == null)
                return NotFound();

            if (!_definedStatuses.Contains(order.Status))
                return BadRequest(new { error = "Invalid status value" });

            orderToUpdate.Status = order.Status;
            orderToUpdate.ModifiedAt = DateTime.Now;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await OrderExists(id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .Include(o => o.OrderPackages)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            _context.OrderItems.RemoveRange(order.OrderItems);
            _context.OrderPackages.RemoveRange(order.OrderPackages);
            _context.Orders.Remove(order);
            
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private async Task<bool> OrderExists(int id)
        {
            return await _context.Orders.AnyAsync(e => e.Id == id);
        }
    }
}