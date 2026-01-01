using ExpenseWise.Application.DTOs;
using ExpenseWise.Domain.Entities;

namespace ExpenseWise.Application.Interfaces;

public interface IRecurringService
{
    Task<IEnumerable<RecurringTransaction>> GetAllAsync(string userId, CancellationToken cancellationToken = default);
    Task<RecurringTransaction?> GetByIdAsync(Guid id, string userId, CancellationToken cancellationToken = default);
    Task<RecurringTransaction> CreateAsync(RecurringTransaction recurring, string userId, CancellationToken cancellationToken = default);
    Task UpdateAsync(RecurringTransaction recurring, string userId, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, string userId, CancellationToken cancellationToken = default);
    Task<RecurringGenerationResult> GenerateMissingAsync(string userId, DateTime asOf, CancellationToken cancellationToken = default);
}
