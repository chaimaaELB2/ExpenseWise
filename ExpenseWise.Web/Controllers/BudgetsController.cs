using ExpenseWise.Application.Interfaces;
using ExpenseWise.Domain.Entities;
using ExpenseWise.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ExpenseWise.Web.Controllers;

[Authorize]
public class BudgetsController : Controller
{
    private readonly IBudgetService _budgetService;
    private readonly IAppDbContext _context;

    public BudgetsController(IBudgetService budgetService, IAppDbContext context)
    {
        _budgetService = budgetService;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var budgets = await _budgetService.GetBudgetsAsync(UserId());
        return View(budgets);
    }

    public async Task<IActionResult> Suivi()
    {
        var status = await _budgetService.GetBudgetStatusAsync(UserId());
        return View(status);
    }

    public async Task<IActionResult> Create()
    {
        await LoadSelections();
        return View(new Budget { StartDate = DateTime.Today, Period = BudgetPeriod.Monthly, Active = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Budget model)
    {
        ModelState.Remove(nameof(Budget.UserId));
        if (!ModelState.IsValid)
        {
            await LoadSelections();
            return View(model);
        }
        await _budgetService.CreateAsync(model, UserId());
        TempData["Success"] = "Budget créé.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var budget = await _budgetService.GetByIdAsync(id, UserId());
        if (budget == null) return NotFound();
        await LoadSelections();
        return View(budget);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, Budget model)
    {
        if (id != model.Id) return BadRequest();
        ModelState.Remove(nameof(Budget.UserId));
        if (!ModelState.IsValid)
        {
            await LoadSelections();
            return View(model);
        }
        await _budgetService.UpdateAsync(model, UserId());
        TempData["Success"] = "Budget mis à jour.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var budget = await _budgetService.GetByIdAsync(id, UserId());
        if (budget == null) return NotFound();
        return View(budget);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        await _budgetService.DeleteAsync(id, UserId());
        TempData["Success"] = "Budget supprimé.";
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
