using CashPowerTracker.Services;

namespace CashPowerTracker.Models.ViewModels
{
    // Data shown on the Home/Dashboard page.
    public class DashboardViewModel
    {
        public UsageResult? Usage { get; set; }
        public string? Reminder { get; set; }
        public int ThresholdDays { get; set; }

        // Latest meter readings (oldest first), used for the chart.
        public List<MeterReading> RecentReadings { get; set; } = new();

        // How many records the user has, used by the "Get started" checklist.
        public int PurchaseCount { get; set; }
        public int ReadingCount { get; set; }

        // Spending card: money and units for this month and last month.
        public decimal SpentThisMonth { get; set; }
        public decimal SpentLastMonth { get; set; }
        public decimal UnitsBoughtThisMonth { get; set; }

        // Average price per kWh this month, or of the latest purchase when none this month.
        public decimal? PricePerUnit { get; set; }
    }
}
