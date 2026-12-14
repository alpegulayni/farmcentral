using FarmCentral.Application.Abstractions;
using FarmCentral.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmCentral.Api.Controllers;

[ApiController]
[Route("api/v1/livestock/{livestockId:guid}/health")]
public sealed class LivestockHealthController(IFarmCentralDbContext db) : ControllerBase
{
    [HttpGet("records")]
    [ProducesResponseType(typeof(IReadOnlyList<HealthRecordResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<HealthRecordResponse>>> GetHealthRecords(Guid livestockId, CancellationToken cancellationToken)
    {
        if (!await db.Livestock.AnyAsync(x => x.Id == livestockId, cancellationToken))
            return NotFound("Livestock record was not found.");

        var records = await db.LivestockHealthRecords.AsNoTracking()
            .Where(x => x.LivestockId == livestockId)
            .OrderByDescending(x => x.RecordDate)
            .Select(x => new HealthRecordResponse(x.Id, x.RecordDate, x.HealthIssue, x.Symptoms,
                x.Diagnosis, x.Treatment, x.Medication, x.Dosage, x.Veterinarian,
                x.FollowUpDate, x.Status.ToString(), x.Notes))
            .ToListAsync(cancellationToken);

        return Ok(records);
    }

    [HttpPost("records")]
    [ProducesResponseType(typeof(HealthRecordResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<HealthRecordResponse>> CreateHealthRecord(
        Guid livestockId, CreateHealthRecordRequest request, CancellationToken cancellationToken)
    {
        if (!await db.Livestock.AnyAsync(x => x.Id == livestockId, cancellationToken))
            return NotFound("Livestock record was not found.");
        if (string.IsNullOrWhiteSpace(request.HealthIssue))
            return BadRequest("Health issue is required.");
        if (!Enum.TryParse<HealthRecordStatus>(request.Status ?? nameof(HealthRecordStatus.Open), true, out var status) ||
            !Enum.IsDefined(status))
            return BadRequest("Invalid health record status.");

        var record = new LivestockHealthRecord
        {
            LivestockId = livestockId,
            RecordDate = request.RecordDate ?? DateTimeOffset.UtcNow,
            HealthIssue = request.HealthIssue.Trim(),
            Symptoms = Normalize(request.Symptoms),
            Diagnosis = Normalize(request.Diagnosis),
            Treatment = Normalize(request.Treatment),
            Medication = Normalize(request.Medication),
            Dosage = Normalize(request.Dosage),
            Veterinarian = Normalize(request.Veterinarian),
            FollowUpDate = request.FollowUpDate,
            Status = status,
            Notes = Normalize(request.Notes)
        };

        db.LivestockHealthRecords.Add(record);
        await db.SaveChangesAsync(cancellationToken);

        var response = new HealthRecordResponse(record.Id, record.RecordDate, record.HealthIssue,
            record.Symptoms, record.Diagnosis, record.Treatment, record.Medication, record.Dosage,
            record.Veterinarian, record.FollowUpDate, record.Status.ToString(), record.Notes);

        return CreatedAtAction(nameof(GetHealthRecords), new { livestockId }, response);
    }

    [HttpGet("preventive-treatments")]
    [ProducesResponseType(typeof(IReadOnlyList<PreventiveTreatmentResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PreventiveTreatmentResponse>>> GetPreventiveTreatments(
        Guid livestockId, CancellationToken cancellationToken)
    {
        if (!await db.Livestock.AnyAsync(x => x.Id == livestockId, cancellationToken))
            return NotFound("Livestock record was not found.");

        var treatments = await db.LivestockVaccinations.AsNoTracking()
            .Where(x => x.LivestockId == livestockId)
            .OrderByDescending(x => x.DateAdministered)
            .Select(x => new PreventiveTreatmentResponse(x.Id, x.TreatmentType.ToString(),
                x.ProductName, x.DateAdministered, x.Dosage, x.AdministeredBy,
                x.BatchNumber, x.NextDueDate, x.Notes))
            .ToListAsync(cancellationToken);

        return Ok(treatments);
    }

    [HttpPost("preventive-treatments")]
    [ProducesResponseType(typeof(PreventiveTreatmentResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<PreventiveTreatmentResponse>> CreatePreventiveTreatment(
        Guid livestockId, CreatePreventiveTreatmentRequest request, CancellationToken cancellationToken)
    {
        if (!await db.Livestock.AnyAsync(x => x.Id == livestockId, cancellationToken))
            return NotFound("Livestock record was not found.");
        if (string.IsNullOrWhiteSpace(request.ProductName))
            return BadRequest("Product name is required.");
        if (!Enum.TryParse<PreventiveTreatmentType>(request.TreatmentType, true, out var treatmentType) ||
            !Enum.IsDefined(treatmentType))
            return BadRequest("Invalid preventive treatment type.");

        var treatment = new LivestockVaccination
        {
            LivestockId = livestockId,
            TreatmentType = treatmentType,
            ProductName = request.ProductName.Trim(),
            DateAdministered = request.DateAdministered,
            Dosage = Normalize(request.Dosage),
            AdministeredBy = Normalize(request.AdministeredBy),
            BatchNumber = Normalize(request.BatchNumber),
            NextDueDate = request.NextDueDate,
            Notes = Normalize(request.Notes)
        };

        db.LivestockVaccinations.Add(treatment);
        await db.SaveChangesAsync(cancellationToken);

        var response = new PreventiveTreatmentResponse(treatment.Id, treatment.TreatmentType.ToString(),
            treatment.ProductName, treatment.DateAdministered, treatment.Dosage,
            treatment.AdministeredBy, treatment.BatchNumber, treatment.NextDueDate, treatment.Notes);

        return CreatedAtAction(nameof(GetPreventiveTreatments), new { livestockId }, response);
    }

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

public sealed record CreateHealthRecordRequest(
    string HealthIssue,
    DateTimeOffset? RecordDate,
    string? Symptoms,
    string? Diagnosis,
    string? Treatment,
    string? Medication,
    string? Dosage,
    string? Veterinarian,
    DateOnly? FollowUpDate,
    string? Status,
    string? Notes);

public sealed record HealthRecordResponse(
    Guid Id,
    DateTimeOffset RecordDate,
    string HealthIssue,
    string? Symptoms,
    string? Diagnosis,
    string? Treatment,
    string? Medication,
    string? Dosage,
    string? Veterinarian,
    DateOnly? FollowUpDate,
    string Status,
    string? Notes);

public sealed record CreatePreventiveTreatmentRequest(
    string TreatmentType,
    string ProductName,
    DateOnly DateAdministered,
    string? Dosage,
    string? AdministeredBy,
    string? BatchNumber,
    DateOnly? NextDueDate,
    string? Notes);

public sealed record PreventiveTreatmentResponse(
    Guid Id,
    string TreatmentType,
    string ProductName,
    DateOnly DateAdministered,
    string? Dosage,
    string? AdministeredBy,
    string? BatchNumber,
    DateOnly? NextDueDate,
    string? Notes);
