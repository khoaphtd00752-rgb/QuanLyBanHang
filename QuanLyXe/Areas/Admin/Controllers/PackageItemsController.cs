using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http.Headers;
using QuanLyDoAn_Shared.Models;

namespace QuanLyDoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PackageItemsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public PackageItemsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // GET: Admin/PackageItems
        public async Task<IActionResult> Index()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var resp = await client.GetAsync("api/admin/packageitems");
                if (!resp.IsSuccessStatusCode)
                {
                    TempData["Error"] = $"API error: {resp.StatusCode}";
                    return View(new List<PackageItem>());
                }

                var list = await resp.Content.ReadFromJsonAsync<List<PackageItem>>() ?? new List<PackageItem>();
                return View(list);
            }
            catch
            {
                TempData["Error"] = "Error loading package items";
                return View(new List<PackageItem>());
            }
        }

        // GET: Admin/PackageItems/Details?packageId=1&itemId=2
        public async Task<IActionResult> Details(int? packageId, int? itemId)
        {
            if (packageId == null || itemId == null) return NotFound();

            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var resp = await client.GetAsync($"api/admin/packageitems/{packageId}/{itemId}");
                if (!resp.IsSuccessStatusCode) return NotFound();

                var packageItem = await resp.Content.ReadFromJsonAsync<PackageItem>();
                return View(packageItem);
            }
            catch
            {
                return NotFound();
            }
        }

        // GET: Admin/PackageItems/Create
        public async Task<IActionResult> Create(int? packageId)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                // packages for select
                var pkResp = await client.GetAsync("api/admin/packages");
                var packages = pkResp.IsSuccessStatusCode
                    ? await pkResp.Content.ReadFromJsonAsync<List<Package>>() ?? new List<Package>()
                    : new List<Package>();

                ViewData["PackageId"] = new SelectList(packages.Where(p => p.IsActive), "Id", "Name", packageId);

                // items - if packageId supplied, show available items for that package to avoid duplicates
                List<Item> items;
                if (packageId.HasValue)
                {
                    var availResp = await client.GetAsync($"api/admin/packageitems/available-items/{packageId.Value}");
                    items = availResp.IsSuccessStatusCode ? await availResp.Content.ReadFromJsonAsync<List<Item>>() ?? new List<Item>() : new List<Item>();
                }
                else
                {
                    var itResp = await client.GetAsync("api/admin/items");
                    items = itResp.IsSuccessStatusCode ? await itResp.Content.ReadFromJsonAsync<List<Item>>() ?? new List<Item>() : new List<Item>();
                }

                ViewData["ItemId"] = new SelectList(items.Where(i => i.IsActive), "Id", "Name");
                return View(new PackageItem { PackageId = packageId ?? 0, Quantity = 1 });
            }
            catch
            {
                return NotFound();
            }
        }

        // POST: Admin/PackageItems/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PackageItem packageItem)
        {
            if (!ModelState.IsValid)
            {
                await PopulateSelects(packageItem.PackageId);
                return View(packageItem);
            }

            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var resp = await client.PostAsJsonAsync("api/admin/packageitems", packageItem);
                if (resp.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));

                // read errors
                try
                {
                    var err = await resp.Content.ReadFromJsonAsync<Dictionary<string, string[]>>();
                    if (err != null && err.TryGetValue("errors", out var errs))
                    {
                        foreach (var e in errs) ModelState.AddModelError("", e);
                    }
                    else
                    {
                        var text = await resp.Content.ReadAsStringAsync();
                        ModelState.AddModelError("", string.IsNullOrWhiteSpace(text) ? "Failed to create package item" : text);
                    }
                }
                catch
                {
                    var text = await resp.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", string.IsNullOrWhiteSpace(text) ? "Failed to create package item" : text);
                }
            }
            catch
            {
                ModelState.AddModelError("", "Error creating package item");
            }

            await PopulateSelects(packageItem.PackageId);
            return View(packageItem);
        }

        // GET: Admin/PackageItems/Edit?packageId=1&itemId=2
        public async Task<IActionResult> Edit(int? packageId, int? itemId)
        {
            if (packageId == null || itemId == null) return NotFound();

            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var resp = await client.GetAsync($"api/admin/packageitems/{packageId}/{itemId}");
                if (!resp.IsSuccessStatusCode) return NotFound();

                var packageItem = await resp.Content.ReadFromJsonAsync<PackageItem>();

                // populate selects
                await PopulateSelects(packageItem.PackageId);
                return View(packageItem);
            }
            catch
            {
                return NotFound();
            }
        }

        // POST: Admin/PackageItems/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int packageId, int itemId, PackageItem packageItem)
        {
            if (packageId != packageItem.PackageId || itemId != packageItem.ItemId) return NotFound();
            if (!ModelState.IsValid)
            {
                await PopulateSelects(packageItem.PackageId);
                return View(packageItem);
            }

            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var resp = await client.PutAsJsonAsync($"api/admin/packageitems/{packageId}/{itemId}", packageItem);
                if (resp.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));

                ModelState.AddModelError("", "Failed to update package item");
            }
            catch
            {
                ModelState.AddModelError("", "Error updating package item");
            }

            await PopulateSelects(packageItem.PackageId);
            return View(packageItem);
        }

        // GET: Admin/PackageItems/Delete?packageId=1&itemId=2
        public async Task<IActionResult> Delete(int? packageId, int? itemId)
        {
            if (packageId == null || itemId == null) return NotFound();

            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var resp = await client.GetAsync($"api/admin/packageitems/{packageId}/{itemId}");
                if (!resp.IsSuccessStatusCode) return NotFound();

                var packageItem = await resp.Content.ReadFromJsonAsync<PackageItem>();
                return View(packageItem);
            }
            catch
            {
                return NotFound();
            }
        }

        // POST: Admin/PackageItems/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int packageId, int itemId)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var resp = await client.DeleteAsync($"api/admin/packageitems/{packageId}/{itemId}");
                if (resp.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Package item removed successfully";
                    return RedirectToAction(nameof(Index));
                }

                TempData["Error"] = "Failed to remove package item";
            }
            catch
            {
                TempData["Error"] = "Error removing package item";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateSelects(int packageId)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            AddJwtToken(client);

            var pkResp = await client.GetAsync("api/admin/packages");
            var packages = pkResp.IsSuccessStatusCode ? await pkResp.Content.ReadFromJsonAsync<List<Package>>() ?? new List<Package>() : new List<Package>();
            ViewData["PackageId"] = new SelectList(packages.Where(p => p.IsActive), "Id", "Name", packageId);

            List<Item> items;
            if (packageId > 0)
            {
                var availResp = await client.GetAsync($"api/admin/packageitems/available-items/{packageId}");
                items = availResp.IsSuccessStatusCode ? await availResp.Content.ReadFromJsonAsync<List<Item>>() ?? new List<Item>() : new List<Item>();
            }
            else
            {
                var itResp = await client.GetAsync("api/admin/items");
                items = itResp.IsSuccessStatusCode ? await itResp.Content.ReadFromJsonAsync<List<Item>>() ?? new List<Item>() : new List<Item>();
            }

            ViewData["ItemId"] = new SelectList(items.Where(i => i.IsActive), "Id", "Name");
        }

        private void AddJwtToken(HttpClient client)
        {
            string token = null;
            var sessionFeature = HttpContext.Features.Get<ISessionFeature>();
            if (sessionFeature?.Session != null)
                token = HttpContext.Session.GetString("ApiJwt");
            else if (Request.Cookies.TryGetValue("ApiJwt", out var cookieToken))
                token = cookieToken;

            if (!string.IsNullOrEmpty(token))
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }
}
