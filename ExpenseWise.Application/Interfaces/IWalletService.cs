using ExpenseWise.Application.DTOs;
using ExpenseWise.Domain.Entities;

namespace ExpenseWise.Application.Interfaces;

public interface IWalletService
{
    Task<IEnumerable<WalletSummaryDto>> GetWalletsAsync(string userId, CancellationToken cancellationToken = default);
    Task<Wallet?> GetByIdAsync(Guid id, string userId, CancellationToken cancellationToken = default);
    Task<Wallet> CreateAsync(Wallet wallet, string userId, CancellationToken cancellationToken = default);
    Task UpdateAsync(Wallet wallet, string userId, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, string userId, CancellationToken cancellationToken = default);
    Task<decimal> GetCurrentBalanceAsync(Guid walletId, string userId, CancellationToken cancellationToken = default);
}
