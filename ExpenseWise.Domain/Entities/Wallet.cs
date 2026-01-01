using System.ComponentModel.DataAnnotations;
using ExpenseWise.Domain.Enums;

namespace ExpenseWise.Domain.Entities;

public class Wallet
{
    public Guid Id { get; set; }
    [Required]
    public string UserId { get; set; } = default!;
    [Required, StringLength(100)]
    public string Name { get; set; } = default!;
    [Required, StringLength(3, MinimumLength = 3, ErrorMessage = "La devise doit comporter 3 lettres.")]
    public string Currency { get; set; } = "EUR";
    [Range(0, double.MaxValue, ErrorMessage = "Le solde initial doit être positif.")]
    public decimal InitialBalance { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
