namespace FarmCentral.Domain.Entities;
public sealed class LivestockHeatRecord : Entity
{
    public Guid LivestockId { get; set; }
    public DateTimeOffset HeatStartAt { get; set; }
    public DateTimeOffset? HeatEndAt { get; set; }
    public string? ObservedSigns { get; set; }
    public int? CycleLengthMinDays { get; set; }
    public int? CycleLengthMaxDays { get; set; }
    public string? Notes { get; set; }
}
