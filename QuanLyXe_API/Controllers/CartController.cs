using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDoAn_API.Data;
using QuanLyDoAn_Shared.Models;
using QuanLyDoAn_Shared.Models.ViewModels;
using System.Security.Claims;

namespace QuanLyDoAn_API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<CartViewModel>> GetCart()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var cart = await _context.Carts
                .Include(c => c.CartItems).ThenInclude(ci => ci.Item)
                .Include(c => c.CartPackages).ThenInclude(cp => cp.Package)
                    .ThenInclude(p => p.PackageItems).ThenInclude(pi => pi.Item)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
                return Ok(new CartViewModel());

            var viewModel = new CartViewModel
            {
                Items = cart.CartItems.Select(ci => new CartItemViewModel
                {
                    Id = ci.CartItemId,
                    ItemId = ci.ItemId,
                    Name = ci.Item.Name,
                    Price = ci.Item.BasePrice,
                    Quantity = ci.Quantity
                }).ToList(),

                Packages = cart.CartPackages.Select(cp => new CartPackageViewModel
                {
                    Id = cp.CartPackageId,
                    PackageId = cp.PackageId,
                    Name = cp.Package.Name,
                    Quantity = cp.Quantity,
                    DiscountPercentage = cp.Package.DiscountPercentage,
                    Items = cp.Package.PackageItems.Select(pi => new CartPackageItemViewModel
                    {
                        Name = pi.Item.Name,
                        Price = pi.Item.BasePrice,
                        Quantity = pi.Quantity,
                        IndividualDiscount = pi.IndividualDiscount
                    }).ToList()
                }).ToList()
            };

            return Ok(viewModel);
        }

        [HttpPut("update-quantity")]
        public async Task<IActionResult> UpdateQuantity([FromBody] UpdateQuantityRequest request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
                return NotFound();

            if (request.IsPackage)
            {
                var cartPackage = await _context.CartPackages
                    .FirstOrDefaultAsync(cp => cp.CartId == cart.Id && cp.CartPackageId == request.CartItemPackageId);
                if (cartPackage != null)
                {
                    if (request.Quantity <= 0)
                        _context.CartPackages.Remove(cartPackage);
                    else
                        cartPackage.Quantity = request.Quantity;
                }
            }
            else
            {
                var cartItem = await _context.CartItems
                    .FirstOrDefaultAsync(ci => ci.CartId == cart.Id && ci.CartItemId == request.CartItemPackageId);
                if (cartItem != null)
                {
                    if (request.Quantity <= 0)
                        _context.CartItems.Remove(cartItem);
                    else
                        cartItem.Quantity = request.Quantity;
                }
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddToCartRequest request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            if (request.IsPackage)
            {
                _context.CartPackages.Add(new CartPackage
                {
                    CartId = cart.Id,
                    PackageId = request.ItemId,
                    Quantity = 1,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                });
            }
            else
            {
                _context.CartItems.Add(new CartItem
                {
                    CartId = cart.Id,
                    ItemId = request.ItemId,
                    Quantity = 1,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                });
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var cart = await _context.Carts
                .Include(c => c.CartItems).ThenInclude(ci => ci.Item)
                .Include(c => c.CartPackages).ThenInclude(cp => cp.Package)
                    .ThenInclude(p => p.PackageItems).ThenInclude(pi => pi.Item)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || (!cart.CartItems.Any() && !cart.CartPackages.Any()))
                return BadRequest("Cart is empty");

            var order = new Order
            {
                UserId = userId,
                CreatedAt = DateTime.Now,
                IsActive = true,
                Status = "Chờ xử lý"
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            foreach (var cartItem in cart.CartItems)
            {
                _context.OrderItems.Add(new OrderItem
                {
                    OrderId = order.Id,
                    ItemId = cartItem.ItemId,
                    Quantity = cartItem.Quantity,
                    PriceAtTime = cartItem.Item.BasePrice,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                });
            }

            foreach (var cartPackage in cart.CartPackages)
            {
                _context.OrderPackages.Add(new OrderPackage
                {
                    OrderId = order.Id,
                    PackageId = cartPackage.PackageId,
                    Quantity = cartPackage.Quantity,
                    PriceAtTime = cartPackage.Package.PackageItems.Sum(items => items.Item.BasePrice),
                    CreatedAt = DateTime.Now,
                    IsActive = true
                });
            }

            _context.CartItems.RemoveRange(cart.CartItems);
            _context.CartPackages.RemoveRange(cart.CartPackages);

            await _context.SaveChangesAsync();
            return Ok();
        }
    }

    public class UpdateQuantityRequest
    {
        public int CartItemPackageId { get; set; }
        public int Quantity { get; set; }
        public bool IsPackage { get; set; }
    }

    public class AddToCartRequest
    {
        public int ItemId { get; set; }
        public bool IsPackage { get; set; }
    }
}