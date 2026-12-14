using System.ComponentModel.DataAnnotations;
using FarmCentral.Application.Abstractions;
using FarmCentral.Application.Livestock.Models;
using FarmCentral.Domain.Entities;
using MediatR;
using LivestockEntity = FarmCentral.Domain.Entities.Livestock;

namespace FarmCentral.Application.Livestock.Commands.CreateLivestock;

public sealed class CreateLivestockCommandHandler(IFarmCentralDbContext dbContext)
    : IRequestHandler<CreateLivestockCommand, LivestockDto>
{
    public async Task<LivestockDto> Handle(
        CreateLivestockCommand request,
        CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<LivestockType>(request.Type, true, out var type) ||
            !Enum.IsDefined(type))
        {
            throw new ValidationException(
                "Type must be Cattle, Goat, Pig, Poultry, Fish, or Other.");
        }

        var animal = new LivestockEntity(
            request.TagNumber,
            request.Name,
            type,
            request.BirthDate);

        dbContext.Livestock.Add(animal);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new LivestockDto(
            animal.Id,
            animal.TagNumber,
            animal.Name,
            animal.Type.ToString(),
            animal.BirthDate,
            animal.Status.ToString());
    }
}
