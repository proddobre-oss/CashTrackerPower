using System.Security.Claims;
using CashPowerTracker.Data;
using CashPowerTracker.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CashPowerTracker.Controllers
{
    // Lets the user change the reminder threshold (days).
    [Authorize]
    public class SettingsController : Controller
    {
        private readonly AppDbContext _db;

        public SettingsController(AppDbContext db)
        {
            _db = db;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET: /Settings
        public async Task<IActionResult> Index()
        {
            var user = await _db.Users.FindAsync(CurrentUserId);
            if (user == null) return NotFound();
            return View(new SettingsViewModel { ReminderThresholdDays = user.ReminderThresholdDays });
        }

        // POST: /Settings
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(SettingsViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _db.Users.FindAsync(CurrentUserId);
            if (user == null) return NotFound();
            user.ReminderThresholdDays = model.ReminderThresholdDays!.Value;
            await _db.SaveChangesAsync();
            TempData["Success"] = "Settings saved.";
            return RedirectToAction(nameof(Index));
        }
    }
}
