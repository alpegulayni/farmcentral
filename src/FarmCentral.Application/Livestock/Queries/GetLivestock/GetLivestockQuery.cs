using FarmCentral.Application.Livestock.Models;
using MediatR;

namespace FarmCentral.Application.Livestock.Queries.GetLivestock;

public sealed record GetLivestockQuery : IRequest<IReadOnlyList<LivestockDto>>;
