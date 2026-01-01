using ExpenseWise.Domain.Entities;
using ExpenseWise.Domain.Enums;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

namespace ExpenseWise.Infrastructure.Data;

public static class SeedData
{
    public static async Task SeedAsync(AppDbContext context, UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
    {
        await context.Database.MigrateAsync();

        var demoUser = await userManager.FindByEmailAsync("demo@expensewise.local");
        if (demoUser == null)
        {
            demoUser = new ApplicationUser
            {
                UserName = "demo@expensewise.local",
                Email = "demo@expensewise.local",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(demoUser, "Demo!123");
        }

        var users = await userManager.Users.ToListAsync();
        if (!users.Any() && demoUser != null)
        {
            users.Add(demoUser);
        }
        else if (demoUser != null && users.All(u => u.Id != demoUser.Id))
        {
            users.Add(demoUser);
        }

        foreach (var user in users)
        {
            if (!context.Categories.Any(c => c.UserId == user.Id))
            {
                var expenseCategories = new[]
                {
                    "Alimentation", "Transport", "Logement", "Factures", "SantÇ¸", "Loisirs", "Shopping", "Ç%ducation", "Voyage"
                };
                var incomeCategories = new[] { "Salaire", "Prime", "Vente", "Autre" };

                foreach (var name in expenseCategories)
                {
                    context.Categories.Add(new Category
                    {
                        Id = Guid.NewGuid(),
                        UserId = user.Id,
                        Name = name,
                        Type = CategoryType.Expense,
                        Color = "#dc3545",
                        Icon = "bi-basket"
                    });
                }

                foreach (var name in incomeCategories)
                {
                    context.Categories.Add(new Category
                    {
                        Id = Guid.NewGuid(),
                        UserId = user.Id,
                        Name = name,
                        Type = CategoryType.Income,
                        Color = "#198754",
                        Icon = "bi-cash-coin"
                    });
                }
            }

            if (!context.Wallets.Any(w => w.UserId == user.Id))
            {
                context.Wallets.Add(new Wallet
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    Name = "Perso",
                    Currency = "MAD",
                    InitialBalance = 0,
                    CreatedAt = DateTime.UtcNow
                });
            }
        }

        await context.SaveChangesAsync();
    }
}
