using ExpenseWise.Domain.Enums;

namespace ExpenseWise.Application.DTOs;

public class TransactionDto
{
    public Guid Id { get; set; }
    public Guid WalletId { get; set; }
    public string WalletName { get; set; } = string.Empty;
    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public Guid? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string Payee { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public IEnumerable<string> Tags { get; set; } = Enumerable.Empty<string>();
    public Guid? TransferId { get; set; }
}
