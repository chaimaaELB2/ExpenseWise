using System.Globalization;
using System.Text;
using ExpenseWise.Application.Interfaces;
using ExpenseWise.Domain.Entities;
using ExpenseWise.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ExpenseWise.Application.Services;

public class CsvService : ICsvService
{
    private readonly IAppDbContext _context;
    private readonly CultureInfo _culture = new("fr-FR");

    public CsvService(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<byte[]> ExportTransactionsAsync(string userId, CancellationToken cancellationToken = default)
    {
        var transactions = await _context.Transactions
            .Include(t => t.Wallet)
            .Include(t => t.Category)
            .Include(t => t.TransactionTags).ThenInclude(tt => tt.Tag)
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.Date)
            .ToListAsync(cancellationToken);

        var sb = new StringBuilder();
        sb.AppendLine("Date;Montant;Type;Portefeuille;Categorie;Libelle;Notes;Tags");
        foreach (var t in transactions)
        {
            var tags = string.Join(",", t.TransactionTags.Select(tt => tt.Tag.Name));
            sb.AppendLine($"{t.Date:yyyy-MM-dd};{t.Amount.ToString(_culture)};{t.Type};{t.Wallet.Name};{t.Category?.Name};{Escape(t.Payee)};{Escape(t.Notes)};{Escape(tags)}");
        }
        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    public async Task<IReadOnlyList<Transaction>> ParseTransactionsAsync(Stream csvStream, string userId, Guid walletId, CancellationToken cancellationToken = default)
    {
        using var reader = new StreamReader(csvStream, Encoding.UTF8);
        var result = new List<Transaction>();
        var lineNumber = 0;
        while (!reader.EndOfStream)
        {
            var line = await reader.ReadLineAsync() ?? string.Empty;
            lineNumber++;
            if (lineNumber == 1 && line.StartsWith("Date", StringComparison.OrdinalIgnoreCase))
                continue;
            if (string.IsNullOrWhiteSpace(line))
                continue;

            var cols = line.Split(';');
            if (cols.Length < 5) continue;

            if (!DateTime.TryParse(cols[0], _culture, DateTimeStyles.None, out var date))
                continue;
            if (!decimal.TryParse(cols[1], NumberStyles.Any, _culture, out var amount))
                continue;
            if (!Enum.TryParse<TransactionType>(cols[2], true, out var type))
                continue;

            var payee = cols.Length > 5 ? cols[5] : string.Empty;
            var notes = cols.Length > 6 ? cols[6] : null;

            var categoryName = cols.Length > 4 ? cols[4] : null;
            Guid? categoryId = null;
            if (!string.IsNullOrWhiteSpace(categoryName))
            {
                var category = await _context.Categories.FirstOrDefaultAsync(c => c.UserId == userId && c.Name == categoryName, cancellationToken);
                categoryId = category?.Id;
            }

            result.Add(new Transaction
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                WalletId = walletId,
                Type = type,
                Amount = amount,
                CategoryId = categoryId,
                Payee = payee,
                Notes = notes,
                Date = date,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
        }

        return result;
    }

    private static string Escape(string? input) => input?.Replace(";", ",") ?? string.Empty;
}
