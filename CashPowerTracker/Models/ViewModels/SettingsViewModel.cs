using System.ComponentModel.DataAnnotations;

namespace CashPowerTracker.Models.ViewModels
{
    // Data typed into the Settings form.
    public class SettingsViewModel
    {
        [Required(ErrorMessage = "Reminder threshold is required.")]
        [Range(1, 60, ErrorMessage = "Reminder threshold must be a whole number from 1 to 60 days.")]
        [Display(Name = "Remind me when this many days (or fewer) are left")]
        public int? ReminderThresholdDays { get; set; }
    }
}
