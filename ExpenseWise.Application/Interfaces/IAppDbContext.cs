using ExpenseWise.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseWise.Application.Interfaces;

public interface IAppDbContext
{
    DbSet<Wallet> Wallets { get; }
    DbSet<Category> Categories { get; }
    DbSet<Tag> Tags { get; }
    DbSet<Transaction> Transactions { get; }
    DbSet<TransactionTag> TransactionTags { get; }
    DbSet<Transfer> Transfers { get; }
    DbSet<Budget> Budgets { get; }
    DbSet<RecurringTransaction> RecurringTransactions { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
