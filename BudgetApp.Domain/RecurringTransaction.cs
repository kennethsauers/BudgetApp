namespace BudgetApp.Domain;

public class RecurringTransaction
{
    public Guid Id { get; set; }
    public decimal Amount { get; set; }
    public RecurrenceFrequency Frequency { get; set; }
    public DateTime NextRunDate { get; set; }
    public Guid CategoryId { get; set; }
    public Guid AccountId { get; set; }
    public string Description { get; set; } = string.Empty;
    
    public Category? Category { get; set; }
    public Account? Account { get; set; }
}
