using BudgetApp.Domain;
using BudgetApp.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<BudgetDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("BudgetDb")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Accounts
app.MapGet("/api/accounts", async (BudgetDbContext db) =>
    await db.Accounts.ToListAsync());

app.MapGet("/api/accounts/{id}", async (Guid id, BudgetDbContext db) =>
{
    var account = await db.Accounts.FindAsync(id);
    return account is not null ? Results.Ok(account) : Results.NotFound();
});

app.MapPost("/api/accounts", async (Account account, BudgetDbContext db) =>
{
    account.Id = Guid.NewGuid();
    account.CreatedAt = account.UpdatedAt = DateTime.UtcNow;
    db.Accounts.Add(account);
    await db.SaveChangesAsync();
    return Results.Created($"/api/accounts/{account.Id}", account);
});

app.MapPut("/api/accounts/{id}", async (Guid id, AccountUpdateRequest request, BudgetDbContext db) =>
{
    var account = await db.Accounts.FindAsync(id);
    if (account is null) return Results.NotFound();

    account.Name = request.Name;
    account.UpdatedAt = DateTime.UtcNow;
    
    await db.SaveChangesAsync();
    return Results.Ok(account);
});

app.MapDelete("/api/accounts/{id}", async (Guid id, Guid? transferToAccountId, BudgetDbContext db) =>
{
    var account = await db.Accounts.FindAsync(id);
    if (account is null) return Results.NotFound();

    // Check if it's the only account
    var accountCount = await db.Accounts.CountAsync();
    if (accountCount <= 1)
        return Results.BadRequest(new { error = "Cannot delete the only account." });

    // Calculate current balance
    var transactions = await db.Transactions.Where(t => t.AccountId == id).ToListAsync();
    var balance = account.StartingBalance + transactions.Sum(t => t.Amount);

    // If balance exists, require transfer
    if (balance != 0 && transferToAccountId == null)
        return Results.BadRequest(new { error = $"Account has a balance of {balance:C}. Please specify a transfer account." });

    // Transfer balance if needed
    if (balance != 0 && transferToAccountId != null)
    {
        var transferAccount = await db.Accounts.FindAsync(transferToAccountId.Value);
        if (transferAccount is null)
            return Results.BadRequest(new { error = "Transfer account not found." });

        if (transferToAccountId == id)
            return Results.BadRequest(new { error = "Cannot transfer to the same account." });

        // Get a default category
        var category = await db.Categories.FirstOrDefaultAsync();
        if (category is null)
            return Results.BadRequest(new { error = "No categories available for transfer." });

        // Create proper transfer transactions (debit from closing account, credit to destination)
        var transferDate = DateTime.UtcNow;
        
        var fromTransaction = new Transaction
        {
            Id = Guid.NewGuid(),
            Amount = -balance,
            Date = transferDate,
            Description = $"Transfer to {transferAccount.Name} (Account closure)",
            AccountId = id,
            CategoryId = category.Id,
            TransactionType = TransactionType.Transfer,
            Source = TransactionSource.Web,
            CreatedAt = DateTime.UtcNow
        };

        var toTransaction = new Transaction
        {
            Id = Guid.NewGuid(),
            Amount = balance,
            Date = transferDate,
            Description = $"Transfer from {account.Name} (Account closure)",
            AccountId = transferToAccountId.Value,
            CategoryId = category.Id,
            TransactionType = TransactionType.Transfer,
            Source = TransactionSource.Web,
            CreatedAt = DateTime.UtcNow
        };

        db.Transactions.AddRange(fromTransaction, toTransaction);
    }

    db.Accounts.Remove(account);
    await db.SaveChangesAsync();
    return Results.Ok(new { message = "Account deleted successfully." });
});

// Categories
app.MapGet("/api/categories", async (BudgetDbContext db) =>
    await db.Categories.ToListAsync());

// Transactions
app.MapGet("/api/transactions", async (BudgetDbContext db) =>
    await db.Transactions.Include(t => t.Category).Include(t => t.Account).ToListAsync());

