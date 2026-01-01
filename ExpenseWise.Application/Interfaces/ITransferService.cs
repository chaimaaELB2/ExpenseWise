using ExpenseWise.Domain.Entities;

namespace ExpenseWise.Application.Interfaces;

public interface ITransferService
{
    Task<Transfer> CreateTransferAsync(Guid sourceWalletId, Guid destinationWalletId, decimal amount, DateTime date, string? notes, string userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Transfer>> GetTransfersAsync(string userId, CancellationToken cancellationToken = default);
    Task<Transfer?> GetByIdAsync(Guid id, string userId, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, string userId, CancellationToken cancellationToken = default);
}
