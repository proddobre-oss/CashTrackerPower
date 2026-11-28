namespace CashPowerTracker.Models.ViewModels
{
    // Totals for one chosen month and year.
    public class MonthlySummaryViewModel
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal MoneySpent { get; set; }
        public decimal UnitsBought { get; set; }
        public decimal UnitsUsed { get; set; }
        // Money spent / units bought (null when no units were bought).
        public decimal? PricePerUnit { get; set; }
    }
}
