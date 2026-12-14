using FarmCentral.Application.Livestock.Models;
using MediatR;

namespace FarmCentral.Application.Livestock.Queries.GetLivestockById;

public sealed record GetLivestockByIdQuery(Guid Id) : IRequest<LivestockDto?>;
