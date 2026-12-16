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
    }
}
