using FarmCentral.Domain.Entities;
using MediatR;
namespace FarmCentral.Application.Livestock.Commands.ChangeLivestockStatus;
public sealed record ChangeLivestockStatusCommand(Guid Id,LivestockStatus Status):IRequest<bool>;
