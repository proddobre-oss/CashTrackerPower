using System.Globalization;
using System.Security.Claims;
using System.Text;
using CashPowerTracker.Data;
using CashPowerTracker.Models;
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
            var (m, y) = CheckMonth(month, year, showError: true);
            var (model, _) = await BuildSummary(m, y);
            return View(model);
        }

        // GET: /Summary/Export?month=11&year=2026: downloads the summary as a CSV file for Excel.
        public async Task<IActionResult> Export(int? month, int? year)
        {
            var (m, y) = CheckMonth(month, year, showError: false);
            var (model, monthPurchases) = await BuildSummary(m, y);
            var inv = CultureInfo.InvariantCulture;
            string monthName = new DateTime(y, m, 1).ToString("MMMM yyyy", inv);

            var csv = new StringBuilder();
            csv.AppendLine("Cash Power Tracker - Monthly summary");
            csv.AppendLine($"Month,{monthName}");
            csv.AppendLine($"Money spent (RWF),{model.MoneySpent.ToString("0.00", inv)}");
            csv.AppendLine($"Units bought (kWh),{model.UnitsBought.ToString("0.00", inv)}");
            csv.AppendLine($"Units used (kWh),{model.UnitsUsed.ToString("0.00", inv)}");
            csv.AppendLine($"Average price per unit (RWF/kWh),{(model.PricePerUnit.HasValue ? model.PricePerUnit.Value.ToString("0.00", inv) : "")}");
            csv.AppendLine();
            csv.AppendLine("Purchases this month");
            csv.AppendLine("Purchase date,Amount paid (RWF),Units received (kWh)");
            foreach (var p in monthPurchases.OrderBy(p => p.PurchaseDate))
            {
                csv.AppendLine($"{p.PurchaseDate.ToString("yyyy-MM-dd", inv)},{(p.AmountPaid ?? 0).ToString("0.00", inv)},{(p.UnitsReceived ?? 0).ToString("0.00", inv)}");
            }

            // The UTF-8 byte order mark helps Excel open the file correctly.
            var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
            return File(bytes, "text/csv", $"cash-power-summary-{y}-{m:00}.csv");
        }

        // Keeps month and year in range; falls back to the current month.
        private (int Month, int Year) CheckMonth(int? month, int? year, bool showError)
        {
            int m = month ?? DateTime.Today.Month;
            int y = year ?? DateTime.Today.Year;
            if (m < 1 || m > 12 || y < 2000 || y > DateTime.Today.Year)
            {
                if (showError)
                {
                    TempData["Error"] = "Choose a month from 1 to 12 and a year from 2000 to this year.";
                }
                m = DateTime.Today.Month;
                y = DateTime.Today.Year;
            }
            return (m, y);
        }

        // Works out the summary of one month for the signed-in user.
        private async Task<(MonthlySummaryViewModel Model, List<TokenPurchase> MonthPurchases)> BuildSummary(int m, int y)
        {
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
            return (model, monthPurchases);
        }
    }
}
