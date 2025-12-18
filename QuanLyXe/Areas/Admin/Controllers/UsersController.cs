using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyDoAn_Shared.Models;
using QuanLyDoAn.Areas.Admin.Models.ViewModels;

namespace QuanLyDoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly SelectList _definedRoles;

        public UsersController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            _definedRoles = new SelectList(new[] { "Admin", "User" });
        }

        // GET: Admin/Users
        public async Task<IActionResult> Index()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.GetAsync("api/admin/users");
                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                        return RedirectToAction("Login", "Auth", new { area = "" });
                    
                    throw new Exception($"API error: {response.StatusCode}");
                }

                var users = await response.Content.ReadFromJsonAsync<List<User>>();
                return View(users ?? new List<User>());
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading users";
                return View(new List<User>());
            }
        }

        // GET: Admin/Users/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.GetAsync($"api/admin/users/{id}");
                if (!response.IsSuccessStatusCode)
                    return NotFound();

                var user = await response.Content.ReadFromJsonAsync<User>();
                return View(user);
            }
            catch
            {
                return NotFound();
            }
        }

        // GET: Admin/Users/Create
        public IActionResult Create()
        {
            ViewBag.Roles = _definedRoles;
            return View(new UserViewModel { IsActive = true });
        }

        // POST: Admin/Users/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var client = _httpClientFactory.CreateClient("ApiClient");
                    AddJwtToken(client);

                    var response = await client.PostAsJsonAsync("api/admin/users", model);
                    if (response.IsSuccessStatusCode)
                        return RedirectToAction(nameof(Index));

                    var error = await response.Content.ReadFromJsonAsync<Dictionary<string, string[]>>();
                    if (error != null && error.ContainsKey("errors"))
                    {
                        foreach (var err in error["errors"])
                            ModelState.AddModelError("", err);
                    }
                    else
                    {
                        ModelState.AddModelError("", "Failed to create user");
                    }
                }
                catch
                {
                    ModelState.AddModelError("", "Error creating user");
                }
            }

            ViewBag.Roles = _definedRoles;
            return View(model);
        }

        // GET: Admin/Users/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.GetAsync($"api/admin/users/{id}");
                if (!response.IsSuccessStatusCode)
                    return NotFound();

                var user = await response.Content.ReadFromJsonAsync<User>();
                var viewModel = new UserViewModel
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    PhoneNumber = user.PhoneNumber,
                    Address = user.Address,
                    Role = user.Role,
                    IsActive = user.IsActive
                };

                ViewBag.Roles = _definedRoles;
                return View(viewModel);
            }
            catch
            {
                return NotFound();
            }
        }

        // POST: Admin/Users/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UserViewModel model)
        {
            if (id != model.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var client = _httpClientFactory.CreateClient("ApiClient");
                    AddJwtToken(client);

                    var response = await client.PutAsJsonAsync($"api/admin/users/{id}", model);
                    if (response.IsSuccessStatusCode)
                        return RedirectToAction(nameof(Index));

                    var error = await response.Content.ReadFromJsonAsync<Dictionary<string, string[]>>();
                    if (error != null && error.ContainsKey("errors"))
                    {
                        foreach (var err in error["errors"])
                            ModelState.AddModelError("", err);
                    }
                    else
                    {
                        ModelState.AddModelError("", "Failed to update user");
                    }
                }
                catch
                {
                    ModelState.AddModelError("", "Error updating user");
                }
            }

            ViewBag.Roles = _definedRoles;
            return View(model);
        }

        // POST: Admin/Users/Delete/5
        
      
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.GetAsync($"api/admin/users/{id}");
                if (!response.IsSuccessStatusCode)
                    return NotFound();

                var user = await response.Content.ReadFromJsonAsync<User>();
                return View(user);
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

                var response = await client.DeleteAsync($"api/admin/users/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                        TempData["Error"] = "Cannot delete user";
                    else
                        TempData["Error"] = "Failed to delete user";

                    return RedirectToAction(nameof(Index));
                }

                TempData["Success"] = "User deleted successfully";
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
