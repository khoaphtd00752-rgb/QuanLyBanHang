using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyDoAn_Shared.Models;

namespace QuanLyDoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PackagesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public PackagesController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // GET: Admin/Packages
        public async Task<IActionResult> Index()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.GetAsync("api/admin/packages");
                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                        return RedirectToAction("Login", "Auth", new { area = "" });

                    throw new Exception($"API error: {response.StatusCode}");
                }

                var packages = await response.Content.ReadFromJsonAsync<List<Package>>();
                return View(packages ?? new List<Package>());
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading packages";
                return View(new List<Package>());
            }
        }

        // GET: Admin/Packages/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.GetAsync($"api/admin/packages/{id}");
                if (!response.IsSuccessStatusCode)
                    return NotFound();

                var package = await response.Content.ReadFromJsonAsync<Package>();
                return View(package);
            }
            catch
            {
                return NotFound();
            }
        }

        // GET: Admin/Packages/Create
        public IActionResult Create()
        {
            return View(new Package { IsActive = true });
        }

        // POST: Admin/Packages/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description,DiscountPercentage,IsActive")] Package package)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var client = _httpClientFactory.CreateClient("ApiClient");
                    AddJwtToken(client);

                    package.CreatedAt = DateTime.Now;
                    var response = await client.PostAsJsonAsync("api/admin/packages", package);

                    if (response.IsSuccessStatusCode)
                    {
                        var createdPackage = await response.Content.ReadFromJsonAsync<Package>();
                        return RedirectToAction(nameof(Index));
                    }

                    ModelState.AddModelError("", "Failed to create package");
                }
                catch
                {
                    ModelState.AddModelError("", "Error creating package");
                }
            }
            return View(package);
        }

        // GET: Admin/Packages/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.GetAsync($"api/admin/packages/{id}");
                if (!response.IsSuccessStatusCode)
                    return NotFound();

                var package = await response.Content.ReadFromJsonAsync<Package>();
                return View(package);
            }
            catch
            {
                return NotFound();
            }
        }

        // POST: Admin/Packages/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,DiscountPercentage,IsActive")] Package package)
        {
            if (id != package.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var client = _httpClientFactory.CreateClient("ApiClient");
                    AddJwtToken(client);

                    package.ModifiedAt = DateTime.Now;
                    var response = await client.PutAsJsonAsync($"api/admin/packages/{id}", package);

                    if (response.IsSuccessStatusCode)
                        return RedirectToAction(nameof(Index));

                    ModelState.AddModelError("", "Failed to update package");
                }
                catch
                {
                    ModelState.AddModelError("", "Error updating package");
                }
            }
            return View(package);
        }

        // GET: Admin/Packages/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.GetAsync($"api/admin/packages/{id}");
                if (!response.IsSuccessStatusCode)
                    return NotFound();

                var package = await response.Content.ReadFromJsonAsync<Package>();
                return View(package);
            }
            catch
            {
                return NotFound();
            }
        }

        // POST: Admin/Packages/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.DeleteAsync($"api/admin/packages/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                        TempData["Error"] = "Cannot delete package with existing orders";
                    else
                        TempData["Error"] = "Failed to delete package";

                    return RedirectToAction(nameof(Index));
                }

                TempData["Success"] = "Package deleted successfully";
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                TempData["Error"] = "Error deleting package";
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
