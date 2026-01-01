using System.ComponentModel.DataAnnotations;

namespace ExpenseWise.Domain.Entities;

public class Tag
{
    public Guid Id { get; set; }
    [Required]
    public string UserId { get; set; } = default!;
    [Required, StringLength(50)]
    public string Name { get; set; } = default!;

    public ICollection<TransactionTag> TransactionTags { get; set; } = new List<TransactionTag>();
}
