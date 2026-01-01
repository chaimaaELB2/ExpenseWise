using ExpenseWise.Application.DTOs;
using ExpenseWise.Domain.Entities;

namespace ExpenseWise.Application.Interfaces;

public interface IBudgetService
{
    Task<IEnumerable<Budget>> GetBudgetsAsync(string userId, CancellationToken cancellationToken = default);
    Task<Budget?> GetByIdAsync(Guid id, string userId, CancellationToken cancellationToken = default);
    Task<Budget> CreateAsync(Budget budget, string userId, CancellationToken cancellationToken = default);
    Task UpdateAsync(Budget budget, string userId, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, string userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<BudgetStatusDto>> GetBudgetStatusAsync(string userId, CancellationToken cancellationToken = default);
}
