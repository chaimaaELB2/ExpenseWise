using ExpenseWise.Domain.Enums;

namespace ExpenseWise.Application.DTOs;

public class BudgetStatusDto
{
    public Guid Id { get; set; }
    public Guid WalletId { get; set; }
    public string WalletName { get; set; } = string.Empty;
    public Guid? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public BudgetPeriod Period { get; set; }
    public decimal LimitAmount { get; set; }
    public decimal SpentAmount { get; set; }
    public decimal Percentage => LimitAmount == 0 ? 0 : Math.Min(100, Math.Round((SpentAmount / LimitAmount) * 100, 2));
}
