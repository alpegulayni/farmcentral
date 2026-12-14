namespace FarmCentral.Domain.Entities;
public enum LivestockExpenseCategory { Feed = 1, Medicine = 2, Veterinary = 3, Breeding = 4, Other = 99 }
public sealed class LivestockExpense : Entity
{
    public Guid LivestockId { get; set; }
    public LivestockExpenseCategory ExpenseCategory { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateOnly ExpenseDate { get; set; }
    public string? SupplierName { get; set; }
    public string? ReceiptNumber { get; set; }
    public string? Notes { get; set; }
}
