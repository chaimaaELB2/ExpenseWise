using ExpenseWise.Application.Interfaces;
using ExpenseWise.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseWise.Web.Controllers;

[Authorize]
public class WalletsController : Controller
{
    private readonly IWalletService _walletService;

    public WalletsController(IWalletService walletService)
    {
        _walletService = walletService;
    }

    public async Task<IActionResult> Index()
    {
        var wallets = await _walletService.GetWalletsAsync(UserId());
        return View(wallets);
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var wallet = await _walletService.GetByIdAsync(id, UserId());
        if (wallet == null) return NotFound();
        ViewBag.CurrentBalance = await _walletService.GetCurrentBalanceAsync(id, UserId());
        return View(wallet);
    }

    public IActionResult Create() => View(new Wallet());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Wallet model)
    {
        ModelState.Remove(nameof(Wallet.UserId));
        if (!ModelState.IsValid) return View(model);
        await _walletService.CreateAsync(model, UserId());
        TempData["Success"] = "Portefeuille créé avec succès.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var wallet = await _walletService.GetByIdAsync(id, UserId());
        if (wallet == null) return NotFound();
        return View(wallet);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, Wallet model)
    {
        ModelState.Remove(nameof(Wallet.UserId));
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);
        await _walletService.UpdateAsync(model, UserId());
        TempData["Success"] = "Portefeuille mis à jour.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var wallet = await _walletService.GetByIdAsync(id, UserId());
        if (wallet == null) return NotFound();
        return View(wallet);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        await _walletService.DeleteAsync(id, UserId());
        TempData["Success"] = "Portefeuille supprimé.";
        return RedirectToAction(nameof(Index));
    }

    private string UserId() => User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
}
