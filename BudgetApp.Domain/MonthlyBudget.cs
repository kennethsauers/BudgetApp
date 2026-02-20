namespace BudgetApp.Domain;

public class MonthlyBudget
{
    public Guid Id { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
    public Guid CategoryId { get; set; }
    public decimal BudgetAmount { get; set; }
    
    public Category? Category { get; set; }
}
