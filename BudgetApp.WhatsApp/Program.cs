using BudgetApp.Domain;
using BudgetApp.Infrastructure;
using BudgetApp.WhatsApp;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<BudgetDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("BudgetDb")));
builder.Services.AddSingleton<MessageParser>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// WhatsApp webhook
app.MapPost("/webhook/whatsapp", async (WhatsAppMessage message, MessageParser parser, BudgetDbContext db) =>
{
    var command = parser.Parse(message.Text);
    if (command == null)
        return Results.Ok(new { reply = "Sorry, I didn't understand that command." });

    switch (command.Type)
    {
        case CommandType.Expense:
        case CommandType.Income:
            var category = await db.Categories.FirstOrDefaultAsync(c => c.Name.ToLower() == command.Category.ToLower());
            var account = await db.Accounts.FirstOrDefaultAsync();
            
            if (category == null || account == null)
                return Results.Ok(new { reply = "Category or account not found." });

            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                Amount = command.Type == CommandType.Expense ? -command.Amount : command.Amount,
                Date = DateTime.UtcNow,
                Description = $"WhatsApp: {command.Category}",
                CategoryId = category.Id,
                AccountId = account.Id,
                TransactionType = command.Type == CommandType.Expense ? TransactionType.Expense : TransactionType.Income,
                Source = TransactionSource.WhatsApp,
                CreatedAt = DateTime.UtcNow
            };
            
            db.Transactions.Add(transaction);
            await db.SaveChangesAsync();
            
            return Results.Ok(new { reply = $"Added {command.Type}: {command.Amount:C}" });
            
        case CommandType.Balance:
            var acc = await db.Accounts.FirstOrDefaultAsync(a => a.Name.ToLower().Contains(command.Category.ToLower()));
            if (acc == null)
                return Results.Ok(new { reply = "Account not found." });
                
            var transactions = await db.Transactions.Where(t => t.AccountId == acc.Id).ToListAsync();
            var balance = acc.StartingBalance + transactions.Sum(t => t.Amount);
            
            return Results.Ok(new { reply = $"{acc.Name} balance: {balance:C}" });
    }

    return Results.Ok(new { reply = "Command processed." });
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

record WhatsAppMessage(string Text);
