using Microsoft.AspNetCore.Mvc;
using MentalHealthSupportSystem.Models.ViewModels;
using MentalHealthSupportSystem.Services;

namespace MentalHealthSupportSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _authService.RegisterUserAsync(model);

            if (user != null)
            {
                HttpContext.Session.SetInt32("UserId", user.UserId);
                HttpContext.Session.SetString("UserName", $"{user.FirstName} {user.LastName}");

                TempData["Success"] = "Registration successful!";
                return RedirectToAction("Dashboard", "Home");
            }

            ModelState.AddModelError("", "Email already exists or registration failed.");
            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _authService.LoginUserAsync(model);

            if (user != null)
            {
                HttpContext.Session.SetInt32("UserId", user.UserId);
                HttpContext.Session.SetString("UserName", $"{user.FirstName} {user.LastName}");

                TempData["Success"] = "Login successful!";
                return RedirectToAction("Dashboard", "Home");
            }

            ModelState.AddModelError("", "Invalid email or password.");
            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["Success"] = "Logged out successfully!";
            return RedirectToAction("Index", "Home");
        }
    }
}