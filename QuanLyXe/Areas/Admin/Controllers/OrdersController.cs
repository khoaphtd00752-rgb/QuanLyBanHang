using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http.Features;
using System.Net.Http.Headers;
using QuanLyDoAn_Shared.Models;

namespace QuanLyDoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OrdersController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly SelectList _definedStatuses;

        public OrdersController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            _definedStatuses = new SelectList(new[] { "Chờ xử lý", "Đang giao", "Đã giao" });
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.GetAsync("api/admin/orders");
                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                        return RedirectToAction("Login", "Auth", new { area = "" });
                    
                    throw new Exception($"API error: {response.StatusCode}");
                }

                var orders = await response.Content.ReadFromJsonAsync<List<Order>>();
                return View(orders ?? new List<Order>());
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading orders";
                return View(new List<Order>());
            }
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.GetAsync($"api/admin/orders/{id}");
                if (!response.IsSuccessStatusCode)
                    return NotFound();

                var order = await response.Content.ReadFromJsonAsync<Order>();
                return View(order);
            }
            catch
            {
                return NotFound();
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.GetAsync($"api/admin/orders/{id}");
                if (!response.IsSuccessStatusCode)
                    return NotFound();

                var order = await response.Content.ReadFromJsonAsync<Order>();
                ViewBag.Status = _definedStatuses;
                return View(order);
            }
            catch
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,UserId,TotalAmount,Status,CreatedAt,UpdatedAt")] Order order)
        {
            if (id != order.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var client = _httpClientFactory.CreateClient("ApiClient");
                    AddJwtToken(client);

                    var response = await client.PutAsJsonAsync($"api/admin/orders/{id}", order);
                    if (response.IsSuccessStatusCode)
                        return RedirectToAction(nameof(Index));

                    ModelState.AddModelError("", "Failed to update order");
                }
                catch
                {
                    ModelState.AddModelError("", "Error updating order");
                }
            }

            ViewBag.Status = _definedStatuses;
            return View(order);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.GetAsync($"api/admin/orders/{id}");
                if (!response.IsSuccessStatusCode)
                    return NotFound();

                var order = await response.Content.ReadFromJsonAsync<Order>();
                return View(order);
            }
            catch
            {
                return NotFound();
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.DeleteAsync($"api/admin/orders/{id}");
                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Order deleted successfully";
                    return RedirectToAction(nameof(Index));
                }

                TempData["Error"] = "Failed to delete order";
            }
            catch
            {
                TempData["Error"] = "Error deleting order";
            }

            return RedirectToAction(nameof(Index));
        }

        private void AddJwtToken(HttpClient client)
        {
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
        }
    }
}