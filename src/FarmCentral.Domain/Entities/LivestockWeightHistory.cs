namespace FarmCentral.Domain.Entities;
public sealed class LivestockWeightHistory : Entity
{
    public Guid LivestockId { get; set; }
    public decimal Weight { get; set; }
    public DateTimeOffset RecordedAt { get; set; }
    public string? Notes { get; set; }
}
