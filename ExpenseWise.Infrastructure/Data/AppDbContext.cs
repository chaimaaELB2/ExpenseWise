using ExpenseWise.Application.Interfaces;
using ExpenseWise.Domain.Entities;
using ExpenseWise.Domain.Enums;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ExpenseWise.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<TransactionTag> TransactionTags => Set<TransactionTag>();
    public DbSet<Transfer> Transfers => Set<Transfer>();
    public DbSet<Budget> Budgets => Set<Budget>();
    public DbSet<RecurringTransaction> RecurringTransactions => Set<RecurringTransaction>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Wallet>(entity =>
        {
            entity.Property(w => w.Name).IsRequired().HasMaxLength(100);
            entity.Property(w => w.Currency).IsRequired().HasMaxLength(3);
            entity.Property(w => w.InitialBalance).HasPrecision(18, 2);
            entity.HasIndex(w => new { w.UserId, w.Name }).IsUnique(false);
        });

        builder.Entity<Category>(entity =>
        {
            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Color).HasMaxLength(20);
            entity.Property(c => c.Icon).HasMaxLength(50);
            entity.HasOne(c => c.ParentCategory)
                .WithMany(c => c.Children)
                .HasForeignKey(c => c.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Tag>(entity =>
        {
            entity.Property(t => t.Name).IsRequired().HasMaxLength(50);
            entity.HasIndex(t => new { t.UserId, t.Name }).IsUnique();
        });

        builder.Entity<Transaction>(entity =>
        {
            entity.Property(t => t.Amount).HasPrecision(18, 2);
            entity.Property(t => t.Payee).IsRequired().HasMaxLength(150);
            entity.Property(t => t.Notes).HasMaxLength(1000);
            entity.HasIndex(t => new { t.UserId, t.Date });
            entity.HasOne(t => t.Transfer)
                .WithMany()
                .HasForeignKey(t => t.TransferId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<TransactionTag>(entity =>
        {
            entity.HasKey(tt => new { tt.TransactionId, tt.TagId });
            entity.HasOne(tt => tt.Transaction).WithMany(t => t.TransactionTags).HasForeignKey(tt => tt.TransactionId);
            entity.HasOne(tt => tt.Tag).WithMany(t => t.TransactionTags).HasForeignKey(tt => tt.TagId);
        });

        builder.Entity<Transfer>(entity =>
        {
            entity.Property(t => t.Amount).HasPrecision(18, 2);
            entity.HasOne(t => t.OutTransaction)
                .WithOne()
                .HasForeignKey<Transfer>(t => t.OutTransactionId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(t => t.InTransaction)
                .WithOne()
                .HasForeignKey<Transfer>(t => t.InTransactionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Budget>(entity =>
        {
            entity.Property(b => b.LimitAmount).HasPrecision(18, 2);
        });

        builder.Entity<RecurringTransaction>(entity =>
        {
            entity.Property(r => r.Amount).HasPrecision(18, 2);
            entity.Property(r => r.Payee).IsRequired().HasMaxLength(150);
        });
    }
}
