using EProducts.Web.Models;
using EProducts.Web.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace EProducts.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // GET: /Auth/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Auth/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginRequestDTO model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var response = await _authService.LoginAsync(model);

            if (response != null && response.IsSuccess)
            {
                // Extract login response
                var loginResponse = JsonSerializer.Deserialize<LoginResponseDTO>(
                    response.Result.ToString()!,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (loginResponse != null)
                {
                    // Store user info in session
                    HttpContext.Session.SetString("Token", loginResponse.Token);
                    HttpContext.Session.SetString("UserId", loginResponse.User.Id);
                    HttpContext.Session.SetString("UserEmail", loginResponse.User.Email);
                    HttpContext.Session.SetString("UserName", loginResponse.User.Name);
                    HttpContext.Session.SetString("UserRole", loginResponse.Role);

                    TempData["Success"] = "Login successful!";
                    return RedirectToAction("Index", "Home");
                }
            }

            TempData["Error"] = response?.Message ?? "Login failed";
            return View(model);
        }

        // GET: /Auth/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Auth/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterRequestDTO model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var response = await _authService.RegisterAsync(model);

            if (response != null && response.IsSuccess)
            {
                TempData["Success"] = "Registration successful! Please login.";
                return RedirectToAction("Login");
            }

            TempData["Error"] = response?.Message ?? "Registration failed";
            return View(model);
        }

        // GET: /Auth/Logout
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync();

            // Clear session
            HttpContext.Session.Clear();

            TempData["Success"] = "Logged out successfully!";
            return RedirectToAction("Index", "Home");
        }
    }
}
