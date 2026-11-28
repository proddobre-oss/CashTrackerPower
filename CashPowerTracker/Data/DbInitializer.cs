using Microsoft.EntityFrameworkCore;

namespace CashPowerTracker.Data
{
    // Creates the tables on first run inside the existing database.
    public static class DbInitializer
    {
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
        }
    }
}
