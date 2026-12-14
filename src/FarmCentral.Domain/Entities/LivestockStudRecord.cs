namespace FarmCentral.Domain.Entities;
public sealed class LivestockStudRecord : Entity
{
    public Guid FemaleLivestockId { get; set; }
    public Guid? StudLivestockId { get; set; }
    public string? ExternalStudName { get; set; }
    public string? StudOwnerName { get; set; }
    public string? StudBreed { get; set; }
    public DateOnly ServiceDate { get; set; }
    public BreedingMethod BreedingMethod { get; set; }
    public decimal? StudFee { get; set; }
    public bool? PregnancyConfirmed { get; set; }
    public DateOnly? ConfirmationDate { get; set; }
    public string? Notes { get; set; }
}
