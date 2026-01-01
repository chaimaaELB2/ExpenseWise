using ExpenseWise.Application.DTOs;
using ExpenseWise.Application.Interfaces;
using ExpenseWise.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ExpenseWise.Application.Services;

public class ReportService : IReportService
{
    private readonly IAppDbContext _context;

    public ReportService(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ReportEntryDto>> GetCategoryBreakdownAsync(string userId, DateTime start, DateTime end, CancellationToken cancellationToken = default)
    {
        return await _context.Transactions
            .Include(t => t.Category)
            .Where(t => t.UserId == userId && t.Type == TransactionType.Expense && t.Date >= start && t.Date <= end)
            .GroupBy(t => t.Category != null ? t.Category.Name : "Non catégorisé")
            .Select(g => new ReportEntryDto { Label = g.Key, Amount = g.Sum(x => x.Amount) })
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ReportEntryDto>> GetDailySpendingAsync(string userId, DateTime start, DateTime end, CancellationToken cancellationToken = default)
    {
        return await _context.Transactions
            .Where(t => t.UserId == userId && t.Type == TransactionType.Expense && t.Date >= start && t.Date <= end)
            .GroupBy(t => t.Date.Date)
            .Select(g => new ReportEntryDto { Label = g.Key.ToString("yyyy-MM-dd"), Amount = g.Sum(x => x.Amount) })
            .OrderBy(g => g.Label)
            .ToListAsync(cancellationToken);
    }
}
