using BudgetApp.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BudgetApp.Infrastructure;

public static class DataSeeder
{
    public static async Task SeedAsync(BudgetDbContext context, IConfiguration configuration)
    {
        // Check if accounts already exist in the database
        if (await context.Accounts.AnyAsync()) return;

        var useFakeData = configuration.GetValue<bool>("UseFakeData");

        if (useFakeData)
        {
            await SeedFakeDataAsync(context);
        }
        
    }

    // private static async Task SeedBasicDataAsync(BudgetDbContext context)
    // {
    //     var checkingAccount = new Account
    //     {
    //         Id = Guid.NewGuid(),
    //         Name = "Checking",
    //         Type = AccountType.Checking,
    //         StartingBalance = 1000m,
    //         CreatedAt = DateTime.UtcNow,
    //         UpdatedAt = DateTime.UtcNow
    //     };

    //     var savingsAccount = new Account
    //     {
    //         Id = Guid.NewGuid(),
    //         Name = "Savings",
    //         Type = AccountType.Savings,
    //         StartingBalance = 5000m,
    //         CreatedAt = DateTime.UtcNow,
    //         UpdatedAt = DateTime.UtcNow
    //     };

    //     context.Accounts.AddRange(checkingAccount, savingsAccount);

    //     // Check if categories already exist
    //     if (!await context.Categories.AnyAsync())
    //     {
    //         var categories = new[]
    //         {
    //             new Category { Id = Guid.NewGuid(), Name = "Groceries", Type = CategoryType.Expense, CreatedAt = DateTime.UtcNow },
    //             new Category { Id = Guid.NewGuid(), Name = "Gas", Type = CategoryType.Expense, CreatedAt = DateTime.UtcNow },
    //             new Category { Id = Guid.NewGuid(), Name = "Rent", Type = CategoryType.Expense, CreatedAt = DateTime.UtcNow },
    //             new Category { Id = Guid.NewGuid(), Name = "Salary", Type = CategoryType.Income, CreatedAt = DateTime.UtcNow },
    //             new Category { Id = Guid.NewGuid(), Name = "Entertainment", Type = CategoryType.Expense, CreatedAt = DateTime.UtcNow }
    //         };

    //         context.Categories.AddRange(categories);
    //     }

    //     await context.SaveChangesAsync();
    // }

