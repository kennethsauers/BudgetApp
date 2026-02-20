namespace BudgetApp.Domain;

public enum AccountType
{
    Checking,
    Savings,
    CreditCard,
    Cash
}

public enum TransactionType
{
    Expense,
    Income,
    Transfer
}

public enum CategoryType
{
    Income,
    Expense
}

public enum TransactionSource
{
    Web,
    WhatsApp,
    MCP
}

public enum RecurrenceFrequency
{
    Monthly,
    Weekly
}
