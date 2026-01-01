using ExpenseWise.Application.DTOs;
using ExpenseWise.Application.Interfaces;
using ExpenseWise.Domain.Entities;
using ExpenseWise.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ExpenseWise.Application.Services;

public class RecurringService : IRecurringService
{
    private readonly IAppDbContext _context;

    public RecurringService(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<RecurringTransaction>> GetAllAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await _context.RecurringTransactions
            .Include(r => r.Wallet)
            .Include(r => r.Category)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.StartDate)
            .ToListAsync(cancellationToken);
    }

    public Task<RecurringTransaction?> GetByIdAsync(Guid id, string userId, CancellationToken cancellationToken = default)
    {
        return _context.RecurringTransactions
            .Include(r => r.Wallet)
            .Include(r => r.Category)
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId, cancellationToken);
    }

    public async Task<RecurringTransaction> CreateAsync(RecurringTransaction recurring, string userId, CancellationToken cancellationToken = default)
    {
        recurring.Id = Guid.NewGuid();
        recurring.UserId = userId;
        _context.RecurringTransactions.Add(recurring);
        await _context.SaveChangesAsync(cancellationToken);
        return recurring;
    }

    public async Task UpdateAsync(RecurringTransaction recurring, string userId, CancellationToken cancellationToken = default)
    {
        var existing = await GetByIdAsync(recurring.Id, userId, cancellationToken) ?? throw new InvalidOperationException("Récurrence introuvable.");
        existing.WalletId = recurring.WalletId;
        existing.Type = recurring.Type;
        existing.Amount = recurring.Amount;
        existing.CategoryId = recurring.CategoryId;
        existing.Payee = recurring.Payee;
        existing.Notes = recurring.Notes;
        existing.Frequency = recurring.Frequency;
        existing.Interval = recurring.Interval;
        existing.StartDate = recurring.StartDate;
        existing.EndDate = recurring.EndDate;
        existing.Active = recurring.Active;
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, string userId, CancellationToken cancellationToken = default)
    {
        var existing = await GetByIdAsync(id, userId, cancellationToken) ?? throw new InvalidOperationException("Récurrence introuvable.");
        _context.RecurringTransactions.Remove(existing);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<RecurringGenerationResult> GenerateMissingAsync(string userId, DateTime asOf, CancellationToken cancellationToken = default)
    {
        var recurrences = await _context.RecurringTransactions.Where(r => r.UserId == userId && r.Active).ToListAsync(cancellationToken);
        var created = 0;

        foreach (var recurrence in recurrences)
        {
            var nextDate = recurrence.LastGeneratedAt?.Date ?? recurrence.StartDate.Date;
            if (recurrence.LastGeneratedAt.HasValue)
            {
                nextDate = GetNextDate(recurrence.LastGeneratedAt.Value.Date, recurrence);
            }

            while (nextDate <= asOf.Date && (recurrence.EndDate == null || nextDate <= recurrence.EndDate.Value.Date))
            {
                var transaction = new Transaction
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    WalletId = recurrence.WalletId,
                    Type = recurrence.Type,
                    Amount = recurrence.Amount,
                    CategoryId = recurrence.CategoryId,
                    Payee = recurrence.Payee,
                    Notes = recurrence.Notes,
                    Date = nextDate,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Transactions.Add(transaction);
                created++;
                recurrence.LastGeneratedAt = nextDate;
                nextDate = GetNextDate(nextDate, recurrence);
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return new RecurringGenerationResult { CreatedCount = created, LastGeneration = asOf };
    }

    private DateTime GetNextDate(DateTime current, RecurringTransaction recurrence)
    {
        return recurrence.Frequency switch
        {
            RecurrenceFrequency.Daily => current.AddDays(recurrence.Interval),
            RecurrenceFrequency.Weekly => current.AddDays(7 * recurrence.Interval),
            RecurrenceFrequency.Monthly => current.AddMonths(recurrence.Interval),
            RecurrenceFrequency.Yearly => current.AddYears(recurrence.Interval),
            _ => current
        };
    }
}
