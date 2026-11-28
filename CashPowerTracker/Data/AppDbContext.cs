using CashPowerTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace CashPowerTracker.Data
{
    // Entity Framework Core connection to the CashPowerTrackerDB database.
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<TokenPurchase> TokenPurchases => Set<TokenPurchase>();
        public DbSet<MeterReading> MeterReadings => Set<MeterReading>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Email must be unique.
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<User>().Property(u => u.ReminderThresholdDays).HasDefaultValue(3);

            // Only one meter reading per user per date.
            modelBuilder.Entity<MeterReading>().HasIndex(r => new { r.UserId, r.ReadingDate }).IsUnique();

            // Store dates without time.
            modelBuilder.Entity<TokenPurchase>().Property(p => p.PurchaseDate).HasColumnType("date");
            modelBuilder.Entity<MeterReading>().Property(r => r.ReadingDate).HasColumnType("date");

            // Required amounts in the database (nullable in C# only so empty input shows a clear message).
            modelBuilder.Entity<TokenPurchase>().Property(p => p.AmountPaid).IsRequired();
            modelBuilder.Entity<TokenPurchase>().Property(p => p.UnitsReceived).IsRequired();
            modelBuilder.Entity<MeterReading>().Property(r => r.RemainingUnits).IsRequired();
        }
    }
}
