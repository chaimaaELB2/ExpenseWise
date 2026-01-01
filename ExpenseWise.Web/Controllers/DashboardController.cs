using ExpenseWise.Application.Interfaces;
using ExpenseWise.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseWise.Web.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly IRecurringService _recurringService;
    private readonly IWalletService _walletService;
    private readonly IAppDbContext _context;

    public DashboardController(IRecurringService recurringService, IWalletService walletService, IAppDbContext context)
    {
        _recurringService = recurringService;
        _walletService = walletService;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        await _recurringService.GenerateMissingAsync(UserId(), DateTime.Today);

        var wallets = await _walletService.GetWalletsAsync(UserId());
        var totalBalance = wallets.Sum(w => w.CurrentBalance);
        var startMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var endMonth = startMonth.AddMonths(1).AddDays(-1);

        var expensesMonth = await _context.Transactions.Where(t => t.UserId == UserId() && t.Type == TransactionType.Expense && t.Date >= startMonth && t.Date <= endMonth)
            .SumAsync(t => (decimal?)t.Amount) ?? 0m;
        var incomeMonth = await _context.Transactions.Where(t => t.UserId == UserId() && (t.Type == TransactionType.Income || t.Type == TransactionType.TransferIn) && t.Date >= startMonth && t.Date <= endMonth)
            .SumAsync(t => (decimal?)t.Amount) ?? 0m;

        var lastTransactions = await _context.Transactions.Where(t => t.UserId == UserId())
            .OrderByDescending(t => t.Date).Take(5).Include(t => t.Category).Include(t => t.Wallet).ToListAsync();

        ViewBag.TotalBalance = totalBalance;
        ViewBag.ExpensesMonth = expensesMonth;
        ViewBag.IncomeMonth = incomeMonth;
        ViewBag.Wallets = wallets;
        ViewBag.LastTransactions = lastTransactions;
        return View();
    }

    private string UserId() => User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
}
