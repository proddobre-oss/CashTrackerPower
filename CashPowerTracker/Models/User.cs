using System.ComponentModel.DataAnnotations;

namespace CashPowerTracker.Models
{
    // A person who uses the app. Each user owns their own purchases and readings.
    public class User
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Full name")]
        public string FullName { get; set; } = "";

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; } = "";

        // Only the hash is stored, never the plain password.
        [Required]
        public string PasswordHash { get; set; } = "";

        // Show a reminder when this many days (or fewer) of units are left.
        [Range(1, 60)]
        [Display(Name = "Reminder threshold (days)")]
        public int ReminderThresholdDays { get; set; } = 3;

        public List<TokenPurchase> TokenPurchases { get; set; } = new();
        public List<MeterReading> MeterReadings { get; set; } = new();
    }
}