    private static async Task SeedFakeDataAsync(BudgetDbContext context)
    {
        // Create Accounts
        var checkingAccount = new Account
        {
            Id = Guid.NewGuid(),
            Name = "Main Checking",
            Type = AccountType.Checking,
            StartingBalance = 2500m,
            CreatedAt = DateTime.UtcNow.AddMonths(-6),
            UpdatedAt = DateTime.UtcNow.AddMonths(-6)
        };

        var savingsAccount = new Account
        {
            Id = Guid.NewGuid(),
            Name = "Emergency Fund",
            Type = AccountType.Savings,
            StartingBalance = 10000m,
            CreatedAt = DateTime.UtcNow.AddMonths(-6),
            UpdatedAt = DateTime.UtcNow.AddMonths(-6)
        };

        var creditCard = new Account
        {
            Id = Guid.NewGuid(),
            Name = "Credit Card",
            Type = AccountType.CreditCard,
            StartingBalance = 0m,
            CreatedAt = DateTime.UtcNow.AddMonths(-6),
            UpdatedAt = DateTime.UtcNow.AddMonths(-6)
        };

        var cashAccount = new Account
        {
            Id = Guid.NewGuid(),
            Name = "Cash Wallet",
            Type = AccountType.Cash,
            StartingBalance = 200m,
            CreatedAt = DateTime.UtcNow.AddMonths(-6),
            UpdatedAt = DateTime.UtcNow.AddMonths(-6)
        };

        context.Accounts.AddRange(checkingAccount, savingsAccount, creditCard, cashAccount);

        // Create Categories
        var categories = new[]
        {
            // Income
            new Category { Id = Guid.NewGuid(), Name = "Salary", Type = CategoryType.Income, CreatedAt = DateTime.UtcNow },
            new Category { Id = Guid.NewGuid(), Name = "Freelance", Type = CategoryType.Income, CreatedAt = DateTime.UtcNow },
            new Category { Id = Guid.NewGuid(), Name = "Investment Returns", Type = CategoryType.Income, CreatedAt = DateTime.UtcNow },
            
            // Expenses
            new Category { Id = Guid.NewGuid(), Name = "Rent/Mortgage", Type = CategoryType.Expense, CreatedAt = DateTime.UtcNow },
            new Category { Id = Guid.NewGuid(), Name = "Groceries", Type = CategoryType.Expense, CreatedAt = DateTime.UtcNow },
            new Category { Id = Guid.NewGuid(), Name = "Utilities", Type = CategoryType.Expense, CreatedAt = DateTime.UtcNow },
            new Category { Id = Guid.NewGuid(), Name = "Gas/Transportation", Type = CategoryType.Expense, CreatedAt = DateTime.UtcNow },
            new Category { Id = Guid.NewGuid(), Name = "Dining Out", Type = CategoryType.Expense, CreatedAt = DateTime.UtcNow },
            new Category { Id = Guid.NewGuid(), Name = "Entertainment", Type = CategoryType.Expense, CreatedAt = DateTime.UtcNow },
            new Category { Id = Guid.NewGuid(), Name = "Healthcare", Type = CategoryType.Expense, CreatedAt = DateTime.UtcNow },
            new Category { Id = Guid.NewGuid(), Name = "Insurance", Type = CategoryType.Expense, CreatedAt = DateTime.UtcNow },
            new Category { Id = Guid.NewGuid(), Name = "Shopping", Type = CategoryType.Expense, CreatedAt = DateTime.UtcNow },
            new Category { Id = Guid.NewGuid(), Name = "Subscriptions", Type = CategoryType.Expense, CreatedAt = DateTime.UtcNow },
            new Category { Id = Guid.NewGuid(), Name = "Phone/Internet", Type = CategoryType.Expense, CreatedAt = DateTime.UtcNow },
            new Category { Id = Guid.NewGuid(), Name = "Gym/Fitness", Type = CategoryType.Expense, CreatedAt = DateTime.UtcNow }
        };

        context.Categories.AddRange(categories);
        await context.SaveChangesAsync();

        // Get category references
        var salaryCategory = categories.First(c => c.Name == "Salary");
        var freelanceCategory = categories.First(c => c.Name == "Freelance");
        var rentCategory = categories.First(c => c.Name == "Rent/Mortgage");
        var groceriesCategory = categories.First(c => c.Name == "Groceries");
        var utilitiesCategory = categories.First(c => c.Name == "Utilities");
        var gasCategory = categories.First(c => c.Name == "Gas/Transportation");
        var diningCategory = categories.First(c => c.Name == "Dining Out");
        var entertainmentCategory = categories.First(c => c.Name == "Entertainment");
        var healthcareCategory = categories.First(c => c.Name == "Healthcare");
        var insuranceCategory = categories.First(c => c.Name == "Insurance");
        var shoppingCategory = categories.First(c => c.Name == "Shopping");
        var subscriptionsCategory = categories.First(c => c.Name == "Subscriptions");
        var phoneCategory = categories.First(c => c.Name == "Phone/Internet");
        var gymCategory = categories.First(c => c.Name == "Gym/Fitness");

        var transactions = new List<Transaction>();

        // Generate transactions for the last 3 months
        for (int monthOffset = 2; monthOffset >= 0; monthOffset--)
        {
            var monthStart = DateTime.UtcNow.AddMonths(-monthOffset).Date;
            var month = monthStart.Month;
            var year = monthStart.Year;

            // Monthly Income - Salary (1st of month)
            transactions.Add(new Transaction
            {
                Id = Guid.NewGuid(),
                Amount = 4500m,
                Date = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc),
                Description = "Monthly Salary - Direct Deposit",
                CategoryId = salaryCategory.Id,
                AccountId = checkingAccount.Id,
                TransactionType = TransactionType.Income,
                Source = TransactionSource.Web,
                CreatedAt = DateTime.UtcNow
            });

            // Freelance Income (mid-month)
            if (monthOffset == 1) // Only in one month
            {
                transactions.Add(new Transaction
                {
                    Id = Guid.NewGuid(),
                    Amount = 800m,
                    Date = new DateTime(year, month, 15, 0, 0, 0, DateTimeKind.Utc),
                    Description = "Freelance Project Payment",
                    CategoryId = freelanceCategory.Id,
                    AccountId = checkingAccount.Id,
                    TransactionType = TransactionType.Income,
                    Source = TransactionSource.Web,
                    CreatedAt = DateTime.UtcNow
                });
            }

            // Monthly Expenses
            // Rent (1st of month)
            transactions.Add(new Transaction
            {
                Id = Guid.NewGuid(),
                Amount = -1500m,
                Date = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc),
                Description = "Monthly Rent Payment",
                CategoryId = rentCategory.Id,
                AccountId = checkingAccount.Id,
                TransactionType = TransactionType.Expense,
                Source = TransactionSource.Web,
                CreatedAt = DateTime.UtcNow
            });

