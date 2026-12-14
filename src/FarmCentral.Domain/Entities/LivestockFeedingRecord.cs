namespace FarmCentral.Domain.Entities;

public enum FeedingRecordType { Scheduled = 1, Completed = 2 }

public sealed class LivestockFeedingRecord : Entity
{
    public Guid LivestockId { get; set; }
    public DateOnly FeedingDate { get; set; }
    public TimeOnly FeedingTime { get; set; }
    public FeedingRecordType RecordType { get; set; } = FeedingRecordType.Scheduled;
    public string FeedName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = "kg";
    public string? Caretaker { get; set; }
    public string? Notes { get; set; }
}
