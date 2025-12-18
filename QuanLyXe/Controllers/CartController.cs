using Microsoft.AspNetCore.Mvc;
using QuanLyDoAn_Shared.Models;
using QuanLyDoAn_Shared.Models.ViewModels;
using System.Security.Claims;

namespace QuanLyDoAn.Controllers
{
    public class CartController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CartController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.GetAsync("api/cart");
                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                        return RedirectToAction("Login", "Auth");
                    
                    throw new Exception($"API error: {response.StatusCode}");
                }

                var cart = await response.Content.ReadFromJsonAsync<CartViewModel>();
                return View(cart ?? new CartViewModel 
                { 
                    Items = new List<CartItemViewModel>(), 
                    Packages = new List<CartPackageViewModel>() 
                });
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading cart";
                return View(new CartViewModel 
                { 
                    Items = new List<CartItemViewModel>(), 
                    Packages = new List<CartPackageViewModel>() 
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int cartItemPackageId, int quantity, bool isPackage)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.PutAsJsonAsync($"api/cart/update-quantity", new
                {
                    cartItemPackageId,
                    quantity,
                    isPackage
                });

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Failed to update quantity";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error updating quantity";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Checkout()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.PostAsync("api/cart/checkout", null);
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Checkout failed";
                    return RedirectToAction(nameof(Index));
                }

                TempData["Success"] = "Đã đặt thành công!";
                return RedirectToAction("Orders", "Account");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error during checkout";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Add(int itemId, bool isPackage)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.PostAsJsonAsync("api/cart/add", new
                {
                    itemId,
                    isPackage
                });

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Failed to add item to cart";
                    return RedirectToAction(nameof(Index));
                }

                TempData["Success"] = "Đã thêm sản phẩm vào giỏ!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error adding item to cart";
                return RedirectToAction(nameof(Index));
            }
        }

        private void AddJwtToken(HttpClient client)
        {
            var token = HttpContext.Session.GetString("ApiJwt");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = 
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }
    }
}