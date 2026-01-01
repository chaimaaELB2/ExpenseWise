using System.ComponentModel.DataAnnotations;
using ExpenseWise.Domain.Enums;

namespace ExpenseWise.Domain.Entities;

public class Budget
{
    public Guid Id { get; set; }
    [Required]
    public string UserId { get; set; } = default!;
    [Required]
    public Guid WalletId { get; set; }
    public Guid? CategoryId { get; set; }
    public BudgetPeriod Period { get; set; }
    [Range(0.01, double.MaxValue, ErrorMessage = "Le montant doit être positif.")]
    public decimal LimitAmount { get; set; }
    [Required]
    public DateTime StartDate { get; set; }
    public bool Active { get; set; }

    public Wallet Wallet { get; set; } = default!;
    public Category? Category { get; set; }
}
