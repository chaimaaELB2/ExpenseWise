using ExpenseWise.Application.Common;
using ExpenseWise.Application.DTOs;
using ExpenseWise.Application.Interfaces;
using ExpenseWise.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseWise.Application.Services;

public class TransactionService : ITransactionService
{
    private readonly IAppDbContext _context;

    public TransactionService(IAppDbContext context)
    {
        _context = context;
    }

    public Task<Transaction?> GetByIdAsync(Guid id, string userId, CancellationToken cancellationToken = default)
    {
        return _context.Transactions
            .Include(t => t.TransactionTags).ThenInclude(tt => tt.Tag)
            .Include(t => t.Wallet)
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId, cancellationToken);
    }

    public async Task<PaginatedList<TransactionDto>> GetTransactionsAsync(string userId, TransactionFilter filter, CancellationToken cancellationToken = default)
    {
        var query = _context.Transactions
            .Include(t => t.Wallet)
            .Include(t => t.Category)
            .Include(t => t.TransactionTags).ThenInclude(tt => tt.Tag)
            .Where(t => t.UserId == userId)
            .AsQueryable();

        if (filter.WalletId.HasValue)
            query = query.Where(t => t.WalletId == filter.WalletId);
        if (filter.Type.HasValue)
            query = query.Where(t => t.Type == filter.Type);
        if (filter.CategoryId.HasValue)
            query = query.Where(t => t.CategoryId == filter.CategoryId);
        if (filter.TagIds.Any())
            query = query.Where(t => t.TransactionTags.Any(tt => filter.TagIds.Contains(tt.TagId)));
        if (filter.MinAmount.HasValue)
            query = query.Where(t => t.Amount >= filter.MinAmount);
        if (filter.MaxAmount.HasValue)
            query = query.Where(t => t.Amount <= filter.MaxAmount);
        if (filter.StartDate.HasValue)
            query = query.Where(t => t.Date >= filter.StartDate);
        if (filter.EndDate.HasValue)
            query = query.Where(t => t.Date <= filter.EndDate);
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.ToLowerInvariant();
            query = query.Where(t => t.Payee.ToLower().Contains(search) || (t.Notes ?? "").ToLower().Contains(search));
        }

        query = query.OrderByDescending(t => t.Date).ThenByDescending(t => t.CreatedAt);

        var dtoQuery = query.Select(t => new TransactionDto
        {
            Id = t.Id,
            WalletId = t.WalletId,
            WalletName = t.Wallet.Name,
            Type = t.Type,
            Amount = t.Amount,
            Date = t.Date,
            CategoryId = t.CategoryId,
            CategoryName = t.Category != null ? t.Category.Name : null,
            Payee = t.Payee,
            Notes = t.Notes,
            TransferId = t.TransferId,
            Tags = t.TransactionTags.Select(tt => tt.Tag.Name)
        });

        return await PaginatedList<TransactionDto>.CreateAsync(dtoQuery, filter.Page, filter.PageSize, cancellationToken);
    }

    public async Task<Transaction> CreateAsync(Transaction transaction, IEnumerable<Guid> tagIds, string userId, CancellationToken cancellationToken = default)
    {
        transaction.Id = Guid.NewGuid();
        transaction.UserId = userId;
        transaction.CreatedAt = DateTime.UtcNow;
        transaction.UpdatedAt = DateTime.UtcNow;
        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync(cancellationToken);

        await ReplaceTags(transaction.Id, tagIds, userId, cancellationToken);
        return transaction;
    }

    public async Task UpdateAsync(Transaction transaction, IEnumerable<Guid> tagIds, string userId, CancellationToken cancellationToken = default)
    {
        var existing = await GetByIdAsync(transaction.Id, userId, cancellationToken) ?? throw new InvalidOperationException("Transaction introuvable.");
        existing.WalletId = transaction.WalletId;
        existing.Type = transaction.Type;
        existing.Amount = transaction.Amount;
        existing.Date = transaction.Date;
        existing.CategoryId = transaction.CategoryId;
        existing.Payee = transaction.Payee;
        existing.Notes = transaction.Notes;
        existing.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        await ReplaceTags(existing.Id, tagIds, userId, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, string userId, CancellationToken cancellationToken = default)
    {
        var existing = await GetByIdAsync(id, userId, cancellationToken) ?? throw new InvalidOperationException("Transaction introuvable.");
        _context.TransactionTags.RemoveRange(existing.TransactionTags);
        _context.Transactions.Remove(existing);
        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task ReplaceTags(Guid transactionId, IEnumerable<Guid> tagIds, string userId, CancellationToken cancellationToken)
    {
        var currentTags = _context.TransactionTags.Where(tt => tt.TransactionId == transactionId);
        _context.TransactionTags.RemoveRange(currentTags);

        foreach (var tagId in tagIds.Distinct())
        {
            var tag = await _context.Tags.FirstOrDefaultAsync(t => t.Id == tagId && t.UserId == userId, cancellationToken);
            if (tag != null)
            {
                _context.TransactionTags.Add(new TransactionTag
                {
                    TransactionId = transactionId,
                    TagId = tagId
                });
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}