            // Utilities (5th of month)
            transactions.Add(new Transaction
            {
                Id = Guid.NewGuid(),
                Amount = -150m,
                Date = new DateTime(year, month, 5, 0, 0, 0, DateTimeKind.Utc),
                Description = "Electric & Water Bill",
                CategoryId = utilitiesCategory.Id,
                AccountId = checkingAccount.Id,
                TransactionType = TransactionType.Expense,
                Source = TransactionSource.Web,
                CreatedAt = DateTime.UtcNow
            });

            // Insurance (10th of month)
            transactions.Add(new Transaction
            {
                Id = Guid.NewGuid(),
                Amount = -200m,
                Date = new DateTime(year, month, 10, 0, 0, 0, DateTimeKind.Utc),
                Description = "Car Insurance Premium",
                CategoryId = insuranceCategory.Id,
                AccountId = checkingAccount.Id,
                TransactionType = TransactionType.Expense,
                Source = TransactionSource.Web,
                CreatedAt = DateTime.UtcNow
            });

            // Phone/Internet (12th of month)
            transactions.Add(new Transaction
            {
                Id = Guid.NewGuid(),
                Amount = -85m,
                Date = new DateTime(year, month, 12, 0, 0, 0, DateTimeKind.Utc),
                Description = "Phone & Internet Bill",
                CategoryId = phoneCategory.Id,
                AccountId = checkingAccount.Id,
                TransactionType = TransactionType.Expense,
                Source = TransactionSource.Web,
                CreatedAt = DateTime.UtcNow
            });

            // Gym Membership (15th of month)
            transactions.Add(new Transaction
            {
                Id = Guid.NewGuid(),
                Amount = -50m,
                Date = new DateTime(year, month, 15, 0, 0, 0, DateTimeKind.Utc),
                Description = "Gym Membership",
                CategoryId = gymCategory.Id,
                AccountId = checkingAccount.Id,
                TransactionType = TransactionType.Expense,
                Source = TransactionSource.Web,
                CreatedAt = DateTime.UtcNow
            });

            // Subscriptions
            transactions.Add(new Transaction
            {
                Id = Guid.NewGuid(),
                Amount = -15m,
                Date = new DateTime(year, month, 8, 0, 0, 0, DateTimeKind.Utc),
                Description = "Netflix Subscription",
                CategoryId = subscriptionsCategory.Id,
                AccountId = creditCard.Id,
                TransactionType = TransactionType.Expense,
                Source = TransactionSource.Web,
                CreatedAt = DateTime.UtcNow
            });

            transactions.Add(new Transaction
            {
                Id = Guid.NewGuid(),
                Amount = -12m,
                Date = new DateTime(year, month, 8, 0, 0, 0, DateTimeKind.Utc),
                Description = "Spotify Premium",
                CategoryId = subscriptionsCategory.Id,
                AccountId = creditCard.Id,
                TransactionType = TransactionType.Expense,
                Source = TransactionSource.Web,
                CreatedAt = DateTime.UtcNow
            });

            // Weekly Groceries (4 times per month)
            for (int week = 0; week < 4; week++)
            {
                var groceryDay = 7 + (week * 7);
                if (groceryDay > DateTime.DaysInMonth(year, month)) break;

                transactions.Add(new Transaction
                {
                    Id = Guid.NewGuid(),
                    Amount = -120m - (week * 10), // Varying amounts
                    Date = new DateTime(year, month, groceryDay, 0, 0, 0, DateTimeKind.Utc),
                    Description = $"Grocery Shopping - Week {week + 1}",
                    CategoryId = groceriesCategory.Id,
                    AccountId = creditCard.Id,
                    TransactionType = TransactionType.Expense,
                    Source = TransactionSource.Web,
                    CreatedAt = DateTime.UtcNow
                });
            }

            // Gas (2-3 times per month)
            for (int gasTrip = 0; gasTrip < 3; gasTrip++)
            {
                var gasDay = 5 + (gasTrip * 10);
                if (gasDay > DateTime.DaysInMonth(year, month)) break;

                transactions.Add(new Transaction
                {
                    Id = Guid.NewGuid(),
                    Amount = -45m,
                    Date = new DateTime(year, month, gasDay, 0, 0, 0, DateTimeKind.Utc),
                    Description = "Gas Station Fill-up",
                    CategoryId = gasCategory.Id,
                    AccountId = creditCard.Id,
                    TransactionType = TransactionType.Expense,
                    Source = TransactionSource.Web,
                    CreatedAt = DateTime.UtcNow
                });
            }

