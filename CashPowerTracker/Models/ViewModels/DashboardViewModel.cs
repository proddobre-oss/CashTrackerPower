using CashPowerTracker.Services;

namespace CashPowerTracker.Models.ViewModels
{
    // Data shown on the Home/Dashboard page.
    public class DashboardViewModel
    {
        public UsageResult? Usage { get; set; }
        public string? Reminder { get; set; }
        public int ThresholdDays { get; set; }
    }
}
