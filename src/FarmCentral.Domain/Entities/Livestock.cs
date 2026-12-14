namespace FarmCentral.Domain.Entities;

public enum LivestockType { Cattle = 1, Goat = 2, Pig = 3, Poultry = 4, Fish = 5, Sheep = 6, Horse = 7, Other = 99 }
public enum LivestockStatus { Active = 1, Sold = 2, Deceased = 3, Transferred = 4 }
public enum LivestockGender { Male = 1, Female = 2, Unknown = 3 }
public enum AcquisitionType { Unknown = 0, Purchased = 1, BornOnFarm = 2 }
public enum HealthStatus { Healthy = 1, Sick = 2, UnderTreatment = 3, Recovered = 4 }
public enum BreedingStatus { Available = 1, Pregnant = 2, Nursing = 3, Retired = 4 }

public sealed class Livestock : Entity
{
    private Livestock() { }

    // Kept for existing callers. New registrations should use the full constructor.
    public Livestock(string tagNumber, string name, LivestockType type, DateOnly? birthDate = null)
        : this(tagNumber, name, type, LivestockGender.Unknown, null, birthDate, null, null, null, LivestockStatus.Active, null)
    {
    }

    public Livestock(
        string tagNumber,
        string name,
        LivestockType type,
        LivestockGender gender,
        string? breed,
        DateOnly? birthDate,
        DateOnly? dateAcquired,
        decimal? acquisitionCost,
        decimal? currentWeight,
        LivestockStatus status = LivestockStatus.Active,
        string? notes = null)
    {
        if (string.IsNullOrWhiteSpace(tagNumber))
            throw new ArgumentException("A tag number is required.", nameof(tagNumber));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("A name is required.", nameof(name));
        if (!Enum.IsDefined(type))
            throw new ArgumentOutOfRangeException(nameof(type));
        if (!Enum.IsDefined(gender))
            throw new ArgumentOutOfRangeException(nameof(gender));
        if (!Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(status));
        if (acquisitionCost < 0)
            throw new ArgumentOutOfRangeException(nameof(acquisitionCost), "Acquisition cost cannot be negative.");
        if (currentWeight <= 0)
            throw new ArgumentOutOfRangeException(nameof(currentWeight), "Current weight must be greater than zero.");

        TagNumber = tagNumber.Trim();
        Name = name.Trim();
        Type = type;
        Gender = gender;
        Breed = NormalizeOptional(breed);
        BirthDate = birthDate;
        DateAcquired = dateAcquired;
        PurchaseDate = dateAcquired;
        PurchaseAmount = acquisitionCost;
        CurrentWeight = currentWeight;
        Status = status;
        Notes = NormalizeOptional(notes);
        AcquisitionType = acquisitionCost.HasValue ? AcquisitionType.Purchased : AcquisitionType.Unknown;
        HealthStatus = HealthStatus.Healthy;
    }

    public int DisplayNumber { get; private set; }
    public string TagNumber { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? MicrochipNumber { get; private set; }
    public string? PhotoUrl { get; private set; }
    public LivestockType Type { get; private set; }
    public string? Breed { get; private set; }
    public LivestockGender Gender { get; private set; }
    public DateOnly? BirthDate { get; private set; }
    public string? Color { get; private set; }
    public Guid? MotherId { get; private set; }
    public Guid? FatherId { get; private set; }
    public AcquisitionType AcquisitionType { get; private set; }
    public decimal? PurchaseAmount { get; private set; }
    public DateOnly? PurchaseDate { get; private set; }
    public string? PurchaseLocation { get; private set; }
    public string? SellerName { get; private set; }
    public decimal? CurrentWeight { get; private set; }
    public decimal? BodyConditionScore { get; private set; }
    public HealthStatus HealthStatus { get; private set; }
    public DateOnly? LastCheckupDate { get; private set; }
    public DateOnly? NextVaccinationDate { get; private set; }
    public bool IsBreedingAnimal { get; private set; }
    public BreedingStatus? BreedingStatus { get; private set; }
    public int? HeatCycleMinDays { get; private set; }
    public int? HeatCycleMaxDays { get; private set; }
    public string? PenNumber { get; private set; }
    public decimal? CurrentMarketValue { get; private set; }
    public LivestockStatus Status { get; private set; }
    public DateOnly? DateAcquired { get; private set; }
    public DateOnly? DateDeceased { get; private set; }
    public string? Notes { get; private set; }

    public void SetPhotoUrl(string? photoUrl)
    {
        PhotoUrl = string.IsNullOrWhiteSpace(photoUrl) ? null : photoUrl.Trim();
        MarkUpdated();
    }

    public void UpdateRegistrationDetails(
        string name,
        LivestockType type,
        LivestockGender gender,
        string? breed,
        DateOnly? birthDate,
        DateOnly? dateAcquired,
        decimal? acquisitionCost,
        decimal? currentWeight,
        string? notes)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("A name is required.", nameof(name));
        if (!Enum.IsDefined(type))
            throw new ArgumentOutOfRangeException(nameof(type));
        if (!Enum.IsDefined(gender))
            throw new ArgumentOutOfRangeException(nameof(gender));
        if (acquisitionCost < 0)
            throw new ArgumentOutOfRangeException(nameof(acquisitionCost), "Acquisition cost cannot be negative.");
        if (currentWeight <= 0)
            throw new ArgumentOutOfRangeException(nameof(currentWeight), "Current weight must be greater than zero.");

        Name = name.Trim();
        Type = type;
        Gender = gender;
        Breed = NormalizeOptional(breed);
        BirthDate = birthDate;
        DateAcquired = dateAcquired;
        PurchaseDate = dateAcquired;
        PurchaseAmount = acquisitionCost;
        CurrentWeight = currentWeight;
        Notes = NormalizeOptional(notes);
        MarkUpdated();
    }

    public void UpdateDetails(string name, DateOnly? birthDate)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("A name is required.", nameof(name));

        Name = name.Trim();
        BirthDate = birthDate;
        MarkUpdated();
    }

    public void ChangeStatus(LivestockStatus status)
    {
        if (!Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(status));

        Status = status;
        MarkUpdated();
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
