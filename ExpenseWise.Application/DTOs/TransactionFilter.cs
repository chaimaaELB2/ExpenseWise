using ExpenseWise.Domain.Enums;

namespace ExpenseWise.Application.DTOs;

public class TransactionFilter
{
    public Guid? WalletId { get; set; }
    public TransactionType? Type { get; set; }
    public Guid? CategoryId { get; set; }
    public List<Guid> TagIds { get; set; } = new();
    public decimal? MinAmount { get; set; }
    public decimal? MaxAmount { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
