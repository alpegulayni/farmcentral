namespace FarmCentral.Domain.Entities;

public sealed class LivestockIncomeCalculation : Entity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTimeOffset CalculatedAt { get; set; } = DateTimeOffset.UtcNow;
    public int SalesCount { get; set; }
    public int AnimalCount { get; set; }
    public decimal Revenue { get; set; }
    public decimal Costs { get; set; }
    public decimal NetIncome { get; set; }
    public string SelectedSaleIdsJson { get; set; } = "[]";
    public string? FiltersJson { get; set; }
}