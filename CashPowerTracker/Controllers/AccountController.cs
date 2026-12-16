using System.Security.Claims;
using CashPowerTracker.Data;
using CashPowerTracker.Models;
using CashPowerTracker.Models.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace CashPowerTracker.Controllers
{
    // Register, sign in and sign out.
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;
        private readonly PasswordHasher<User> _hasher = new();

        public AccountController(AppDbContext db)
        {
            _db = db;
        }

        // GET: /Account/Register
        public IActionResult Register() => View();

        // POST: /Account/Register (limited to 5 attempts per minute)
        [HttpPost, ValidateAntiForgeryToken, EnableRateLimiting("login")]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            string email = model.Email?.Trim().ToLower() ?? "";
            if (ModelState.IsValid && await _db.Users.AnyAsync(u => u.Email == email))
            {
                ModelState.AddModelError(nameof(model.Email), "This email is already registered.");
            }
            if (!ModelState.IsValid) return View(model);

            var user = new User { FullName = model.FullName.Trim(), Email = email };
            user.PasswordHash = _hasher.HashPassword(user, model.Password);
            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            await SignInUser(user);
            TempData["Success"] = "Your account was created. Welcome!";
            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/Login
        public IActionResult Login() => View();

        // POST: /Account/Login (limited to 5 attempts per minute)
        [HttpPost, ValidateAntiForgeryToken, EnableRateLimiting("login")]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            string email = model.Email.Trim().ToLower();
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null ||
                _hasher.VerifyHashedPassword(user, user.PasswordHash, model.Password) == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "Wrong email or password.");
                return View(model);
            }

            await SignInUser(user);
            return RedirectToAction("Index", "Home");
        }

        // POST: /Account/Logout
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["Success"] = "You have signed out.";
            return RedirectToAction("Login");
        }

        // Saves the user's Id and name in the sign-in cookie.
        private async Task SignInUser(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        }
    }
}
