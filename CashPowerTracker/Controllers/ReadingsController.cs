using System.Security.Claims;
using CashPowerTracker.Data;
using CashPowerTracker.Models;
using CashPowerTracker.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CashPowerTracker.Controllers
{
    // Create, list, edit and delete meter readings of the signed-in user.
    [Authorize]
    public class ReadingsController : Controller
    {
        private readonly AppDbContext _db;

        public ReadingsController(AppDbContext db)
        {
            _db = db;
        }

        // Id of the signed-in user (saved in the sign-in cookie).
        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET: /Readings
        public async Task<IActionResult> Index()
        {
            var readings = await _db.MeterReadings
                .Where(r => r.UserId == CurrentUserId)
                .OrderByDescending(r => r.ReadingDate)
                .ToListAsync();
            return View(readings);
        }

        // GET: /Readings/Create (date is today by default)
        public IActionResult Create() => View(new MeterReading { ReadingDate = DateTime.Today });

        // POST: /Readings/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ReadingDate,RemainingUnits")] MeterReading reading)
        {
            await CheckDuplicateDate(reading.ReadingDate, 0);
            if (!ModelState.IsValid) return View(reading);

            reading.UserId = CurrentUserId;
            _db.MeterReadings.Add(reading);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Meter reading saved.";

            // Show the reminder after each new reading if units are running low.
            var user = await _db.Users.FindAsync(CurrentUserId);
            var usage = await UsageCalculator.ForUserAsync(_db, CurrentUserId);
            TempData["Reminder"] = UsageCalculator.GetReminder(usage, user!.ReminderThresholdDays);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Readings/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var reading = await FindOwn(id);
            if (reading == null) return NotFound();
            return View(reading);
        }

        // POST: /Readings/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ReadingDate,RemainingUnits")] MeterReading input)
        {
            var reading = await FindOwn(id);
            if (reading == null) return NotFound();
            await CheckDuplicateDate(input.ReadingDate, id);
            if (!ModelState.IsValid)
            {
                input.Id = id;
                return View(input);
            }

            // Copy only the editable fields onto the saved record.
            reading.ReadingDate = input.ReadingDate;
            reading.RemainingUnits = input.RemainingUnits;
            await _db.SaveChangesAsync();
            TempData["Success"] = "Meter reading updated.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Readings/Delete/5 (asks for confirmation)
        public async Task<IActionResult> Delete(int id)
        {
            var reading = await FindOwn(id);
            if (reading == null) return NotFound();
            return View(reading);
        }

        // POST: /Readings/Delete/5 (after the user confirms)
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reading = await FindOwn(id);
            if (reading == null) return NotFound();
            _db.MeterReadings.Remove(reading);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Meter reading deleted.";
            return RedirectToAction(nameof(Index));
        }

        // Finds a reading only if it belongs to the signed-in user.
        private Task<MeterReading?> FindOwn(int id) =>
            _db.MeterReadings.FirstOrDefaultAsync(r => r.Id == id && r.UserId == CurrentUserId);

        // Adds an error if the user already has a reading on this date (ignoring the record being edited).
        private async Task CheckDuplicateDate(DateTime date, int currentId)
        {
            bool exists = await _db.MeterReadings.AnyAsync(r =>
                r.UserId == CurrentUserId && r.ReadingDate == date.Date && r.Id != currentId);
            if (exists)
            {
                ModelState.AddModelError(nameof(MeterReading.ReadingDate), "You already have a reading on this date.");
            }
        }
    }
}
