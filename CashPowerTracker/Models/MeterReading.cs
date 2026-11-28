using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CashPowerTracker.Models
{
    // Units left on the meter on a given date (one reading per user per date).
    public class MeterReading
    {
        public int Id { get; set; }

        // Foreign key to Users.Id (the owner of this record).
        public int UserId { get; set; }
        public User? User { get; set; }

        [Required(ErrorMessage = "Reading date is required.")]
        [DataType(DataType.Date)]
        [NotFutureDate]
        [Display(Name = "Reading date")]
        public DateTime ReadingDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Remaining units is required.")]
        [Range(typeof(decimal), "0", "99999999.99", ErrorMessage = "Remaining units must be between 0 and 99,999,999.99 kWh.")]
        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Remaining units (kWh)")]
        public decimal? RemainingUnits { get; set; }
    }
}
