using System.ComponentModel.DataAnnotations;
using FarmCentral.Application.Livestock;
using FarmCentral.Application.Livestock.Models;
using FarmCentral.Domain.Entities;
using MediatR;

namespace FarmCentral.Application.Livestock.Commands.CreateLivestock;

public sealed class CreateLivestockCommandHandler(ILivestockStore store)
    : IRequestHandler<CreateLivestockCommand, LivestockDto>
{
    public Task<LivestockDto> Handle(
        CreateLivestockCommand request,
        CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<LivestockType>(request.Type, true, out var type) ||
            !Enum.IsDefined(type))
        {
            throw new ValidationException(
                "Type must be Cattle, Goat, Pig, Poultry, Fish, or Other.");
        }

        var animal = store.Add(
            request.TagNumber,
            request.Name,
            type.ToString(),
            request.BirthDate);

        return Task.FromResult(animal);
    }
}
