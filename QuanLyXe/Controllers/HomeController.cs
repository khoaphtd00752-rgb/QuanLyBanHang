using Microsoft.AspNetCore.Mvc;
using QuanLyDoAn_Shared.Models;
using QuanLyDoAn_Shared.Models.ViewModels;
using System.Diagnostics;
using Microsoft.AspNetCore.Http.Features;
using System.Net.Http.Headers;

namespace QuanLyDoAn.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public HomeController(ILogger<HomeController> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            try 
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                
                // Get the JWT token from session if session is configured,
                // otherwise fall back to ApiJwt cookie (if you set one).
                string token = null;
                var sessionFeature = HttpContext.Features.Get<ISessionFeature>();
                if (sessionFeature?.Session != null)
                {
                    token = HttpContext.Session.GetString("ApiJwt");
                }
                else if (Request.Cookies.TryGetValue("ApiJwt", out var cookieToken))
                {
                    token = cookieToken;
                }

                if (!string.IsNullOrEmpty(token))
                {
                   client.DefaultRequestHeaders.Authorization = 
                       new AuthenticationHeaderValue("Bearer", token);
                }

                // Get active items and packages from API
                var itemsResponse = await client.GetAsync("api/items/active");
                var packagesResponse = await client.GetAsync("api/packages/active");

                // Do NOT redirect to Login on Unauthorized — treat as anonymous/public access
                List<Item>? items = null;
                List<Package>? packages = null;

                if (itemsResponse.IsSuccessStatusCode)
                {
                    items = await itemsResponse.Content.ReadFromJsonAsync<List<Item>>();
                }
                else
                {
                    _logger.LogWarning("Items API returned {StatusCode}", itemsResponse.StatusCode);
                    items = new List<Item>();
                }

                if (packagesResponse.IsSuccessStatusCode)
                {
                    packages = await packagesResponse.Content.ReadFromJsonAsync<List<Package>>();
                }
                else
                {
                    _logger.LogWarning("Packages API returned {StatusCode}", packagesResponse.StatusCode);
                    packages = new List<Package>();
                }

                var viewModel = new HomeViewModel
                {
                    Items = items ?? new List<Item>(),
                    Packages = packages?.Select(p => new PackageWithItems
                    {
                        Package = p,
                        Items = p.PackageItems?.Select(pi => (pi.Item, pi.Quantity, pi.IndividualDiscount)).ToList()
                                ?? new List<(Item, int, decimal)>()
                    }).ToList() ?? new List<PackageWithItems>()
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching home page data");
                return View(new HomeViewModel 
                { 
                    Items = new List<Item>(),
                    Packages = new List<PackageWithItems>()
                });
            }
        }

        public IActionResult About()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
