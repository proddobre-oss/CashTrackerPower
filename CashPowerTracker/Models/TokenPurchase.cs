using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CashPowerTracker.Models
{
    // One cash power token bought by the user.
    public class TokenPurchase
    {
        public int Id { get; set; }

        // Foreign key to Users.Id (the owner of this record).
        public int UserId { get; set; }
        public User? User { get; set; }

        [Required(ErrorMessage = "Purchase date is required.")]
        [DataType(DataType.Date)]
        [NotFutureDate]
        [Display(Name = "Purchase date")]
        public DateTime PurchaseDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Amount paid is required.")]
        [Range(typeof(decimal), "0.01", "99999999.99", ErrorMessage = "Amount paid must be between 0.01 and 99,999,999.99 RWF.")]
        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Amount paid (RWF)")]
        public decimal? AmountPaid { get; set; }

        [Required(ErrorMessage = "Units received is required.")]
        [Range(typeof(decimal), "0.01", "99999999.99", ErrorMessage = "Units received must be between 0.01 and 99,999,999.99 kWh.")]
        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Units received (kWh)")]
        public decimal? UnitsReceived { get; set; }
    }
}
