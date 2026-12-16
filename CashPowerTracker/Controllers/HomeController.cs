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

                    // Spending card: this month compared with last month.
                    var thisMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                    var lastMonth = thisMonth.AddMonths(-1);
                    var recentPurchases = await _db.TokenPurchases
                        .Where(p => p.UserId == userId && p.PurchaseDate >= lastMonth)
                        .ToListAsync();
                    var thisMonthPurchases = recentPurchases.Where(p => p.PurchaseDate >= thisMonth).ToList();
                    model.SpentThisMonth = thisMonthPurchases.Sum(p => p.AmountPaid ?? 0);
                    model.UnitsBoughtThisMonth = thisMonthPurchases.Sum(p => p.UnitsReceived ?? 0);
                    model.SpentLastMonth = recentPurchases.Where(p => p.PurchaseDate < thisMonth).Sum(p => p.AmountPaid ?? 0);
                    if (model.UnitsBoughtThisMonth > 0)
                    {
                        model.PricePerUnit = model.SpentThisMonth / model.UnitsBoughtThisMonth;
                    }
                    else
                    {
                        var lastPurchase = await _db.TokenPurchases
                            .Where(p => p.UserId == userId && p.UnitsReceived > 0)
                            .OrderByDescending(p => p.PurchaseDate)
                            .FirstOrDefaultAsync();
                        if (lastPurchase != null)
                        {
                            model.PricePerUnit = lastPurchase.AmountPaid / lastPurchase.UnitsReceived;
                        }
                    }
                }
            }
            return View(model);
        }

        // GET: /Home/About: what the app does and how the numbers are worked out.
        public IActionResult About() => View();

        // GET: /Home/Privacy: what information is saved and how it is protected.
        public IActionResult Privacy() => View();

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
