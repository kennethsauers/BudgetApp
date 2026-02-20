using BudgetApp.Domain;
using System.Text.RegularExpressions;

namespace BudgetApp.WhatsApp;

public class MessageParser
{
    public ParsedCommand? Parse(string message)
    {
        message = message.ToLower().Trim();

        // Spent 45 groceries
        var spentMatch = Regex.Match(message, @"spent\s+(\d+\.?\d*)\s+(.+)");
        if (spentMatch.Success)
        {
            return new ParsedCommand
            {
                Type = CommandType.Expense,
                Amount = decimal.Parse(spentMatch.Groups[1].Value),
                Category = spentMatch.Groups[2].Value.Trim()
            };
        }

        // Got paid 3200 salary
        var incomeMatch = Regex.Match(message, @"got paid\s+(\d+\.?\d*)\s+(.+)");
        if (incomeMatch.Success)
        {
            return new ParsedCommand
            {
                Type = CommandType.Income,
                Amount = decimal.Parse(incomeMatch.Groups[1].Value),
                Category = incomeMatch.Groups[2].Value.Trim()
            };
        }

        // Transfer 500 savings
        var transferMatch = Regex.Match(message, @"transfer\s+(\d+\.?\d*)\s+(.+)");
        if (transferMatch.Success)
        {
            return new ParsedCommand
            {
                Type = CommandType.Transfer,
                Amount = decimal.Parse(transferMatch.Groups[1].Value),
                Category = transferMatch.Groups[2].Value.Trim()
            };
        }

        // Balance checking
        var balanceMatch = Regex.Match(message, @"balance\s+(.+)");
        if (balanceMatch.Success)
        {
            return new ParsedCommand
            {
                Type = CommandType.Balance,
                Category = balanceMatch.Groups[1].Value.Trim()
            };
        }

        return null;
    }
}

public class ParsedCommand
{
    public CommandType Type { get; set; }
    public decimal Amount { get; set; }
    public string Category { get; set; } = string.Empty;
}

public enum CommandType
{
    Expense,
    Income,
    Transfer,
    Balance
}
