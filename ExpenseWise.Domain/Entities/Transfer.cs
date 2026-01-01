namespace ExpenseWise.Domain.Entities;

public class Transfer
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = default!;
    public Guid SourceWalletId { get; set; }
    public Guid DestinationWalletId { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public Guid OutTransactionId { get; set; }
    public Guid InTransactionId { get; set; }
    public string? Notes { get; set; }

    public Transaction OutTransaction { get; set; } = default!;
    public Transaction InTransaction { get; set; } = default!;
}
