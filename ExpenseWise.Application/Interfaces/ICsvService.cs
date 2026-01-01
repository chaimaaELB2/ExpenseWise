using ExpenseWise.Domain.Entities;

namespace ExpenseWise.Application.Interfaces;

public interface ICsvService
{
    Task<byte[]> ExportTransactionsAsync(string userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Transaction>> ParseTransactionsAsync(Stream csvStream, string userId, Guid walletId, CancellationToken cancellationToken = default);
}
