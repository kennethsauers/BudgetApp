# Quick Start Guide

## Prerequisites

1. Install .NET 10 SDK
2. Install Docker Desktop (for PostgreSQL)

## First Time Setup

### 1. Install EF Core Tools

```bash
dotnet tool install --global dotnet-ef
```

### 2. Create Database Migration

```bash
dotnet ef migrations add InitialCreate --project BudgetApp.Infrastructure --startup-project BudgetApp.Api
```

### 3. Run the Application

```bash
dotnet run --project BudgetApp.AppHost
```

This will:
- Start PostgreSQL in Docker
- Apply database migrations
- Start all services (API, Web, WhatsApp, MCP, Worker)
- Open the Aspire dashboard

### 4. Access the Application

- **Aspire Dashboard**: Automatically opens in browser
- **Blazor Web UI**: Check Aspire dashboard for the Web service URL
- **API**: Check Aspire dashboard for the API service URL

## Seeding Sample Data

The application will automatically seed sample accounts and categories on first run:
- Checking account ($1,000)
- Savings account ($5,000)
- Categories: Groceries, Gas, Rent, Salary, Entertainment

## Using the Application

### Web UI

1. Navigate to Dashboard to view accounts and transactions
2. Click "Add Transaction" to create income/expense entries
3. View monthly summaries and recent transactions

### WhatsApp Integration

Configure your WhatsApp Business webhook to point to:
```
POST http://your-server/webhook/whatsapp
```

Send messages like:
- "Spent 45 groceries"
- "Got paid 3200 salary"
- "Balance checking"

### MCP Tools

The MCP service exposes tools at `/mcp/*` endpoints:
- `/mcp/add_transaction` - Add transactions
- `/mcp/get_balance` - Get account balance
- `/mcp/get_month_summary` - Monthly summary
- `/mcp/get_category_status` - Category budget status
- `/mcp/list_accounts` - List all accounts

## Troubleshooting

### Database Connection Issues

If you see connection errors, ensure Docker is running and PostgreSQL container is healthy.

### Port Conflicts

Aspire will automatically assign ports. Check the Aspire dashboard for actual service URLs.

### Migration Issues

If migrations fail, try:
```bash
dotnet ef database drop --project BudgetApp.Infrastructure --startup-project BudgetApp.Api
dotnet ef database update --project BudgetApp.Infrastructure --startup-project BudgetApp.Api
```

## Next Steps

1. Customize categories and accounts
2. Set up monthly budgets
3. Configure recurring transactions
4. Integrate with WhatsApp Business API
5. Connect AI tools via MCP interface
