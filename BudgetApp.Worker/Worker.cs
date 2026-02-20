using BudgetApp.Domain;
using BudgetApp.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BudgetApp.Worker;

public class Worker(ILogger<Worker> logger, IServiceProvider serviceProvider) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = serviceProvider.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<BudgetDbContext>();
                
                var dueTransactions = await db.RecurringTransactions
                    .Where(rt => rt.NextRunDate <= DateTime.UtcNow)
                    .ToListAsync(stoppingToken);

                foreach (var recurring in dueTransactions)
                {
                    var transaction = new Transaction
                    {
                        Id = Guid.NewGuid(),
                        Amount = recurring.Amount,
                        Date = DateTime.UtcNow,
                        Description = recurring.Description,
                        CategoryId = recurring.CategoryId,
                        AccountId = recurring.AccountId,
                        TransactionType = recurring.Amount > 0 ? TransactionType.Income : TransactionType.Expense,
                        Source = TransactionSource.Web,
                        CreatedAt = DateTime.UtcNow
                    };

                    db.Transactions.Add(transaction);

                    recurring.NextRunDate = recurring.Frequency == RecurrenceFrequency.Monthly
                        ? recurring.NextRunDate.AddMonths(1)
                        : recurring.NextRunDate.AddDays(7);
                }

                await db.SaveChangesAsync(stoppingToken);
                
                if (dueTransactions.Any())
                    logger.LogInformation("Processed {count} recurring transactions", dueTransactions.Count);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error processing recurring transactions");
            }

            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }
}
