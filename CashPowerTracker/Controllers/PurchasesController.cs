using System.Security.Claims;
using CashPowerTracker.Data;
using CashPowerTracker.Models;
using CashPowerTracker.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CashPowerTracker.Controllers
{
    // Create, list, edit and delete token purchases of the signed-in user.
    [Authorize]
    public class PurchasesController : Controller
    {
        private readonly AppDbContext _db;

        public PurchasesController(AppDbContext db)
        {
            _db = db;
        }

        // Id of the signed-in user (saved in the sign-in cookie).
        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET: /Purchases?sort=amount_desc&page=2 (newest first, 10 per page by default)
        public async Task<IActionResult> Index(string? sort, int page = 1)
        {
            var query = _db.TokenPurchases.Where(p => p.UserId == CurrentUserId);
            var paging = ListPage.Create(sort, page, await query.CountAsync(),
                new[] { "date_desc", "date_asc", "amount_desc", "amount_asc", "units_desc", "units_asc" });

            query = paging.Sort switch
            {
                "date_asc" => query.OrderBy(p => p.PurchaseDate).ThenBy(p => p.Id),
                "amount_desc" => query.OrderByDescending(p => p.AmountPaid).ThenByDescending(p => p.PurchaseDate),
                "amount_asc" => query.OrderBy(p => p.AmountPaid).ThenByDescending(p => p.PurchaseDate),
                "units_desc" => query.OrderByDescending(p => p.UnitsReceived).ThenByDescending(p => p.PurchaseDate),
                "units_asc" => query.OrderBy(p => p.UnitsReceived).ThenByDescending(p => p.PurchaseDate),
                _ => query.OrderByDescending(p => p.PurchaseDate).ThenByDescending(p => p.Id)
            };

            var purchases = await query
                .Skip((paging.Page - 1) * ListPage.PageSize)
                .Take(ListPage.PageSize)
                .ToListAsync();
            ViewData["Paging"] = paging;
            return View(purchases);
        }

        // GET: /Purchases/Create
        public IActionResult Create() => View(new TokenPurchase());

        // POST: /Purchases/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PurchaseDate,AmountPaid,UnitsReceived")] TokenPurchase purchase)
        {
            if (!ModelState.IsValid) return View(purchase);

            purchase.UserId = CurrentUserId;
            _db.TokenPurchases.Add(purchase);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Purchase saved.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Purchases/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var purchase = await FindOwn(id);
            if (purchase == null) return NotFound();
            return View(purchase);
        }

        // POST: /Purchases/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PurchaseDate,AmountPaid,UnitsReceived")] TokenPurchase input)
        {
            var purchase = await FindOwn(id);
            if (purchase == null) return NotFound();
            if (!ModelState.IsValid)
            {
                input.Id = id;
                return View(input);
            }

            // Copy only the editable fields onto the saved record.
            purchase.PurchaseDate = input.PurchaseDate;
            purchase.AmountPaid = input.AmountPaid;
            purchase.UnitsReceived = input.UnitsReceived;
            await _db.SaveChangesAsync();
            TempData["Success"] = "Purchase updated.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Purchases/Delete/5 (asks for confirmation)
        public async Task<IActionResult> Delete(int id)
        {
            var purchase = await FindOwn(id);
            if (purchase == null) return NotFound();
            return View(purchase);
        }

        // POST: /Purchases/Delete/5 (after the user confirms)
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var purchase = await FindOwn(id);
            if (purchase == null) return NotFound();
            _db.TokenPurchases.Remove(purchase);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Purchase deleted.";
            return RedirectToAction(nameof(Index));
        }

        // Finds a purchase only if it belongs to the signed-in user.
        private Task<TokenPurchase?> FindOwn(int id) =>
            _db.TokenPurchases.FirstOrDefaultAsync(p => p.Id == id && p.UserId == CurrentUserId);
    }
}
