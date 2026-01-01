using ExpenseWise.Application.Interfaces;
using ExpenseWise.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ExpenseWise.Web.Controllers;

[Authorize]
public class TransfersController : Controller
{
    private readonly ITransferService _transferService;
    private readonly IAppDbContext _context;

    public TransfersController(ITransferService transferService, IAppDbContext context)
    {
        _transferService = transferService;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var transfers = await _transferService.GetTransfersAsync(UserId());
        return View(transfers);
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var transfer = await _transferService.GetByIdAsync(id, UserId());
        if (transfer == null) return NotFound();
        return View(transfer);
    }

    public async Task<IActionResult> Create()
    {
        await LoadWallets();
        return View(new Transfer { Date = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Guid sourceWalletId, Guid destinationWalletId, decimal amount, DateTime date, string? notes)
    {
        if (sourceWalletId == Guid.Empty || destinationWalletId == Guid.Empty || amount <= 0)
        {
            ModelState.AddModelError(string.Empty, "Veuillez renseigner tous les champs.");
        }
        if (!ModelState.IsValid)
        {
            await LoadWallets();
            ViewBag.SourceWalletId = sourceWalletId;
            ViewBag.DestinationWalletId = destinationWalletId;
            ViewBag.Amount = amount;
            ViewBag.Date = date;
            ViewBag.Notes = notes;
            return View(new Transfer { Date = date, Amount = amount, SourceWalletId = sourceWalletId, DestinationWalletId = destinationWalletId, Notes = notes });
        }
        await _transferService.CreateTransferAsync(sourceWalletId, destinationWalletId, amount, date, notes, UserId());
        TempData["Success"] = "Transfert enregistré.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var transfer = await _transferService.GetByIdAsync(id, UserId());
        if (transfer == null) return NotFound();
        return View(transfer);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        await _transferService.DeleteAsync(id, UserId());
        TempData["Success"] = "Transfert supprimé.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadWallets()
    {
        var userId = UserId();
        ViewBag.Wallets = await _context.Wallets.Where(w => w.UserId == userId)
            .Select(w => new SelectListItem { Value = w.Id.ToString(), Text = w.Name })
            .ToListAsync();
    }

    private string UserId() => User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
}