            // Dining Out (5-7 times per month)
            var random = new Random(monthOffset);
            for (int meal = 0; meal < 6; meal++)
            {
                var mealDay = random.Next(1, DateTime.DaysInMonth(year, month));
                transactions.Add(new Transaction
                {
                    Id = Guid.NewGuid(),
                    Amount = -random.Next(25, 75),
                    Date = new DateTime(year, month, mealDay, 0, 0, 0, DateTimeKind.Utc),
                    Description = meal % 2 == 0 ? "Restaurant Dinner" : "Lunch Out",
                    CategoryId = diningCategory.Id,
                    AccountId = creditCard.Id,
                    TransactionType = TransactionType.Expense,
                    Source = TransactionSource.Web,
                    CreatedAt = DateTime.UtcNow
                });
            }

            // Entertainment (2-3 times per month)
            transactions.Add(new Transaction
            {
                Id = Guid.NewGuid(),
                Amount = -35m,
                Date = new DateTime(year, month, 14, 0, 0, 0, DateTimeKind.Utc),
                Description = "Movie Tickets",
                CategoryId = entertainmentCategory.Id,
                AccountId = cashAccount.Id,
                TransactionType = TransactionType.Expense,
                Source = TransactionSource.Web,
                CreatedAt = DateTime.UtcNow
            });

            // Shopping (occasional)
            if (monthOffset == 1)
            {
                transactions.Add(new Transaction
                {
                    Id = Guid.NewGuid(),
                    Amount = -150m,
                    Date = new DateTime(year, month, 20, 0, 0, 0, DateTimeKind.Utc),
                    Description = "Clothing Purchase",
                    CategoryId = shoppingCategory.Id,
                    AccountId = creditCard.Id,
                    TransactionType = TransactionType.Expense,
                    Source = TransactionSource.Web,
                    CreatedAt = DateTime.UtcNow
                });
            }

            // Healthcare (occasional)
            if (monthOffset == 0)
            {
                transactions.Add(new Transaction
                {
                    Id = Guid.NewGuid(),
                    Amount = -75m,
                    Date = new DateTime(year, month, 18, 0, 0, 0, DateTimeKind.Utc),
                    Description = "Doctor Visit Co-pay",
                    CategoryId = healthcareCategory.Id,
                    AccountId = checkingAccount.Id,
                    TransactionType = TransactionType.Expense,
                    Source = TransactionSource.Web,
                    CreatedAt = DateTime.UtcNow
                });
            }

            // Transfer to Savings (monthly)
            var transferDate = new DateTime(year, month, 2, 0, 0, 0, DateTimeKind.Utc);
            transactions.Add(new Transaction
            {
                Id = Guid.NewGuid(),
                Amount = -500m,
                Date = transferDate,
                Description = "Monthly Savings Transfer",
                CategoryId = salaryCategory.Id,
                AccountId = checkingAccount.Id,
                TransactionType = TransactionType.Transfer,
                Source = TransactionSource.Web,
                CreatedAt = DateTime.UtcNow
            });

            transactions.Add(new Transaction
            {
                Id = Guid.NewGuid(),
                Amount = 500m,
                Date = transferDate,
                Description = "Monthly Savings Transfer",
                CategoryId = salaryCategory.Id,
                AccountId = savingsAccount.Id,
                TransactionType = TransactionType.Transfer,
                Source = TransactionSource.Web,
                CreatedAt = DateTime.UtcNow
            });

            // Pay off credit card (monthly)
            var paymentDate = new DateTime(year, month, 25, 0, 0, 0, DateTimeKind.Utc);
            transactions.Add(new Transaction
            {
                Id = Guid.NewGuid(),
                Amount = -800m,
                Date = paymentDate,
                Description = "Credit Card Payment",
                CategoryId = salaryCategory.Id,
                AccountId = checkingAccount.Id,
                TransactionType = TransactionType.Transfer,
                Source = TransactionSource.Web,
                CreatedAt = DateTime.UtcNow
            });

            transactions.Add(new Transaction
            {
                Id = Guid.NewGuid(),
                Amount = 800m,
                Date = paymentDate,
                Description = "Credit Card Payment",
                CategoryId = salaryCategory.Id,
                AccountId = creditCard.Id,
                TransactionType = TransactionType.Transfer,
                Source = TransactionSource.Web,
                CreatedAt = DateTime.UtcNow
            });
        }

        context.Transactions.AddRange(transactions);
        await context.SaveChangesAsync();
    }
}
