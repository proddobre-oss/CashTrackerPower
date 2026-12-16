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
    }
}
