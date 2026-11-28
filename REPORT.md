# Cash Power Tracker – Project Report

## 1. Problem
Many households pay for electricity in advance by buying "cash power" tokens. The meter shows how many kWh units are left, but it does not tell the user how fast the units are being used or when they will finish. As a result, units often run out without warning, sometimes at night or when the user cannot buy a new token immediately. People do not keep a record of what they buy and how much they use, so they cannot plan.

## 2. Objectives
The aim of the project is a small web application that helps people who pay for prepaid electricity at home to track their use and know when to buy more. The specific objectives are:

1. Let a user register, sign in and sign out securely, with hashed passwords.
2. Record token purchases (date, amount paid in RWF, units received in kWh) – FR-1.
3. Record meter readings (date, remaining units) – FR-2.
4. Calculate units used between readings and the average daily use – FR-3.
5. Predict how many days the units will last, the run-out date and the days left – FR-4.
6. Remind the user when the days left are at or below a threshold chosen in Settings – FR-5, FR-6.
7. Show a monthly summary of money spent, units bought, units used and average price per unit – FR-7.
8. Let users edit and delete their records, with validation and clear messages – FR-8.

The user types in all data. The app does not buy tokens and does not connect to the meter or the electricity company.

## 3. Technology
- C#, ASP.NET Core MVC (.NET 10) with Razor views and the default Bootstrap layout
- SQL Server Express, accessed only through Entity Framework Core (LINQ queries, so user input is never joined into SQL text)
- Cookie authentication; passwords hashed with ASP.NET Core `PasswordHasher`
- Visual Studio solution `CashPowerTracker.sln`

The code follows the Model-View-Controller pattern: `Models` hold the data and validation rules, `Views` display pages, and `Controllers` handle requests. Calculations are kept in one class, `Services/UsageCalculator.cs`, so the same logic is used by the dashboard, the reminder and the monthly summary.

## 4. Database design
The database `CashPowerTrackerDB` already exists on `localhost\SQLEXPRESS`. On first run the app calls `EnsureCreated`, which creates the three tables only if the database has no tables yet. It never drops or replaces the database. If other tables already exist, the app logs a clear error and stops.

### Tables
**Users**
| Column | Type | Rule |
|---|---|---|
| Id | int | Primary key, identity |
| FullName | nvarchar(100) | Required |
| Email | nvarchar(150) | Required, unique index |
| PasswordHash | nvarchar(max) | Required (hash only) |
| ReminderThresholdDays | int | Default 3, range 1–60 |

**TokenPurchases**
| Column | Type | Rule |
|---|---|---|
| Id | int | Primary key |
| UserId | int | Foreign key to Users.Id |
| PurchaseDate | date | Required, not in the future |
| AmountPaid | decimal(10,2) | RWF, 0.01 – 99,999,999.99 |
| UnitsReceived | decimal(10,2) | kWh, 0.01 – 99,999,999.99 |

**MeterReadings**
| Column | Type | Rule |
|---|---|---|
| Id | int | Primary key |
| UserId | int | Foreign key to Users.Id |
| ReadingDate | date | Required, not in the future, unique together with UserId |
| RemainingUnits | decimal(10,2) | kWh, 0 – 99,999,999.99 |

### Relationships
One user has many token purchases and many meter readings (one-to-many). Deleting a user deletes their records (cascade). The unique index on (UserId, ReadingDate) enforces "one reading per user per date". Every query in the controllers is filtered by the signed-in user's Id, so users can only see and change their own records; asking for another user's record returns "Not found".

## 5. Application features

### 5.1 Layout and navigation
All pages use one shared layout (`Views/Shared/_Layout.cshtml`) with a Bootstrap menu: Dashboard, Purchases, Meter readings, Monthly summary, Settings and Sign out. Success, error and reminder messages are shown at the top of the page.

### 5.2 Accounts
Users register with full name, email and password (minimum 6 characters, confirmed). Emails are stored in lower case and must be unique. Sign-in checks the password against the stored hash. Wrong details show "Wrong email or password."

### 5.3 Purchases and meter readings (FR-1, FR-2, FR-8)
Each list is shown in a striped table with dates (e.g. "07 Nov 2026"), numbers with two decimals, and Edit / Delete buttons. Create and Edit share one form; the Edit form loads the saved record. Delete first shows a confirmation page ("Are you sure…?") and only deletes after the user clicks "Yes, delete". The reading date defaults to today.

### 5.4 Validation and error handling
Validation runs in the browser (jQuery validation) and again on the server (data annotations):
- Empty fields: "Amount paid is required.", "This field is required."
- Negative or zero values: range messages, e.g. "Amount paid must be between 0.01 and 99,999,999.99 RWF."
- Non-numeric values: "The value 'abc' is not valid for Units received (kWh)."
- Future dates: custom `NotFutureDate` attribute – "Reading date cannot be in the future."
- Duplicate email: "This email is already registered."
- Duplicate reading date: "You already have a reading on this date."

