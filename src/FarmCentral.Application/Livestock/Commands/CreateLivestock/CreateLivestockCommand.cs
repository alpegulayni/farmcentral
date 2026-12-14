using FarmCentral.Application.Livestock.Models;
using MediatR;

namespace FarmCentral.Application.Livestock.Commands.CreateLivestock;

public sealed record CreateLivestockCommand(
    string TagNumber,
    string Name,
    string Type,
    DateOnly? BirthDate) : IRequest<LivestockDto>;
