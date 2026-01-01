using ExpenseWise.Application.Common;
using ExpenseWise.Application.DTOs;
using ExpenseWise.Application.Interfaces;
using ExpenseWise.Domain.Entities;
using ExpenseWise.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ExpenseWise.Web.Controllers;

[Authorize]
public class TransactionsController : Controller
{
    private readonly ITransactionService _transactionService;
    private readonly IAppDbContext _context;

    public TransactionsController(ITransactionService transactionService, IAppDbContext context)
    {
        _transactionService = transactionService;
        _context = context;
    }

    public async Task<IActionResult> Index([FromQuery] TransactionFilter filter)
    {
        filter.Page = filter.Page <= 0 ? 1 : filter.Page;
        var transactions = await _transactionService.GetTransactionsAsync(UserId(), filter);
        await LoadSelections();
        ViewBag.Filter = filter;
        return View(transactions);
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var tx = await _transactionService.GetByIdAsync(id, UserId());
        if (tx == null) return NotFound();
        return View(tx);
    }

    public async Task<IActionResult> Create()
    {
        await LoadSelections();
        return View(new Transaction { Date = DateTime.Today, Type = TransactionType.Expense });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Transaction model, Guid[] tagIds)
    {
        ModelState.Remove(nameof(Transaction.UserId));
        if (!ModelState.IsValid)
        {
            await LoadSelections();
            return View(model);
        }
        await _transactionService.CreateAsync(model, tagIds, UserId());
        TempData["Success"] = "Transaction créée avec succès.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var tx = await _transactionService.GetByIdAsync(id, UserId());
        if (tx == null) return NotFound();
        await LoadSelections();
        ViewBag.SelectedTags = tx.TransactionTags.Select(tt => tt.TagId).ToArray();
        return View(tx);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, Transaction model, Guid[] tagIds)
    {
        if (id != model.Id) return BadRequest();
        ModelState.Remove(nameof(Transaction.UserId));
        if (!ModelState.IsValid)
        {
            await LoadSelections();
            ViewBag.SelectedTags = tagIds;
            return View(model);
        }
        await _transactionService.UpdateAsync(model, tagIds, UserId());
        TempData["Success"] = "Transaction mise à jour.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var tx = await _transactionService.GetByIdAsync(id, UserId());
        if (tx == null) return NotFound();
        return View(tx);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        await _transactionService.DeleteAsync(id, UserId());
        TempData["Success"] = "Transaction supprimée.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadSelections()
    {
        var userId = UserId();
        var wallets = await _context.Wallets.Where(w => w.UserId == userId).ToListAsync();
        if (!wallets.Any())
        {
            var defaultWallet = new Wallet
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Name = "Perso",
                Currency = "MAD",
                InitialBalance = 0,
                CreatedAt = DateTime.UtcNow
            };
            _context.Wallets.Add(defaultWallet);
            await _context.SaveChangesAsync();
            wallets.Add(defaultWallet);
        }

        ViewBag.Wallets = wallets
            .Select(w => new SelectListItem { Value = w.Id.ToString(), Text = w.Name })
            .ToList();
        ViewBag.Categories = await _context.Categories.Where(c => c.UserId == userId)
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
            .ToListAsync();
        ViewBag.Tags = await _context.Tags.Where(t => t.UserId == userId)
            .Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Name })
            .ToListAsync();
    }

    private string UserId() => User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
}
