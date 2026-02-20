# Personal Budgeting System

A single-user personal budgeting application built with .NET Aspire, Blazor Server, Entity Framework Core, and WhatsApp integration.

## Architecture

- **BudgetApp.Domain**: Core business models (Account, Transaction, Category, etc.)
- **BudgetApp.Infrastructure**: EF Core persistence with PostgreSQL
- **BudgetApp.Api**: Minimal API backend for transactions and accounts
- **BudgetApp.Web**: Blazor Server UI for dashboard and transaction management
- **BudgetApp.WhatsApp**: Webhook service for WhatsApp natural language commands
- **BudgetApp.Mcp**: MCP-compatible tool interface for AI integration
- **BudgetApp.Worker**: Background service for recurring transactions
- **BudgetApp.AppHost**: .NET Aspire orchestration

## Features

- Track income and expenses across multiple accounts
- Manage budgets by category
- Add transactions via web UI or WhatsApp messages
- Recurring transactions (salary, subscriptions)
- Dashboard with account balances and monthly summaries
- MCP tools for AI-powered budgeting operations

## Getting Started

### Prerequisites

- .NET 10 SDK
- Docker (for PostgreSQL via Aspire)

### Running the Application

```bash
dotnet run --project BudgetApp.AppHost
```

This will start all services via .NET Aspire:
- PostgreSQL database
- API service
- Blazor Web UI
- WhatsApp webhook service
- MCP service
- Background worker

Access the Aspire dashboard to view all running services and their endpoints.

## WhatsApp Commands

Send natural language messages:
- `Spent 45 groceries` - Add expense
- `Got paid 3200 salary` - Add income
- `Transfer 500 savings` - Transfer between accounts
- `Balance checking` - Check account balance

## MCP Tools

Available tools for AI integration:
- `add_transaction` - Add income/expense
- `get_balance` - Get account balance
- `get_month_summary` - Monthly income/expense summary
- `get_category_status` - Budget progress by category
- `list_accounts` - List all accounts

## Database

PostgreSQL is managed by Aspire. Connection string is automatically configured.

## Development

To add migrations:
```bash
dotnet ef migrations add InitialCreate --project BudgetApp.Infrastructure --startup-project BudgetApp.Api
dotnet ef database update --project BudgetApp.Infrastructure --startup-project BudgetApp.Api
```
