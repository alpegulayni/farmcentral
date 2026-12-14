namespace FarmCentral.Domain.Entities;
public enum DeliveryType { Normal = 1, Assisted = 2, Caesarean = 3, Unknown = 4 }
public sealed class LivestockBirthRecord : Entity
{
    public Guid MotherId { get; set; }
    public Guid? FatherId { get; set; }
    public DateOnly BirthDate { get; set; }
    public int NumberOfOffspring { get; set; }
    public int NumberOfLiveBirths { get; set; }
    public int NumberOfStillbirths { get; set; }
    public DeliveryType? DeliveryType { get; set; }
    public string? Notes { get; set; }
}