Unknown pages or records show a friendly "not found" page, and unexpected errors show a friendly error page instead of crashing.

### 5.5 Dashboard and reminder (FR-3 to FR-6)
The dashboard shows the app name and the text: "Prepaid electricity runs out without warning. This app helps people who pay for it at home track their use and know when to buy more." For signed-in users it shows average daily use, latest units, days units will last, run-out date, days left and the threshold.

Formulas (in `UsageCalculator`):
- Units used between two readings = earlier reading + units bought after the earlier date up to the later date − later reading
- Average daily use = total units used ÷ number of days between the first and latest reading. With fewer than 2 readings the app says "At least 2 meter readings are needed…".
- Days units last = latest reading ÷ average
- Run-out date = latest reading date + days units last
- Days left = run-out date − today

A reminder is shown when days left ≤ threshold, both on the dashboard (when the app is opened, including right after sign-in) and right after a new reading is saved. The threshold is set on the Settings page (1–60 days, default 3).

### 5.6 Monthly summary (FR-7)
The user chooses a month and year. The page shows money spent, units bought, units used and average price per unit (money ÷ units bought), all with two decimals. Units used between two readings are counted in the month of the later reading. The data is read fresh from the database on every request, so results change immediately after a record is edited or deleted.

### 5.7 Demo data
On first run the app adds the account demo@cashpower.rw (password Demo123!) with 3 purchases and 4 readings dated relative to the current day.

## 6. Testing
Testing was done on a Linux machine with SQL Server 2022 (Docker) in place of SQL Server Express, using the same code and an overridden connection string. Pages were tested through HTTP requests (forms with anti-forgery tokens) and the calculation class was tested directly.

| # | Test | Input | Expected | Result |
|---|---|---|---|---|
| 1 | Register | new name/email/password | Account created, signed in | Pass |
| 2 | Duplicate email | same email in other case | "already registered" | Pass |
| 3 | Wrong password | wrong password | "Wrong email or password." | Pass |
| 4 | Password stored hashed | check Users table | Hash, not plain text | Pass |
| 5 | Sign out | click Sign out | Back to sign-in page | Pass |
| 6 | Pages need sign-in | open /Readings signed out | Redirect to sign-in | Pass |
| 7 | Add purchase | 01 Nov, 5000, 40.5 | Saved, shown in table | Pass |
| 8 | Empty purchase | all blank | Required messages | Pass |
| 9 | Invalid purchase | future date, −5, "abc" | Three error messages | Pass |
| 10 | Edit purchase | form loads saved values; change amount | Updated | Pass |
| 11 | Delete purchase | confirm page, then delete | Removed | Pass |
| 12 | Reading date default | open Add reading | Today's date | Pass |
| 13 | Duplicate reading date | second reading on 02 Nov | "already have a reading" | Pass |
| 14 | Invalid reading | future date, −1 | Error messages | Pass |
| 15 | Other user's record | user B opens user A's edit page | Not found | Pass |
| 16 | Fewer than 2 readings | one reading | "At least 2 readings…" | Pass |
| 17 | Spec example | 40 on 2 Nov, 20 on 7 Nov, no purchases | Average 4.00, run-out 12 Nov | Pass |
| 18 | Reminder date | same data, today = 8 Nov / 9 Nov | No reminder / reminder | Pass |
| 19 | Reminder after new reading | save reading | Reminder message shown | Pass |
| 20 | Settings validation | 0, then 5 | Error, then saved | Pass |
| 21 | Monthly summary | Nov 2026 with purchases | Correct totals, two decimals | Pass |
| 22 | Summary after edit/delete | edit then delete a purchase | Totals change | Pass |
| 23 | Summary speed | — | Under 2 seconds (measured about 0.03 s) | Pass |
| 24 | Invalid month | month=13 | Friendly error, current month | Pass |
| 25 | Data after restart | restart the app | Records still there | Pass |
| 26 | Database with other tables | start with non-empty database | Clear error logged | Pass |

**Not tested:** running on Windows with Visual Studio and SQL Server Express with Windows authentication (the connection string in `appsettings.json` is the required one, but it could not be reached from the test machine); manual click-through in a browser; automated unit test project (none was included to keep the project small).

## 7. Conclusion
The application meets the stated functional requirements FR-1 to FR-8: users can record purchases and readings, see their daily use and run-out date, receive a reminder before units finish and view monthly totals. The code is organised into Models, Views, Controllers, Data and Services with short comments so that it is easy to explain and extend.
