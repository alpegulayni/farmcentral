namespace FarmCentral.Domain.Entities;

public enum LivestockType
{
    Cattle = 1,
    Goat = 2,
    Pig = 3,
    Poultry = 4,
    Fish = 5,
    Other = 99
}

public enum LivestockStatus
{
    Active = 1,
    Sold = 2,
    Deceased = 3,
    Transferred = 4
}

public sealed class Livestock : Entity
{
    private Livestock() { }

    public Livestock(string tagNumber, string name, LivestockType type, DateOnly? birthDate = null)
    {
        if (string.IsNullOrWhiteSpace(tagNumber))
            throw new ArgumentException("A tag number is required.", nameof(tagNumber));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("A name is required.", nameof(name));

        TagNumber = tagNumber.Trim();
        Name = name.Trim();
        Type = type;
        BirthDate = birthDate;
        Status = LivestockStatus.Active;
    }

    public string TagNumber { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public LivestockType Type { get; private set; }
    public DateOnly? BirthDate { get; private set; }
    public LivestockStatus Status { get; private set; }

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
        Status = status;
        MarkUpdated();
    }
}
