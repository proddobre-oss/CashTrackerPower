using System.Diagnostics;
using System.Security.Claims;
using CashPowerTracker.Data;
using CashPowerTracker.Models;
using CashPowerTracker.Models.ViewModels;
using CashPowerTracker.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CashPowerTracker.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        // GET: / (Home/Dashboard). Signed-in users also see their prediction and reminder.
        public async Task<IActionResult> Index()
        {
            var model = new DashboardViewModel();
            if (User.Identity?.IsAuthenticated == true)
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var user = await _db.Users.FindAsync(userId);
                if (user != null)
                {
                    model.ThresholdDays = user.ReminderThresholdDays;
                    model.Usage = await UsageCalculator.ForUserAsync(_db, userId);
                    model.Reminder = UsageCalculator.GetReminder(model.Usage, user.ReminderThresholdDays);

                    // Last 10 readings for the chart, shown oldest to newest.
                    var latest = await _db.MeterReadings
                        .Where(r => r.UserId == userId)
                        .OrderByDescending(r => r.ReadingDate)
                        .Take(10)
                        .ToListAsync();
                    model.RecentReadings = latest.OrderBy(r => r.ReadingDate).ToList();

                    model.PurchaseCount = await _db.TokenPurchases.CountAsync(p => p.UserId == userId);
                    model.ReadingCount = await _db.MeterReadings.CountAsync(r => r.UserId == userId);
                }
            }
            return View(model);
        }

        // Friendly page for errors such as 404 Not Found.
        [Route("Home/StatusCode/{code:int}")]
        public IActionResult StatusCodePage(int code)
        {
            ViewData["Code"] = code;
            return View("StatusCode");
        }

        // Friendly page for unexpected errors.
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
