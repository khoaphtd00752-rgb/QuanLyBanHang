using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.Features;
using System.Net.Http.Headers;
using QuanLyDoAn_Shared.Models;

namespace QuanLyDoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ItemsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ItemsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // GET: Admin/Items
        public async Task<IActionResult> Index()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.GetAsync("api/admin/items");
                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                        return RedirectToAction("Login", "Auth", new { area = "" });

                    throw new Exception($"API error: {response.StatusCode}");
                }

                var items = await response.Content.ReadFromJsonAsync<List<Item>>();
                return View(items ?? new List<Item>());
            }
            catch
            {
                TempData["Error"] = "Error loading items";
                return View(new List<Item>());
            }
        }

        // GET: Admin/Items/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.GetAsync($"api/admin/items/{id}");
                if (!response.IsSuccessStatusCode) return NotFound();

                var item = await response.Content.ReadFromJsonAsync<Item>();
                return View(item);
            }
            catch
            {
                return NotFound();
            }
        }

        // GET: Admin/Items/Create
        public IActionResult Create()
        {
            return View(new Item { IsActive = true });
        }

        // POST: Admin/Items/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description,BasePrice,ImageUrl,IsActive")] Item item)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var client = _httpClientFactory.CreateClient("ApiClient");
                    AddJwtToken(client);

                    var response = await client.PostAsJsonAsync("api/admin/items", item);
                    if (response.IsSuccessStatusCode)
                        return RedirectToAction(nameof(Index));

                    ModelState.AddModelError("", "Failed to create item");
                }
                catch
                {
                    ModelState.AddModelError("", "Error creating item");
                }
            }
            return View(item);
        }

        // GET: Admin/Items/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.GetAsync($"api/admin/items/{id}");
                if (!response.IsSuccessStatusCode) return NotFound();

                var item = await response.Content.ReadFromJsonAsync<Item>();
                return View(item);
            }
            catch
            {
                return NotFound();
            }
        }

        // POST: Admin/Items/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,BasePrice,ImageUrl,IsActive")] Item item)
        {
            if (id != item.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var client = _httpClientFactory.CreateClient("ApiClient");
                    AddJwtToken(client);

                    var response = await client.PutAsJsonAsync($"api/admin/items/{id}", item);
                    if (response.IsSuccessStatusCode)
                        return RedirectToAction(nameof(Index));

                    ModelState.AddModelError("", "Failed to update item");
                }
                catch
                {
                    ModelState.AddModelError("", "Error updating item");
                }
            }
            return View(item);
        }

        // GET: Admin/Items/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.GetAsync($"api/admin/items/{id}");
                if (!response.IsSuccessStatusCode) return NotFound();

                var item = await response.Content.ReadFromJsonAsync<Item>();
                return View(item);
            }
            catch
            {
                return NotFound();
            }
        }

        // POST: Admin/Items/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.DeleteAsync($"api/admin/items/{id}");
                if (response.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));

                TempData["Error"] = "Failed to delete item";
            }
            catch
            {
                TempData["Error"] = "Error deleting item";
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