using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using QuanLyDoAn_Shared.Models;
using QuanLyDoAn_Shared.Models.ViewModels;

namespace QuanLyDoAn.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AccountController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Orders()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.GetAsync("api/account/orders");
                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                        return RedirectToAction("Login", "Auth");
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

        public async Task<IActionResult> Edit()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.GetAsync("api/account/profile");
                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                        return RedirectToAction("Login", "Auth");
                    return NotFound();
                }

                var profile = await response.Content.ReadFromJsonAsync<AccountViewModel>();
                profile.APIKey = HttpContext.Session.GetString("ApiJwt");
                return View(profile);
            }
            catch
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AccountViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                AddJwtToken(client);

                var response = await client.PutAsJsonAsync("api/account/profile", model);
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadFromJsonAsync<Dictionary<string, List<string>>>();
                    if (error != null && error.TryGetValue("errors", out var errors))
                    {
                        foreach (var err in errors)
                            ModelState.AddModelError("", err);
                    }
                    else
                    {
                        ModelState.AddModelError("", "Failed to update profile");
                    }
                    return View(model);
                }

                var result = await response.Content.ReadFromJsonAsync<Dictionary<string, bool>>();
                if (result != null && result.GetValueOrDefault("shouldLogout", false))
                {
                    await HttpContext.SignOutAsync();
                    return RedirectToAction("Login", "Auth");
                }

                return RedirectToAction("Index", "Home");
            }
            catch
            {
                ModelState.AddModelError("", "Error updating profile");
                return View(model);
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
