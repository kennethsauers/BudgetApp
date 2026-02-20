using BudgetApp.Domain;
using BudgetApp.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<BudgetDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("BudgetDb")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// MCP Tools
app.MapPost("/mcp/add_transaction", async (AddTransactionRequest request, BudgetDbContext db) =>
{
    var transaction = new Transaction
    {
        Id = Guid.NewGuid(),
        Amount = request.Type == "expense" ? -request.Amount : request.Amount,
        Date = request.Date,
        Description = request.Description,
        CategoryId = request.CategoryId,
        AccountId = request.AccountId,
        TransactionType = request.Type == "expense" ? TransactionType.Expense : TransactionType.Income,
        Source = TransactionSource.MCP,
        CreatedAt = DateTime.UtcNow
    };
    
    db.Transactions.Add(transaction);
    await db.SaveChangesAsync();
    return Results.Ok(new { success = true, transactionId = transaction.Id });
});

app.MapGet("/mcp/get_balance", async (Guid accountId, BudgetDbContext db) =>
{
    var account = await db.Accounts.FindAsync(accountId);
    if (account == null) return Results.NotFound();
    
    var transactions = await db.Transactions.Where(t => t.AccountId == accountId).ToListAsync();
    var balance = account.StartingBalance + transactions.Sum(t => t.Amount);
    
    return Results.Ok(new { accountId, accountName = account.Name, balance });
});

app.MapGet("/mcp/get_month_summary", async (int month, int year, BudgetDbContext db) =>
{
    var transactions = await db.Transactions
        .Where(t => t.Date.Month == month && t.Date.Year == year)
        .ToListAsync();
    
    var income = transactions.Where(t => t.Amount > 0).Sum(t => t.Amount);
    var expenses = Math.Abs(transactions.Where(t => t.Amount < 0).Sum(t => t.Amount));
    
    return Results.Ok(new { month, year, income, expenses, net = income - expenses });
});

app.MapGet("/mcp/get_category_status", async (Guid categoryId, BudgetDbContext db) =>
{
    var category = await db.Categories.FindAsync(categoryId);
    if (category == null) return Results.NotFound();
    
    var currentMonth = DateTime.UtcNow.Month;
    var currentYear = DateTime.UtcNow.Year;
    
    var budget = await db.MonthlyBudgets
        .FirstOrDefaultAsync(b => b.CategoryId == categoryId && b.Month == currentMonth && b.Year == currentYear);
    
    var spent = Math.Abs(await db.Transactions
        .Where(t => t.CategoryId == categoryId && t.Date.Month == currentMonth && t.Date.Year == currentYear)
        .SumAsync(t => t.Amount));
    
    return Results.Ok(new 
    { 
        categoryId, 
        categoryName = category.Name, 
        budgetAmount = budget?.BudgetAmount ?? 0, 
        spent, 
        remaining = (budget?.BudgetAmount ?? 0) - spent 
    });
});

app.MapGet("/mcp/list_accounts", async (BudgetDbContext db) =>
{
    var accounts = await db.Accounts.ToListAsync();
    return Results.Ok(accounts.Select(a => new { a.Id, a.Name, a.Type }));
});

// Apply migrations and seed data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BudgetDbContext>();
    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    await db.Database.MigrateAsync();
    await DataSeeder.SeedAsync(db, config);
}

app.Run();

record AddTransactionRequest(decimal Amount, Guid CategoryId, Guid AccountId, DateTime Date, string Description, string Type);
