using FarmCentral.Application.Abstractions;
using FarmCentral.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmCentral.Api.Controllers;

[ApiController]
[Route("api/v1/reproduction")]
public sealed class LivestockReproductionController(IFarmCentralDbContext db) : ControllerBase
{
    [HttpGet("heat-records")]
    public async Task<ActionResult<IReadOnlyList<HeatRecordResponse>>> GetHeatRecords(
        [FromQuery] Guid? livestockId, CancellationToken cancellationToken)
    {
        var query = db.LivestockHeatRecords.AsNoTracking();
        if (livestockId.HasValue) query = query.Where(x => x.LivestockId == livestockId.Value);
        var records = await query.OrderByDescending(x => x.HeatStartAt)
            .Select(x => new HeatRecordResponse(x.Id, x.LivestockId, x.HeatStartAt, x.HeatEndAt,
                x.ObservedSigns, x.CycleLengthMinDays, x.CycleLengthMaxDays, x.Notes))
            .ToListAsync(cancellationToken);
        return Ok(records);
    }

    [HttpPost("heat-records")]
    public async Task<ActionResult<HeatRecordResponse>> CreateHeatRecord(
        CreateHeatRecordRequest request, CancellationToken cancellationToken)
    {
        if (!await db.Livestock.AnyAsync(x => x.Id == request.LivestockId, cancellationToken))
            return NotFound("Livestock record was not found.");
        if (request.HeatEndAt.HasValue && request.HeatEndAt < request.HeatStartAt)
            return BadRequest("Heat end time cannot be earlier than heat start time.");
        if (request.CycleLengthMinDays is <= 0 || request.CycleLengthMaxDays is <= 0 ||
            (request.CycleLengthMinDays.HasValue && request.CycleLengthMaxDays.HasValue &&
             request.CycleLengthMinDays > request.CycleLengthMaxDays))
            return BadRequest("Cycle length range is invalid.");

        var record = new LivestockHeatRecord
        {
            LivestockId = request.LivestockId,
            HeatStartAt = request.HeatStartAt,
            HeatEndAt = request.HeatEndAt,
            ObservedSigns = Normalize(request.ObservedSigns),
            CycleLengthMinDays = request.CycleLengthMinDays,
            CycleLengthMaxDays = request.CycleLengthMaxDays,
            Notes = Normalize(request.Notes)
        };
        db.LivestockHeatRecords.Add(record);
        await db.SaveChangesAsync(cancellationToken);
        var response = new HeatRecordResponse(record.Id, record.LivestockId, record.HeatStartAt,
            record.HeatEndAt, record.ObservedSigns, record.CycleLengthMinDays,
            record.CycleLengthMaxDays, record.Notes);
        return CreatedAtAction(nameof(GetHeatRecords), new { livestockId = record.LivestockId }, response);
    }

    [HttpGet("breeding-records")]
    public async Task<ActionResult<IReadOnlyList<BreedingRecordResponse>>> GetBreedingRecords(
        [FromQuery] Guid? femaleLivestockId, CancellationToken cancellationToken)
    {
        var query = db.LivestockBreedingRecords.AsNoTracking();
        if (femaleLivestockId.HasValue) query = query.Where(x => x.FemaleLivestockId == femaleLivestockId.Value);
        var records = await query.OrderByDescending(x => x.BreedingDate)
            .Select(x => new BreedingRecordResponse(x.Id, x.FemaleLivestockId, x.MaleLivestockId,
                x.BreedingDate, x.BreedingMethod.ToString(), x.ExpectedDeliveryDate,
                x.ActualDeliveryDate, x.PregnancyStatus.ToString(), x.Notes))
            .ToListAsync(cancellationToken);
        return Ok(records);
    }

    [HttpPost("breeding-records")]
    public async Task<ActionResult<BreedingRecordResponse>> CreateBreedingRecord(
        CreateBreedingRecordRequest request, CancellationToken cancellationToken)
    {
        if (!await db.Livestock.AnyAsync(x => x.Id == request.FemaleLivestockId && x.Gender == LivestockGender.Female, cancellationToken))
            return BadRequest("A valid female livestock record is required.");
        if (request.MaleLivestockId.HasValue &&
            !await db.Livestock.AnyAsync(x => x.Id == request.MaleLivestockId && x.Gender == LivestockGender.Male, cancellationToken))
            return BadRequest("The selected male livestock record is invalid.");
        if (!Enum.TryParse<BreedingMethod>(request.BreedingMethod, true, out var method) || !Enum.IsDefined(method))
            return BadRequest("Invalid breeding method.");
        if (!Enum.TryParse<PregnancyStatus>(request.PregnancyStatus ?? nameof(PregnancyStatus.Pending), true, out var pregnancyStatus) || !Enum.IsDefined(pregnancyStatus))
            return BadRequest("Invalid pregnancy status.");

        var record = new LivestockBreedingRecord
        {
            FemaleLivestockId = request.FemaleLivestockId,
            MaleLivestockId = request.MaleLivestockId,
            BreedingDate = request.BreedingDate,
            BreedingMethod = method,
            ExpectedDeliveryDate = request.ExpectedDeliveryDate,
            ActualDeliveryDate = request.ActualDeliveryDate,
            PregnancyStatus = pregnancyStatus,
            Notes = Normalize(request.Notes)
        };
        db.LivestockBreedingRecords.Add(record);
        await db.SaveChangesAsync(cancellationToken);
        var response = new BreedingRecordResponse(record.Id, record.FemaleLivestockId, record.MaleLivestockId,
            record.BreedingDate, record.BreedingMethod.ToString(), record.ExpectedDeliveryDate,
            record.ActualDeliveryDate, record.PregnancyStatus.ToString(), record.Notes);
        return CreatedAtAction(nameof(GetBreedingRecords), new { femaleLivestockId = record.FemaleLivestockId }, response);
    }

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

public sealed record CreateHeatRecordRequest(Guid LivestockId, DateTimeOffset HeatStartAt,
    DateTimeOffset? HeatEndAt, string? ObservedSigns, int? CycleLengthMinDays,
    int? CycleLengthMaxDays, string? Notes);
public sealed record HeatRecordResponse(Guid Id, Guid LivestockId, DateTimeOffset HeatStartAt,
    DateTimeOffset? HeatEndAt, string? ObservedSigns, int? CycleLengthMinDays,
    int? CycleLengthMaxDays, string? Notes);
public sealed record CreateBreedingRecordRequest(Guid FemaleLivestockId, Guid? MaleLivestockId,
    DateOnly BreedingDate, string BreedingMethod, DateOnly? ExpectedDeliveryDate,
    DateOnly? ActualDeliveryDate, string? PregnancyStatus, string? Notes);
public sealed record BreedingRecordResponse(Guid Id, Guid FemaleLivestockId, Guid? MaleLivestockId,
    DateOnly BreedingDate, string BreedingMethod, DateOnly? ExpectedDeliveryDate,
    DateOnly? ActualDeliveryDate, string PregnancyStatus, string? Notes);
