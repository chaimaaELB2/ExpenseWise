using System.ComponentModel.DataAnnotations;
using ExpenseWise.Domain.Enums;

namespace ExpenseWise.Domain.Entities;

public class Transaction
{
    public Guid Id { get; set; }
    [Required]
    public string UserId { get; set; } = default!;
    [Required(ErrorMessage = "Le portefeuille est obligatoire.")]
    public Guid WalletId { get; set; }
    public TransactionType Type { get; set; }
    [Range(0.01, double.MaxValue, ErrorMessage = "Le montant doit être supérieur à zéro.")]
    public decimal Amount { get; set; }
    [Required(ErrorMessage = "La date est obligatoire.")]
    public DateTime Date { get; set; }
    public Guid? CategoryId { get; set; }
    [Required, StringLength(150)]
    public string Payee { get; set; } = default!;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Guid? TransferId { get; set; }

    public Wallet Wallet { get; set; } = default!;
    public Category? Category { get; set; }
    public Transfer? Transfer { get; set; }
    public ICollection<TransactionTag> TransactionTags { get; set; } = new List<TransactionTag>();
}
