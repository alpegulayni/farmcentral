using FarmCentral.Application.Abstractions;
using FarmCentral.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmCentral.Api.Controllers;

[ApiController]
[Route("api/v1/livestock/{livestockId:guid}/feeding")]
public sealed class LivestockFeedingController(IFarmCentralDbContext db) : ControllerBase
{
    [HttpGet("records")]
    public async Task<ActionResult<IReadOnlyList<FeedingRecordResponse>>> GetRecords(
        Guid livestockId, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken cancellationToken)
    {
        if (!await db.Livestock.AnyAsync(x => x.Id == livestockId, cancellationToken))
            return NotFound("Livestock record was not found.");

        var query = db.LivestockFeedingRecords.AsNoTracking().Where(x => x.LivestockId == livestockId);
        if (from.HasValue) query = query.Where(x => x.FeedingDate >= from.Value);
        if (to.HasValue) query = query.Where(x => x.FeedingDate <= to.Value);

        var records = await query.OrderByDescending(x => x.FeedingDate).ThenBy(x => x.FeedingTime)
            .Select(x => new FeedingRecordResponse(x.Id, x.FeedingDate, x.FeedingTime,
                x.RecordType.ToString(), x.FeedName, x.Quantity, x.Unit, x.Caretaker, x.Notes))
            .ToListAsync(cancellationToken);
        return Ok(records);
    }

    [HttpPost("records")]
    public async Task<ActionResult<FeedingRecordResponse>> CreateRecord(
        Guid livestockId, CreateFeedingRecordRequest request, CancellationToken cancellationToken)
    {
        if (!await db.Livestock.AnyAsync(x => x.Id == livestockId, cancellationToken))
            return NotFound("Livestock record was not found.");
        if (string.IsNullOrWhiteSpace(request.FeedName))
            return BadRequest("Feed name is required.");
        if (request.Quantity <= 0)
            return BadRequest("Quantity must be greater than zero.");
        if (string.IsNullOrWhiteSpace(request.Unit))
            return BadRequest("Unit is required.");
        if (!Enum.TryParse<FeedingRecordType>(request.RecordType ?? nameof(FeedingRecordType.Completed), true, out var recordType) ||
            !Enum.IsDefined(recordType))
            return BadRequest("Invalid feeding record type.");

        var record = new LivestockFeedingRecord
        {
            LivestockId = livestockId,
            FeedingDate = request.FeedingDate,
            FeedingTime = request.FeedingTime,
            RecordType = recordType,
            FeedName = request.FeedName.Trim(),
            Quantity = request.Quantity,
            Unit = request.Unit.Trim(),
            Caretaker = Normalize(request.Caretaker),
            Notes = Normalize(request.Notes)
        };
        db.LivestockFeedingRecords.Add(record);
        await db.SaveChangesAsync(cancellationToken);

        var response = new FeedingRecordResponse(record.Id, record.FeedingDate, record.FeedingTime,
            record.RecordType.ToString(), record.FeedName, record.Quantity, record.Unit, record.Caretaker, record.Notes);
        return CreatedAtAction(nameof(GetRecords), new { livestockId }, response);
    }

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

public sealed record CreateFeedingRecordRequest(
    DateOnly FeedingDate, TimeOnly FeedingTime, string? RecordType, string FeedName,
    decimal Quantity, string Unit, string? Caretaker, string? Notes);

public sealed record FeedingRecordResponse(
    Guid Id, DateOnly FeedingDate, TimeOnly FeedingTime, string RecordType, string FeedName,
    decimal Quantity, string Unit, string? Caretaker, string? Notes);
