# Cash Power Tracker

ASP.NET Core MVC (.NET 10) web app for tracking prepaid electricity ("cash power") at home.
Users type in token purchases and meter readings; the app calculates daily use, predicts the run-out date and shows a reminder.

## How to run (Visual Studio on Windows)
1. Install Visual Studio 2022 (17.14+) or 2026 with the **ASP.NET and web development** workload and the .NET 10 SDK.
2. Make sure SQL Server Express is running and the empty database `CashPowerTrackerDB` exists on `localhost\SQLEXPRESS`.
3. Open `CashPowerTracker.sln` and press **F5**.
4. On first run the app creates the tables `Users`, `TokenPurchases`, `MeterReadings` inside `CashPowerTrackerDB` (EF Core `EnsureCreated`) and adds the demo account. The database is never dropped or replaced.
   If the database already contains other tables, the app stops and writes this error in the Output window:
   "CashPowerTrackerDB already contains other tables ...".

Connection string (`CashPowerTracker/appsettings.json`):
`Server=localhost\SQLEXPRESS;Database=CashPowerTrackerDB;Trusted_Connection=True;TrustServerCertificate=True`

## Demo login
- Email: `demo@cashpower.rw`
- Password: `Demo123!`

## Folders
| Folder | Contents |
|---|---|
| `Controllers/` | MVC controllers (request handling) |
| `Models/` | Database entities and validation rules |
| `Models/ViewModels/` | Form and page data (register, login, dashboard, settings, summary) |
| `Views/` | Razor pages, one folder per controller; `Shared/_Layout.cshtml` holds the menu |
| `Data/` | `AppDbContext` (EF Core) and `DbInitializer` (create tables, demo data) |
| `Services/` | `UsageCalculator` (daily use, run-out date, days left, reminder) |
| `wwwroot/` | Bootstrap, jQuery validation, CSS |

## Models
| Model | Fields |
|---|---|
| `User` | Id, FullName, Email (unique), PasswordHash, ReminderThresholdDays (default 3) |
| `TokenPurchase` | Id, UserId (FK to Users), PurchaseDate, AmountPaid (RWF, decimal(10,2)), UnitsReceived (kWh, decimal(10,2)) |
| `MeterReading` | Id, UserId (FK to Users), ReadingDate (unique per user), RemainingUnits (kWh, decimal(10,2)) |

## Controller actions
| Controller | Actions |
|---|---|
| `HomeController` | `Index` (dashboard + reminder), `Error`, `StatusCodePage` |
| `AccountController` | `Register` (GET/POST), `Login` (GET/POST), `Logout` (POST) |
| `PurchasesController` | `Index`, `Create`, `Edit`, `Delete` (GET confirm / POST delete) |
| `ReadingsController` | `Index`, `Create` (shows reminder after saving), `Edit`, `Delete` (GET confirm / POST delete) |
| `SettingsController` | `Index` (GET/POST reminder threshold) |
| `SummaryController` | `Index(month, year)` monthly summary |

All controllers except Home and Account require sign-in, and every query is filtered by the signed-in user's Id.

## Calculations
- Units used between two readings = earlier reading + units bought after the earlier date up to the later date - later reading
- Average daily use = total units used / days between first and latest reading (needs 2 readings)
- Days units last = latest reading / average; run-out date = latest reading date + days units last
- Days left = run-out date - today; reminder when days left <= threshold
- Monthly units used: each period between two readings is counted in the month of the later reading

## Design credit
The page layout (navigation bar, dashboard cards, centred sign-in form) is based on the
[Bootstrap Examples](https://getbootstrap.com/docs/5.3/examples/) (Dashboard, Headers, Sign-in),
using the Bootstrap 5 files already in `wwwroot/lib`. Bootstrap and its examples are © The Bootstrap Authors,
released under the [MIT License](https://github.com/twbs/bootstrap/blob/main/LICENSE).
