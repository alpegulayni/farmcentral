using FarmCentral.Application.Livestock.Commands.CreateLivestock;
using FarmCentral.Application.Livestock.Models;
using FarmCentral.Application.Livestock.Queries.GetLivestock;
using FarmCentral.Application.Livestock.Queries.GetLivestockById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FarmCentral.Api.Controllers;

[ApiController]
[Route("api/v1/livestock")]
public sealed class LivestockController(ISender sender) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<LivestockDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<LivestockDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetLivestockQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(LivestockDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LivestockDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetLivestockByIdQuery(id), cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(LivestockDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<LivestockDto>> Create(
        CreateLivestockRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateLivestockCommand(
            request.TagNumber,
            request.Name,
            request.Type,
            request.BirthDate);

        var result = await sender.Send(command, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }
}

public sealed record CreateLivestockRequest(
    string TagNumber,
    string Name,
    string Type,
    DateOnly? BirthDate);
