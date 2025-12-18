using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using QuanLyDoAn_Shared.Models;
using QuanLyDoAn_Shared.Models.ViewModels;
using System.Security.Claims;

namespace QuanLyDoAn.Controllers
{
    public class AuthController : Controller
    {
        private readonly ILogger<AuthController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public AuthController(ILogger<AuthController> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("ApiClient");
            var response = await client.PostAsJsonAsync("api/auth/token", model);
            
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Invalid credentials");
                return View(model);
            }

            var result = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
            if (result == null || !result.TryGetValue("token", out var token))
            {
                ModelState.AddModelError("", "Authentication failed");
                return View(model);
            }

            // Parse JWT token and create claims
            var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);
            var claims = jwt.Claims.ToList();

            // Sign in user with cookie authentication
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties 
            { 
                IsPersistent = model.RememberMe,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            // Store JWT token in session for API calls
            HttpContext.Session.SetString("ApiJwt", token);
            _logger.Log(LogLevel.Information, "Set user's ApiJwt session to: " + token);

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("ApiClient");
            var response = await client.PostAsJsonAsync("api/auth/register", model);

            if (!response.IsSuccessStatusCode)
            {
                var errors = await response.Content.ReadFromJsonAsync<Dictionary<string, List<string>>>();
                if (errors != null && errors.TryGetValue("errors", out var errorList))
                {
                    foreach (var error in errorList)
                    {
                        ModelState.AddModelError("", error);
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Registration failed");
                }
                return View(model);
            }

            return RedirectToAction(nameof(Login));
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            // Clear the cookie authentication
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            
            // Clear the JWT token from session
            HttpContext.Session.Remove("ApiJwt");
            
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> VerifyEmail(string email)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var response = await client.GetAsync($"api/auth/verify-email?email={Uri.EscapeDataString(email)}");
            
            if (!response.IsSuccessStatusCode)
                return Json(new { exists = false });

            var result = await response.Content.ReadFromJsonAsync<Dictionary<string, bool>>();
            return Json(new { exists = result?.GetValueOrDefault("exists", false) });
        }

        [HttpGet]
        public async Task<IActionResult> VerifyUsername(string username)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var response = await client.GetAsync($"api/auth/verify-username?username={Uri.EscapeDataString(username)}");
            
            if (!response.IsSuccessStatusCode)
                return Json(new { exists = false });

            var result = await response.Content.ReadFromJsonAsync<Dictionary<string, bool>>();
            return Json(new { exists = result?.GetValueOrDefault("exists", false) });
        }
    }
}