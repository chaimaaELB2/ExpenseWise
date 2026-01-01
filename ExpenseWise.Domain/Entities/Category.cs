using System.ComponentModel.DataAnnotations;
using ExpenseWise.Domain.Enums;

namespace ExpenseWise.Domain.Entities;

public class Category
{
    public Guid Id { get; set; }
    [Required]
    public string UserId { get; set; } = default!;
    [Required, StringLength(100, ErrorMessage = "Le nom est obligatoire.")]
    public string Name { get; set; } = default!;
    public CategoryType Type { get; set; }
    [StringLength(20)]
    public string Color { get; set; } = "#6c757d";
    [StringLength(50)]
    public string Icon { get; set; } = "bi-tag";
    public Guid? ParentCategoryId { get; set; }

    public Category? ParentCategory { get; set; }
    public ICollection<Category> Children { get; set; } = new List<Category>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