app.MapGet("/api/transactions/{id}", async (Guid id, BudgetDbContext db) =>
{
    var transaction = await db.Transactions
        .Include(t => t.Category)
        .Include(t => t.Account)
        .FirstOrDefaultAsync(t => t.Id == id);
    return transaction is not null ? Results.Ok(transaction) : Results.NotFound();
});

app.MapPost("/api/transactions", async (Transaction transaction, BudgetDbContext db) =>
{
    transaction.Id = Guid.NewGuid();
    transaction.CreatedAt = DateTime.UtcNow;
    db.Transactions.Add(transaction);
    await db.SaveChangesAsync();
    return Results.Created($"/api/transactions/{transaction.Id}", transaction);
});

app.MapPut("/api/transactions/{id}", async (Guid id, TransactionUpdateRequest request, BudgetDbContext db) =>
{
    var transaction = await db.Transactions.FindAsync(id);
    if (transaction is null) return Results.NotFound();

    transaction.Amount = request.Amount;
    transaction.Date = DateTime.SpecifyKind(request.Date, DateTimeKind.Utc);
    transaction.Description = request.Description;
    transaction.CategoryId = request.CategoryId;
    transaction.AccountId = request.AccountId;
    transaction.TransactionType = request.TransactionType;

    await db.SaveChangesAsync();
    return Results.Ok(transaction);
});

app.MapDelete("/api/transactions/{id}", async (Guid id, BudgetDbContext db) =>
{
    var transaction = await db.Transactions.FindAsync(id);
    if (transaction is null) return Results.NotFound();

    db.Transactions.Remove(transaction);
    await db.SaveChangesAsync();
    return Results.Ok(new { message = "Transaction deleted successfully." });
});

// Transfer
app.MapPost("/api/transfer", async (TransferRequest request, BudgetDbContext db) =>
{
    var from = new Transaction
    {
        Id = Guid.NewGuid(),
        Amount = -request.Amount,
        Date = request.Date,
        Description = $"Transfer to {request.ToAccountId}",
        AccountId = request.FromAccountId,
        CategoryId = request.CategoryId,
        TransactionType = TransactionType.Transfer,
        Source = TransactionSource.Web,
        CreatedAt = DateTime.UtcNow
    };
    
    var to = new Transaction
    {
        Id = Guid.NewGuid(),
        Amount = request.Amount,
        Date = request.Date,
        Description = $"Transfer from {request.FromAccountId}",
        AccountId = request.ToAccountId,
        CategoryId = request.CategoryId,
        TransactionType = TransactionType.Transfer,
        Source = TransactionSource.Web,
        CreatedAt = DateTime.UtcNow
    };
    
    db.Transactions.AddRange(from, to);
    await db.SaveChangesAsync();
    return Results.Ok(new { from, to });
});

// Dashboard
app.MapGet("/api/dashboard/summary", async (BudgetDbContext db) =>
{
    var accounts = await db.Accounts.ToListAsync();
    var transactions = await db.Transactions.ToListAsync();
    
    var balances = accounts.ToDictionary(
        a => a.Id,
        a => a.StartingBalance + transactions.Where(t => t.AccountId == a.Id).Sum(t => t.Amount)
    );
    
    var currentMonth = DateTime.UtcNow.Month;
    var currentYear = DateTime.UtcNow.Year;
    var monthlyTransactions = transactions.Where(t => t.Date.Month == currentMonth && t.Date.Year == currentYear);
    
    return new
    {
        Accounts = accounts.Select(a => new { a.Id, a.Name, Balance = balances[a.Id] }),
        MonthlyIncome = monthlyTransactions.Where(t => t.Amount > 0).Sum(t => t.Amount),
        MonthlyExpenses = Math.Abs(monthlyTransactions.Where(t => t.Amount < 0).Sum(t => t.Amount)),
        RecentTransactions = transactions.OrderByDescending(t => t.Date).Take(10)
    };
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

record TransferRequest(Guid FromAccountId, Guid ToAccountId, decimal Amount, DateTime Date, Guid CategoryId);
record AccountUpdateRequest(string Name);
record TransactionUpdateRequest(decimal Amount, DateTime Date, string Description, Guid CategoryId, Guid AccountId, TransactionType TransactionType);
