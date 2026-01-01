using ExpenseWise.Application.Interfaces;
using ExpenseWise.Domain.Entities;
using ExpenseWise.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ExpenseWise.Application.Services;

public class TransferService : ITransferService
{
    private readonly IAppDbContext _context;

    public TransferService(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Transfer> CreateTransferAsync(Guid sourceWalletId, Guid destinationWalletId, decimal amount, DateTime date, string? notes, string userId, CancellationToken cancellationToken = default)
    {
        if (sourceWalletId == destinationWalletId)
            throw new InvalidOperationException("Les portefeuilles doivent être différents.");

        var sourceExists = await _context.Wallets.AnyAsync(w => w.Id == sourceWalletId && w.UserId == userId, cancellationToken);
        var destExists = await _context.Wallets.AnyAsync(w => w.Id == destinationWalletId && w.UserId == userId, cancellationToken);
        if (!sourceExists || !destExists)
            throw new InvalidOperationException("Portefeuille introuvable.");

        var outTransaction = new Transaction
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            WalletId = sourceWalletId,
            Type = TransactionType.TransferOut,
            Amount = amount,
            Date = date,
            Payee = "Transfert sortant",
            Notes = notes,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var inTransaction = new Transaction
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            WalletId = destinationWalletId,
            Type = TransactionType.TransferIn,
            Amount = amount,
            Date = date,
            Payee = "Transfert entrant",
            Notes = notes,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Étape 1 : persister d'abord les transactions pour éviter un cycle EF Core lors de l'enregistrement conjoint.
        _context.Transactions.Add(outTransaction);
        _context.Transactions.Add(inTransaction);
        await _context.SaveChangesAsync(cancellationToken);

        // Étape 2 : créer le transfert qui référence les transactions existantes.
        var transfer = new Transfer
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            SourceWalletId = sourceWalletId,
            DestinationWalletId = destinationWalletId,
            Amount = amount,
            Date = date,
            Notes = notes,
            OutTransactionId = outTransaction.Id,
            InTransactionId = inTransaction.Id,
            OutTransaction = outTransaction,
            InTransaction = inTransaction
        };
        _context.Transfers.Add(transfer);
        await _context.SaveChangesAsync(cancellationToken);

        // Étape 3 : lier les transactions au transfert et sauvegarder.
        outTransaction.TransferId = transfer.Id;
        inTransaction.TransferId = transfer.Id;
        await _context.SaveChangesAsync(cancellationToken);

        return transfer;
    }

    public async Task<IEnumerable<Transfer>> GetTransfersAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await _context.Transfers
            .Include(t => t.OutTransaction).ThenInclude(tr => tr.Wallet)
            .Include(t => t.InTransaction).ThenInclude(tr => tr.Wallet)
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.Date)
            .ToListAsync(cancellationToken);
    }

    public Task<Transfer?> GetByIdAsync(Guid id, string userId, CancellationToken cancellationToken = default)
    {
        return _context.Transfers
            .Include(t => t.OutTransaction).ThenInclude(tr => tr.Wallet)
            .Include(t => t.InTransaction).ThenInclude(tr => tr.Wallet)
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, string userId, CancellationToken cancellationToken = default)
    {
        var transfer = await GetByIdAsync(id, userId, cancellationToken) ?? throw new InvalidOperationException("Transfert introuvable.");
        var outTx = await _context.Transactions.FirstOrDefaultAsync(t => t.Id == transfer.OutTransactionId && t.UserId == userId, cancellationToken);
        var inTx = await _context.Transactions.FirstOrDefaultAsync(t => t.Id == transfer.InTransactionId && t.UserId == userId, cancellationToken);

        if (outTx != null) _context.Transactions.Remove(outTx);
        if (inTx != null) _context.Transactions.Remove(inTx);
        _context.Transfers.Remove(transfer);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
