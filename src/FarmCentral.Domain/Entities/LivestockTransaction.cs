namespace FarmCentral.Domain.Entities;
public enum LivestockTransactionType { Purchase = 1, Sale = 2, Transfer = 3 }
public sealed class LivestockTransaction : Entity
{
    public Guid LivestockId { get; set; }
    public LivestockTransactionType TransactionType { get; set; }
    public DateOnly TransactionDate { get; set; }
    public decimal? Amount { get; set; }
    public bool IsVoided { get; set; }
    public string? Location { get; set; }
    public string? PartyName { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? Notes { get; set; }
}
