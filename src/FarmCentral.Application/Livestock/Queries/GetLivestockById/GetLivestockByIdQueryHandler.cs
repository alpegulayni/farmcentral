using FarmCentral.Application.Abstractions;
using FarmCentral.Application.Livestock.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FarmCentral.Application.Livestock.Queries.GetLivestockById;

public sealed class GetLivestockByIdQueryHandler(IFarmCentralDbContext dbContext)
    : IRequestHandler<GetLivestockByIdQuery, LivestockDto?>
{
    public Task<LivestockDto?> Handle(
        GetLivestockByIdQuery request,
        CancellationToken cancellationToken)
    {
        return dbContext.Livestock
            .AsNoTracking()
            .Where(animal => animal.Id == request.Id)
            .Select(animal => new LivestockDto(
                animal.Id,
                animal.TagNumber,
                animal.Name,
                animal.Type.ToString(),
                animal.BirthDate,
                animal.Status.ToString()))
            .SingleOrDefaultAsync(cancellationToken);
    }
}
