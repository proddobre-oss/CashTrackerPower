using System.Security.Claims;
using CashPowerTracker.Data;
using CashPowerTracker.Models.ViewModels;
using CashPowerTracker.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CashPowerTracker.Controllers
{
    // Monthly summary: money spent, units bought, units used and price per unit.
    [Authorize]
    public class SummaryController : Controller
    {
        private readonly AppDbContext _db;

        public SummaryController(AppDbContext db)
        {
            _db = db;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET: /Summary?month=11&year=2026 (current month when empty)
        public async Task<IActionResult> Index(int? month, int? year)
        {
            int m = month ?? DateTime.Today.Month;
            int y = year ?? DateTime.Today.Year;
            if (m < 1 || m > 12 || y < 2000 || y > DateTime.Today.Year)
            {
                TempData["Error"] = "Choose a month from 1 to 12 and a year from 2000 to this year.";
                m = DateTime.Today.Month;
                y = DateTime.Today.Year;
            }

            // Always read fresh data, so results include any edit or delete.
            var purchases = await _db.TokenPurchases.Where(p => p.UserId == CurrentUserId).ToListAsync();
            var readings = await _db.MeterReadings.Where(r => r.UserId == CurrentUserId).ToListAsync();

            var monthPurchases = purchases.Where(p => p.PurchaseDate.Month == m && p.PurchaseDate.Year == y).ToList();
            var model = new MonthlySummaryViewModel
            {
                Month = m,
                Year = y,
                MoneySpent = monthPurchases.Sum(p => p.AmountPaid ?? 0),
                UnitsBought = monthPurchases.Sum(p => p.UnitsReceived ?? 0),
                // Units used between readings, counted in the month of the later reading.
                UnitsUsed = UsageCalculator.GetPeriods(readings, purchases)
                    .Where(p => p.EndDate.Month == m && p.EndDate.Year == y)
                    .Sum(p => p.UnitsUsed)
            };
            if (model.UnitsBought > 0)
            {
                model.PricePerUnit = model.MoneySpent / model.UnitsBought;
            }
            return View(model);
        }
    }
}
