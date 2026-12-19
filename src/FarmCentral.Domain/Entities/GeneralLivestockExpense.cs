namespace FarmCentral.Domain.Entities;

public sealed class GeneralLivestockExpense : Entity
{
    public LivestockType LivestockType { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateOnly ExpenseDate { get; set; }
    public string? SupplierName { get; set; }
    public string? ReceiptNumber { get; set; }
    public string? Notes { get; set; }
}

public sealed class GeneralLivestockExpenseAllocation : Entity
{
    public Guid GeneralLivestockExpenseId { get; set; }
    public Guid LivestockId { get; set; }
    public decimal AllocatedAmount { get; set; }
    public DateTimeOffset AllocatedAt { get; set; } = DateTimeOffset.UtcNow;
    public string AllocationMethod { get; set; } = "Manual";
    public string? Notes { get; set; }
}
