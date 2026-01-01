using Microsoft.AspNetCore.Identity;

namespace ExpenseWise.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public ICollection<Wallet> Wallets { get; set; } = new List<Wallet>();
}
