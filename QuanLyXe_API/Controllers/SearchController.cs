using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDoAn_API.Data;
using QuanLyDoAn_Shared.Models;
using QuanLyDoAn_Shared.Models.ViewModels;

namespace QuanLyDoAn_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SearchController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<SearchViewModel>> Search([FromQuery] string? query)
        {
            var viewModel = new SearchViewModel { Query = query };

            if (!string.IsNullOrWhiteSpace(query))
            {
                var searchTerm = query.ToLower();

                viewModel.Items = await _context.Items
                    .Where(i => i.IsActive &&
                        (i.Name.ToLower().Contains(searchTerm) ||
                         i.Description.ToLower().Contains(searchTerm)))
                    .ToListAsync();

                viewModel.Packages = await _context.Packages
                    .Include(p => p.PackageItems)
                        .ThenInclude(pi => pi.Item)
                    .Where(p => p.IsActive &&
                        (p.Name.ToLower().Contains(searchTerm) ||
                         p.Description.ToLower().Contains(searchTerm)))
                    .ToListAsync();
            }

            return Ok(viewModel);
        }
    }
}