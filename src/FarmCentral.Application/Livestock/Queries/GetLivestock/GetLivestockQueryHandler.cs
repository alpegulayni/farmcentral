using FarmCentral.Application.Abstractions;
using FarmCentral.Application.Livestock.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FarmCentral.Application.Livestock.Queries.GetLivestock;

public sealed class GetLivestockQueryHandler(IFarmCentralDbContext dbContext)
    : IRequestHandler<GetLivestockQuery, IReadOnlyList<LivestockDto>>
{
    public async Task<IReadOnlyList<LivestockDto>> Handle(
        GetLivestockQuery request,
        CancellationToken cancellationToken)
    {
        return await dbContext.Livestock
            .AsNoTracking()
            .OrderBy(animal => animal.TagNumber)
            .Select(animal => new LivestockDto(
                animal.Id,
                animal.TagNumber,
                animal.Name,
                animal.Type.ToString(),
                animal.BirthDate,
                animal.Status.ToString()))
            .ToListAsync(cancellationToken);
    }
}
