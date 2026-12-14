namespace FarmCentral.Domain.Entities;
public enum BreedingMethod { Natural = 1, ArtificialInsemination = 2 }
public enum PregnancyStatus { Pending = 1, Confirmed = 2, Failed = 3, Delivered = 4 }
public sealed class LivestockBreedingRecord : Entity
{
    public Guid FemaleLivestockId { get; set; }
    public Guid? MaleLivestockId { get; set; }
    public DateOnly BreedingDate { get; set; }
    public BreedingMethod BreedingMethod { get; set; }
    public DateOnly? ExpectedDeliveryDate { get; set; }
    public DateOnly? ActualDeliveryDate { get; set; }
    public PregnancyStatus PregnancyStatus { get; set; } = PregnancyStatus.Pending;
    public string? Notes { get; set; }
}
