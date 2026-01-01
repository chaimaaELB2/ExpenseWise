using ExpenseWise.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ExpenseWise.Web.Controllers;

[Authorize]
public class ImportExportController : Controller
{
    private readonly ICsvService _csvService;
    private readonly IAppDbContext _context;

    public ImportExportController(ICsvService csvService, IAppDbContext context)
    {
        _csvService = csvService;
        _context = context;
    }

    public IActionResult Index() => RedirectToAction(nameof(ExportCsv));

    public async Task<IActionResult> ExportCsv()
    {
        var bytes = await _csvService.ExportTransactionsAsync(UserId());
        return File(bytes, "text/csv", "transactions.csv");
    }

    public async Task<IActionResult> ImportCsv()
    {
        await LoadWallets();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ImportCsv(Guid walletId, IFormFile fichier)
    {
        if (walletId == Guid.Empty || fichier == null)
        {
            ModelState.AddModelError(string.Empty, "Veuillez sélectionner un portefeuille et un fichier.");
            await LoadWallets();
            return View();
        }

        using var stream = fichier.OpenReadStream();
        var transactions = await _csvService.ParseTransactionsAsync(stream, UserId(), walletId);
        foreach (var tx in transactions)
        {
            _context.Transactions.Add(tx);
        }
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Import terminé ({transactions.Count} transactions).";
        return RedirectToAction(nameof(ImportCsv));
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
