namespace BudgetApp.Domain;

public class Transaction
{
    public Guid Id { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public Guid AccountId { get; set; }
    public TransactionType TransactionType { get; set; }
    public TransactionSource Source { get; set; }
    public DateTime CreatedAt { get; set; }
    
    public Category? Category { get; set; }
    public Account? Account { get; set; }
}
