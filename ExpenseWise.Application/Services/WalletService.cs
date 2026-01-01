using ExpenseWise.Application.DTOs;
using ExpenseWise.Application.Interfaces;
using ExpenseWise.Domain.Entities;
using ExpenseWise.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ExpenseWise.Application.Services;

public class WalletService : IWalletService
{
    private readonly IAppDbContext _context;

    public WalletService(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<WalletSummaryDto>> GetWalletsAsync(string userId, CancellationToken cancellationToken = default)
    {
        var wallets = await _context.Wallets.Where(w => w.UserId == userId).ToListAsync(cancellationToken);

        // Si l'utilisateur n'a aucun portefeuille, on en crée un par défaut pour éviter une base vide.
        if (!wallets.Any())
        {
            var defaultWallet = new Wallet
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Name = "Perso",
                Currency = "MAD",
                InitialBalance = 0,
                CreatedAt = DateTime.UtcNow
            };
            _context.Wallets.Add(defaultWallet);
            await _context.SaveChangesAsync(cancellationToken);

            wallets.Add(defaultWallet);
        }

        var results = new List<WalletSummaryDto>();

        foreach (var wallet in wallets)
        {
            var balance = await GetCurrentBalanceAsync(wallet.Id, userId, cancellationToken);
            results.Add(new WalletSummaryDto
            {
                Id = wallet.Id,
                Name = wallet.Name,
                Currency = wallet.Currency,
                InitialBalance = wallet.InitialBalance,
                CurrentBalance = balance,
                CreatedAt = wallet.CreatedAt
            });
        }

        return results;
    }

    public Task<Wallet?> GetByIdAsync(Guid id, string userId, CancellationToken cancellationToken = default)
    {
        return _context.Wallets.FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId, cancellationToken);
    }

    public async Task<Wallet> CreateAsync(Wallet wallet, string userId, CancellationToken cancellationToken = default)
    {
        wallet.Id = Guid.NewGuid();
        wallet.UserId = userId;
        wallet.CreatedAt = DateTime.UtcNow;
        _context.Wallets.Add(wallet);
        await _context.SaveChangesAsync(cancellationToken);
        return wallet;
    }

    public async Task UpdateAsync(Wallet wallet, string userId, CancellationToken cancellationToken = default)
    {
        var existing = await GetByIdAsync(wallet.Id, userId, cancellationToken) ?? throw new InvalidOperationException("Portefeuille introuvable.");
        existing.Name = wallet.Name;
        existing.Currency = wallet.Currency;
        existing.InitialBalance = wallet.InitialBalance;
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, string userId, CancellationToken cancellationToken = default)
    {
        var wallet = await GetByIdAsync(id, userId, cancellationToken) ?? throw new InvalidOperationException("Portefeuille introuvable.");
        _context.Wallets.Remove(wallet);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<decimal> GetCurrentBalanceAsync(Guid walletId, string userId, CancellationToken cancellationToken = default)
    {
        var wallet = await GetByIdAsync(walletId, userId, cancellationToken) ?? throw new InvalidOperationException("Portefeuille introuvable.");

        var incomes = await _context.Transactions
            .Where(t => t.UserId == userId && t.WalletId == walletId && (t.Type == TransactionType.Income || t.Type == TransactionType.TransferIn))
            .SumAsync(t => (decimal?)t.Amount, cancellationToken) ?? 0m;

        var expenses = await _context.Transactions
            .Where(t => t.UserId == userId && t.WalletId == walletId && (t.Type == TransactionType.Expense || t.Type == TransactionType.TransferOut))
            .SumAsync(t => (decimal?)t.Amount, cancellationToken) ?? 0m;

        return wallet.InitialBalance + incomes - expenses;
    }
}
