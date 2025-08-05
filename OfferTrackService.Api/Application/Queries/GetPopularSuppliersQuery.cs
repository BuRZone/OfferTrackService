using MediatR;
using OfferTrackService.Api.Models.DTOs;

namespace OfferTrackService.Api.Application.Queries;

public record GetPopularSuppliersQuery(int Count = 3) : IRequest<IEnumerable<PopularSupplierDto>>; 