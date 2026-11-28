using CashPowerTracker.Data;
using CashPowerTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace CashPowerTracker.Services
{
    // Units used between two readings that follow each other.
    public record UsagePeriod(DateTime StartDate, DateTime EndDate, decimal UnitsUsed);

    // Result of the prediction shown on the dashboard.
    public class UsageResult
    {
        public bool HasEnoughData { get; set; }
        public string Message { get; set; } = "";
        public decimal AverageDailyUse { get; set; }
        public decimal LatestUnits { get; set; }
        public DateTime LatestReadingDate { get; set; }
        public decimal DaysUnitsLast { get; set; }
        public DateTime RunOutDate { get; set; }
        public int DaysLeft { get; set; }
    }

    // All usage calculations (daily average, run-out date, days left, reminder).
    public static class UsageCalculator
    {
        // Units used between each pair of readings:
        // earlier reading + units bought after the earlier date up to the later date - later reading.
        public static List<UsagePeriod> GetPeriods(List<MeterReading> readings, List<TokenPurchase> purchases)
        {
            var sorted = readings.OrderBy(r => r.ReadingDate).ToList();
            var periods = new List<UsagePeriod>();
            for (int i = 1; i < sorted.Count; i++)
            {
                var earlier = sorted[i - 1];
                var later = sorted[i];
                decimal bought = purchases
                    .Where(p => p.PurchaseDate > earlier.ReadingDate && p.PurchaseDate <= later.ReadingDate)
                    .Sum(p => p.UnitsReceived ?? 0);
                decimal used = (earlier.RemainingUnits ?? 0) + bought - (later.RemainingUnits ?? 0);
                periods.Add(new UsagePeriod(earlier.ReadingDate, later.ReadingDate, used));
            }
            return periods;
        }

        // Average daily use, how long the units last, run-out date and days left.
        public static UsageResult Calculate(List<MeterReading> readings, List<TokenPurchase> purchases, DateTime today)
        {
            var result = new UsageResult();
            if (readings.Count < 2)
            {
                result.Message = "At least 2 meter readings are needed to calculate your daily use.";
                return result;
            }

            var sorted = readings.OrderBy(r => r.ReadingDate).ToList();
            var first = sorted.First();
            var latest = sorted.Last();
            result.LatestUnits = latest.RemainingUnits ?? 0;
            result.LatestReadingDate = latest.ReadingDate;

            // Average daily use = total units used / number of days.
            decimal totalUsed = GetPeriods(sorted, purchases).Sum(p => p.UnitsUsed);
            int days = (latest.ReadingDate - first.ReadingDate).Days;
            result.AverageDailyUse = totalUsed / days;

            if (result.AverageDailyUse <= 0)
            {
                result.Message = "No units were used between your readings, so the run-out date cannot be predicted.";
                return result;
            }

            // Days units will last = latest reading / average.
            result.DaysUnitsLast = result.LatestUnits / result.AverageDailyUse;
            // Run-out date = latest reading date + days units last.
            result.RunOutDate = latest.ReadingDate.AddDays((double)result.DaysUnitsLast).Date;
            // Days left = run-out date - today.
            result.DaysLeft = (result.RunOutDate - today.Date).Days;
            result.HasEnoughData = true;
            return result;
        }

        // Loads the user's records from the database and calculates the result.
        public static async Task<UsageResult> ForUserAsync(AppDbContext db, int userId)
        {
            var readings = await db.MeterReadings.Where(r => r.UserId == userId).ToListAsync();
            var purchases = await db.TokenPurchases.Where(p => p.UserId == userId).ToListAsync();
            return Calculate(readings, purchases, DateTime.Today);
        }

        // Reminder text when days left <= threshold, otherwise null.
        public static string? GetReminder(UsageResult result, int thresholdDays)
        {
            if (!result.HasEnoughData || result.DaysLeft > thresholdDays) return null;
            if (result.DaysLeft < 0)
                return $"Reminder: your units were predicted to run out on {result.RunOutDate:dd MMM yyyy}. Buy more cash power and add a new reading.";
            return $"Reminder: your units will run out in {result.DaysLeft} day(s), on {result.RunOutDate:dd MMM yyyy}. Buy more cash power soon.";
        }
    }
}
