using ExpenseWise.Application.Common;
using ExpenseWise.Application.DTOs;
using ExpenseWise.Domain.Entities;

namespace ExpenseWise.Application.Interfaces;

public interface ITransactionService
{
    Task<Transaction?> GetByIdAsync(Guid id, string userId, CancellationToken cancellationToken = default);
    Task<PaginatedList<TransactionDto>> GetTransactionsAsync(string userId, TransactionFilter filter, CancellationToken cancellationToken = default);
    Task<Transaction> CreateAsync(Transaction transaction, IEnumerable<Guid> tagIds, string userId, CancellationToken cancellationToken = default);
    Task UpdateAsync(Transaction transaction, IEnumerable<Guid> tagIds, string userId, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, string userId, CancellationToken cancellationToken = default);
}
