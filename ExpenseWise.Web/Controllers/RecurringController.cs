using ExpenseWise.Application.Interfaces;
using ExpenseWise.Domain.Entities;
using ExpenseWise.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ExpenseWise.Web.Controllers;

[Authorize]
public class RecurringController : Controller
{
    private readonly IRecurringService _recurringService;
    private readonly IAppDbContext _context;

    public RecurringController(IRecurringService recurringService, IAppDbContext context)
    {
        _recurringService = recurringService;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var items = await _recurringService.GetAllAsync(UserId());
        return View(items);
    }

    public async Task<IActionResult> Create()
    {
        await LoadSelections();
        return View(new RecurringTransaction { Type = TransactionType.Expense, Interval = 1, Frequency = RecurrenceFrequency.Monthly, Active = true, StartDate = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RecurringTransaction model)
    {
        ModelState.Remove(nameof(RecurringTransaction.UserId));
        if (!ModelState.IsValid)
        {
            await LoadSelections();
            return View(model);
        }
        await _recurringService.CreateAsync(model, UserId());
        TempData["Success"] = "Récurrence créée.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var item = await _recurringService.GetByIdAsync(id, UserId());
        if (item == null) return NotFound();
        await LoadSelections();
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, RecurringTransaction model)
    {
        if (id != model.Id) return BadRequest();
        ModelState.Remove(nameof(RecurringTransaction.UserId));
        if (!ModelState.IsValid)
        {
            await LoadSelections();
            return View(model);
        }
        await _recurringService.UpdateAsync(model, UserId());
        TempData["Success"] = "Récurrence mise à jour.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var item = await _recurringService.GetByIdAsync(id, UserId());
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        await _recurringService.DeleteAsync(id, UserId());
        TempData["Success"] = "Récurrence supprimée.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadSelections()
    {
        var userId = UserId();
        ViewBag.Wallets = await _context.Wallets.Where(w => w.UserId == userId)
            .Select(w => new SelectListItem { Value = w.Id.ToString(), Text = w.Name })
            .ToListAsync();
        ViewBag.Categories = await _context.Categories.Where(c => c.UserId == userId)
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
            .ToListAsync();
    }

    private string UserId() => User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
}
