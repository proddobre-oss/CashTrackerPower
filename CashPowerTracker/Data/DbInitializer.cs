using CashPowerTracker.Models;
using Microsoft.AspNetCore.Identity;

namespace CashPowerTracker.Data
{
    // Creates the tables on first run inside the existing database and adds demo data.
    public static class DbInitializer
    {
        public const string DemoEmail = "demo@cashpower.rw";
        public const string DemoPassword = "Demo123!";

        public static void Initialize(AppDbContext db, ILogger logger)
        {
            // EnsureCreated adds our tables only if the database has no tables yet.
            // It never drops or replaces the database.
            db.Database.EnsureCreated();

            // Check that our three tables are really there.
            try
            {
                db.Users.Any();
                db.TokenPurchases.Any();
                db.MeterReadings.Any();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "CashPowerTrackerDB already contains other tables, so the app tables " +
                    "(Users, TokenPurchases, MeterReadings) were not created. Use an empty database.");
                throw;
            }

            AddDemoData(db);
        }

        // Adds a demo account with sample records (only once).
        private static void AddDemoData(AppDbContext db)
        {
            if (db.Users.Any(u => u.Email == DemoEmail)) return;

            var demo = new User { FullName = "Demo User", Email = DemoEmail, ReminderThresholdDays = 3 };
            demo.PasswordHash = new PasswordHasher<User>().HashPassword(demo, DemoPassword);
            db.Users.Add(demo);
            db.SaveChanges();

            // Dates are relative to today so the dashboard always has recent data.
            DateTime today = DateTime.Today;
            db.TokenPurchases.AddRange(
                new TokenPurchase { UserId = demo.Id, PurchaseDate = today.AddDays(-40), AmountPaid = 5000, UnitsReceived = 25 },
                new TokenPurchase { UserId = demo.Id, PurchaseDate = today.AddDays(-20), AmountPaid = 10000, UnitsReceived = 50 },
                new TokenPurchase { UserId = demo.Id, PurchaseDate = today.AddDays(-5), AmountPaid = 4000, UnitsReceived = 20 });
            db.MeterReadings.AddRange(
                new MeterReading { UserId = demo.Id, ReadingDate = today.AddDays(-30), RemainingUnits = 40 },
                new MeterReading { UserId = demo.Id, ReadingDate = today.AddDays(-20), RemainingUnits = 70 },
                new MeterReading { UserId = demo.Id, ReadingDate = today.AddDays(-10), RemainingUnits = 40 },
                new MeterReading { UserId = demo.Id, ReadingDate = today.AddDays(-2), RemainingUnits = 36 });
            db.SaveChanges();
        }
    }
}
