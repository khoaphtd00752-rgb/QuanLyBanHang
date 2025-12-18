using Microsoft.AspNetCore.Mvc;
using QuanLyDoAn_Shared.Models.ViewModels;
using QuanLyDoAn_Shared.Models;

namespace QuanLyDoAn.Controllers
{
    public class SearchController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public SearchController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index(string? query)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                
                // Add JWT token if user is authenticated
                var token = HttpContext.Session.GetString("ApiJwt");
                if (!string.IsNullOrEmpty(token))
                {
                    client.DefaultRequestHeaders.Authorization = 
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }

                var response = await client.GetAsync($"api/search?query={Uri.EscapeDataString(query ?? "")}");
                
                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"API error: {response.StatusCode}");
                }

                var viewModel = await response.Content.ReadFromJsonAsync<SearchViewModel>();
                return View(viewModel ?? new SearchViewModel { Query = query });
            }
            catch (Exception ex)
            {
                // Log the error
                return View(new SearchViewModel 
                { 
                    Query = query,
                    Items = new List<Item>(),
                    Packages = new List<Package>()
                });
            }
        }
    }
}