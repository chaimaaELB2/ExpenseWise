using ExpenseWise.Application.DTOs;
using ExpenseWise.Application.Interfaces;
using ExpenseWise.Domain.Entities;
using ExpenseWise.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ExpenseWise.Application.Services;

public class BudgetService : IBudgetService
{
    private readonly IAppDbContext _context;

    public BudgetService(IAppDbContext context)
    {
        _context = context;
    }

    public Task<IEnumerable<Budget>> GetBudgetsAsync(string userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_context.Budgets
            .Include(b => b.Wallet)
            .Include(b => b.Category)
            .Where(b => b.UserId == userId)
            .AsEnumerable());
    }

    public Task<Budget?> GetByIdAsync(Guid id, string userId, CancellationToken cancellationToken = default)
    {
        return _context.Budgets
            .Include(b => b.Wallet)
            .Include(b => b.Category)
            .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId, cancellationToken);
    }

    public async Task<Budget> CreateAsync(Budget budget, string userId, CancellationToken cancellationToken = default)
    {
        budget.Id = Guid.NewGuid();
        budget.UserId = userId;
        _context.Budgets.Add(budget);
        await _context.SaveChangesAsync(cancellationToken);
        return budget;
    }

    public async Task UpdateAsync(Budget budget, string userId, CancellationToken cancellationToken = default)
    {
        var existing = await GetByIdAsync(budget.Id, userId, cancellationToken) ?? throw new InvalidOperationException("Budget introuvable.");
        existing.WalletId = budget.WalletId;
        existing.CategoryId = budget.CategoryId;
        existing.Period = budget.Period;
        existing.LimitAmount = budget.LimitAmount;
        existing.StartDate = budget.StartDate;
        existing.Active = budget.Active;
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, string userId, CancellationToken cancellationToken = default)
    {
        var existing = await GetByIdAsync(id, userId, cancellationToken) ?? throw new InvalidOperationException("Budget introuvable.");
        _context.Budgets.Remove(existing);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IEnumerable<BudgetStatusDto>> GetBudgetStatusAsync(string userId, CancellationToken cancellationToken = default)
    {
        var budgets = await _context.Budgets
            .Include(b => b.Wallet)
            .Include(b => b.Category)
            .Where(b => b.UserId == userId && b.Active)
            .ToListAsync(cancellationToken);

        var results = new List<BudgetStatusDto>();
        foreach (var budget in budgets)
        {
            var periodRange = GetCurrentPeriodRange(budget);
            var query = _context.Transactions.Where(t => t.UserId == userId && t.WalletId == budget.WalletId && t.Type == TransactionType.Expense && t.Date >= periodRange.start && t.Date <= periodRange.end);
            if (budget.CategoryId.HasValue)
            {
                query = query.Where(t => t.CategoryId == budget.CategoryId);
            }

            var spent = await query.SumAsync(t => (decimal?)t.Amount, cancellationToken) ?? 0m;
            results.Add(new BudgetStatusDto
            {
                Id = budget.Id,
                WalletId = budget.WalletId,
                WalletName = budget.Wallet.Name,
                CategoryId = budget.CategoryId,
                CategoryName = budget.Category?.Name,
                Period = budget.Period,
                LimitAmount = budget.LimitAmount,
                SpentAmount = spent
            });
        }

        return results;
    }

    private (DateTime start, DateTime end) GetCurrentPeriodRange(Budget budget)
    {
        var today = DateTime.Today;
        if (budget.Period == BudgetPeriod.Weekly)
        {
            var start = budget.StartDate.Date;
            while (start.AddDays(7) <= today)
            {
                start = start.AddDays(7);
            }
            return (start, start.AddDays(6));
        }
        else
        {
            var start = new DateTime(today.Year, today.Month, budget.StartDate.Day <= DateTime.DaysInMonth(today.Year, today.Month) ? budget.StartDate.Day : 1);
            return (start, start.AddMonths(1).AddDays(-1));
        }
    }
}
