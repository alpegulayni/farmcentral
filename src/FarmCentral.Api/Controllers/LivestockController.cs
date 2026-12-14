using FarmCentral.Application.Livestock.Commands.ChangeLivestockStatus;
using FarmCentral.Application.Livestock.Commands.CreateLivestock;
using FarmCentral.Application.Livestock.Commands.DeleteLivestock;
using FarmCentral.Application.Livestock.Commands.UpdateLivestock;
using FarmCentral.Application.Livestock.Models;
using FarmCentral.Application.Livestock.Queries.GetLivestock;
using FarmCentral.Application.Livestock.Queries.GetLivestockById;
using FarmCentral.Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using FarmCentral.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FarmCentral.Api.Controllers;

[ApiController]
[Route("api/v1/livestock")]
public sealed class LivestockController(ISender sender, IFarmCentralDbContext db, ILivestockPhotoStorage photoStorage) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<LivestockDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<LivestockDto>>> GetAll(
        [FromQuery] string? search, [FromQuery] string? type, [FromQuery] string? status,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(new GetLivestockQuery(search, type, status, page, pageSize), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(LivestockDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LivestockDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetLivestockByIdQuery(id), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(LivestockDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<LivestockDto>> Create(CreateLivestockRequest request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<LivestockType>(request.Type, true, out var type) || !Enum.IsDefined(type))
            return BadRequest("Invalid livestock type.");
        if (!Enum.TryParse<LivestockGender>(request.Gender, true, out var gender) || !Enum.IsDefined(gender))
            return BadRequest("Invalid livestock gender.");
        var status = LivestockStatus.Active;
        if (!string.IsNullOrWhiteSpace(request.Status) &&
            (!Enum.TryParse(request.Status, true, out status) || !Enum.IsDefined(status)))
            return BadRequest("Invalid livestock status.");

        var result = await sender.Send(new CreateLivestockCommand(
            request.TagNumber, request.Name, type, gender, request.Breed, request.BirthDate,
            request.DateAcquired, request.AcquisitionCost, request.CurrentWeight, status, request.Notes), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(LivestockDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LivestockDto>> Update(Guid id, UpdateLivestockRequest request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<LivestockType>(request.Type, true, out var type) || !Enum.IsDefined(type))
            return BadRequest("Invalid livestock type.");
        if (!Enum.TryParse<LivestockGender>(request.Gender, true, out var gender) || !Enum.IsDefined(gender))
            return BadRequest("Invalid livestock gender.");
        var result = await sender.Send(new UpdateLivestockCommand(id, request.Name, type, gender,
            request.Breed, request.BirthDate, request.DateAcquired, request.AcquisitionCost,
            request.CurrentWeight, request.Notes), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }


    [HttpPost("{id:guid}/photo")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UploadPhoto(Guid id, IFormFile file, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
            return BadRequest("A photo file is required.");
        if (file.Length > 5 * 1024 * 1024)
            return BadRequest("Photo must be 5 MB or smaller.");

        var (contentType, extension) = file.ContentType.ToLowerInvariant() switch
        {
            "image/jpeg" => ("image/jpeg", ".jpg"),
            "image/png" => ("image/png", ".png"),
            "image/webp" => ("image/webp", ".webp"),
            _ => (null, null)
        };
        if (contentType is null || extension is null)
            return BadRequest("Only JPEG, PNG, and WebP images are supported.");

        var animal = await db.Livestock.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (animal is null)
            return NotFound();

        var previousKey = animal.PhotoUrl;
        await using var stream = file.OpenReadStream();
        var newKey = await photoStorage.UploadAsync(id, stream, contentType, extension, cancellationToken);
        try
        {
            animal.SetPhotoUrl(newKey);
            await db.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await photoStorage.DeleteAsync(newKey, cancellationToken);
            throw;
        }

        if (!string.IsNullOrWhiteSpace(previousKey))
            await photoStorage.DeleteAsync(previousKey, cancellationToken);

        return NoContent();
    }

    [HttpGet("{id:guid}/photo")]
    [ProducesResponseType(StatusCodes.Status302Found)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPhoto(Guid id, CancellationToken cancellationToken)
    {
        var objectKey = await db.Livestock.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => x.PhotoUrl)
            .FirstOrDefaultAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(objectKey))
            return NotFound();

        var url = await photoStorage.GetReadUrlAsync(objectKey, cancellationToken);
        return Redirect(url);
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> ChangeStatus(Guid id, ChangeLivestockStatusRequest request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<LivestockStatus>(request.Status, true, out var status) || !Enum.IsDefined(status))
            return BadRequest("Invalid livestock status.");
        var updated = await sender.Send(new ChangeLivestockStatusCommand(id, status), cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await sender.Send(new DeleteLivestockCommand(id), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}

public sealed record CreateLivestockRequest(string TagNumber, string Name, string Type, string Gender,
    string? Breed, DateOnly? BirthDate, DateOnly? DateAcquired, decimal? AcquisitionCost,
    decimal? CurrentWeight, string? Status, string? Notes);
public sealed record UpdateLivestockRequest(string Name, string Type, string Gender,
    string? Breed, DateOnly? BirthDate, DateOnly? DateAcquired, decimal? AcquisitionCost,
    decimal? CurrentWeight, string? Notes);
public sealed record ChangeLivestockStatusRequest(string Status);
