using FarmCentral.Application.Abstractions;
using FarmCentral.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmCentral.Api.Controllers;

[ApiController]
[Route("api/v1/livestock")]
public sealed class LivestockController(IFarmCentralDbContext dbContext) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<LivestockResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<LivestockResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var animals = await dbContext.Livestock.AsNoTracking()
            .OrderBy(x => x.TagNumber)
            .Select(x => new LivestockResponse(
                x.Id, x.TagNumber, x.Name, x.Type.ToString(),
                x.BirthDate, x.Status.ToString()))
            .ToListAsync(cancellationToken);

        return Ok(animals);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<LivestockResponse>> GetById(
        Guid id, CancellationToken cancellationToken)
    {
        var animal = await dbContext.Livestock.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new LivestockResponse(
                x.Id, x.TagNumber, x.Name, x.Type.ToString(),
                x.BirthDate, x.Status.ToString()))
            .SingleOrDefaultAsync(cancellationToken);

        return animal is null ? NotFound() : Ok(animal);
    }

    [HttpPost]
    [ProducesResponseType(typeof(LivestockResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<LivestockResponse>> Create(
        CreateLivestockRequest request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<LivestockType>(request.Type, true, out var type))
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid livestock type",
                Detail = "Type must be Cattle, Goat, Pig, Poultry, Fish, or Other."
            });

        var animal = new Livestock(request.TagNumber, request.Name, type, request.BirthDate);
        dbContext.Livestock.Add(animal);
        await dbContext.SaveChangesAsync(cancellationToken);

        var response = new LivestockResponse(
            animal.Id, animal.TagNumber, animal.Name, animal.Type.ToString(),
            animal.BirthDate, animal.Status.ToString());

        return CreatedAtAction(nameof(GetById), new { id = animal.Id }, response);
    }
}

public sealed record CreateLivestockRequest(
    string TagNumber,
    string Name,
    string Type,
    DateOnly? BirthDate);

public sealed record LivestockResponse(
    Guid Id,
    string TagNumber,
    string Name,
    string Type,
    DateOnly? BirthDate,
    string Status);
