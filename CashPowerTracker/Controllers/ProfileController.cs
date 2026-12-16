using System.Security.Claims;
using CashPowerTracker.Data;
using CashPowerTracker.Models;
using CashPowerTracker.Models.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CashPowerTracker.Controllers
{
    // The signed-in user's account: change name, change password, delete account.
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly AppDbContext _db;
        private readonly PasswordHasher<User> _hasher = new();

        public ProfileController(AppDbContext db)
        {
            _db = db;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET: /Profile
        public async Task<IActionResult> Index()
        {
            var user = await _db.Users.FindAsync(CurrentUserId);
            if (user == null) return NotFound();
            return View(new ProfileViewModel { FullName = user.FullName, Email = user.Email });
        }

        // POST: /Profile (save a new name)
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ProfileViewModel model)
        {
            var user = await _db.Users.FindAsync(CurrentUserId);
            if (user == null) return NotFound();
            model.Email = user.Email;
            if (string.IsNullOrWhiteSpace(model.FullName))
            {
                ModelState.AddModelError(nameof(model.FullName), "Full name is required.");
            }
            if (!ModelState.IsValid) return View(model);

            user.FullName = model.FullName.Trim();
            await _db.SaveChangesAsync();

            // Sign in again so the new name shows in the menu.
            await RefreshSignIn(user);
            TempData["Success"] = "Your name was saved.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Profile/ChangePassword
        public IActionResult ChangePassword() => View();

        // POST: /Profile/ChangePassword
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _db.Users.FindAsync(CurrentUserId);
            if (user == null) return NotFound();
            if (_hasher.VerifyHashedPassword(user, user.PasswordHash, model.CurrentPassword) == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(nameof(model.CurrentPassword), "Current password is wrong.");
                return View(model);
            }

            user.PasswordHash = _hasher.HashPassword(user, model.NewPassword);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Your password was changed.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Profile/Delete (confirmation page)
        public IActionResult Delete() => View();

        // POST: /Profile/Delete: removes the account and all its purchases and readings.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(DeleteAccountViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _db.Users.FindAsync(CurrentUserId);
            if (user == null) return NotFound();
            if (_hasher.VerifyHashedPassword(user, user.PasswordHash, model.Password) == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(nameof(model.Password), "Password is wrong.");
                return View(model);
            }

            _db.TokenPurchases.RemoveRange(_db.TokenPurchases.Where(p => p.UserId == user.Id));
            _db.MeterReadings.RemoveRange(_db.MeterReadings.Where(r => r.UserId == user.Id));
            _db.Users.Remove(user);
            await _db.SaveChangesAsync();

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["Success"] = "Your account and all its records were deleted.";
            return RedirectToAction("Index", "Home");
        }

        private async Task RefreshSignIn(User user)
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
