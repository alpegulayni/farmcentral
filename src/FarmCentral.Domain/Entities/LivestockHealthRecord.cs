namespace FarmCentral.Domain.Entities;
public enum HealthRecordStatus { Open = 1, Recovering = 2, Resolved = 3 }
public sealed class LivestockHealthRecord : Entity
{
    public Guid LivestockId { get; set; }
    public DateTimeOffset RecordDate { get; set; }
    public string HealthIssue { get; set; } = string.Empty;
    public string? Symptoms { get; set; }
    public string? Diagnosis { get; set; }
    public string? Treatment { get; set; }
    public string? Medication { get; set; }
    public string? Dosage { get; set; }
    public string? Veterinarian { get; set; }
    public DateOnly? FollowUpDate { get; set; }
    public HealthRecordStatus Status { get; set; } = HealthRecordStatus.Open;
    public string? Notes { get; set; }
}
