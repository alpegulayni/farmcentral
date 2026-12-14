namespace FarmCentral.Domain.Entities;
public enum PreventiveTreatmentType { Vaccine = 1, Deworming = 2, Other = 3 }
public sealed class LivestockVaccination : Entity
{
    public Guid LivestockId { get; set; }
    public PreventiveTreatmentType TreatmentType { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public DateOnly DateAdministered { get; set; }
    public string? Dosage { get; set; }
    public string? AdministeredBy { get; set; }
    public string? BatchNumber { get; set; }
    public DateOnly? NextDueDate { get; set; }
    public string? Notes { get; set; }
}
