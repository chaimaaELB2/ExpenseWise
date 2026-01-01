using System.ComponentModel.DataAnnotations;
using ExpenseWise.Domain.Enums;

namespace ExpenseWise.Domain.Entities;

public class RecurringTransaction
{
    public Guid Id { get; set; }
    [Required]
    public string UserId { get; set; } = default!;
    [Required]
    public Guid WalletId { get; set; }
    public TransactionType Type { get; set; }
    [Range(0.01, double.MaxValue, ErrorMessage = "Le montant doit être supérieur à zéro.")]
    public decimal Amount { get; set; }
    public Guid? CategoryId { get; set; }
    [Required, StringLength(150)]
    public string Payee { get; set; } = default!;
    public string? Notes { get; set; }
    public RecurrenceFrequency Frequency { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Intervalle invalide.")]
    public int Interval { get; set; }
    [Required]
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool Active { get; set; }
    public DateTime? LastGeneratedAt { get; set; }

    public Wallet Wallet { get; set; } = default!;
    public Category? Category { get; set; }
}
