using System.Globalization;
using CashPowerTracker.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

// Use one number/date format so "12.50" is always read the same way.
CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("en-US");

var builder = WebApplication.CreateBuilder(args);

// MVC (controllers + Razor views).
builder.Services.AddControllersWithViews(options =>
{
    // Clear message when a required box (such as a date) is left empty.
    options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(_ => "This field is required.");
});

// Database: SQL Server Express through Entity Framework Core.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Time the app started. Sign-ins from before this time are no longer accepted.
DateTimeOffset appStartedAt = DateTimeOffset.UtcNow;

// Sign-in with a cookie.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";

        // Sign the user out when the app was restarted after they signed in,
        // so reopening the app always starts on the public home page.
        options.Events.OnValidatePrincipal = async context =>
        {
            if (context.Properties.IssuedUtc == null || context.Properties.IssuedUtc < appStartedAt)
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    });

var app = builder.Build();

// Create the tables on first run.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbInitializer.Initialize(db, app.Logger);
}

if (!app.Environment.IsDevelopment())
{
    // Show a friendly error page instead of crashing.
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/Home/StatusCode/{0}");

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// Default route: /Controller/Action/Id (Home/Index when empty).
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
