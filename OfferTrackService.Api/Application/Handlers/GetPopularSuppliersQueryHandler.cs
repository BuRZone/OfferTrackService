using MediatR;
using OfferTrackService.Api.Application.Queries;
using OfferTrackService.Api.Infrastructure.Repositories;
using OfferTrackService.Api.Models.DTOs;

namespace OfferTrackService.Api.Application.Handlers;

public class GetPopularSuppliersQueryHandler : IRequestHandler<GetPopularSuppliersQuery, IEnumerable<PopularSupplierDto>>
{
    private readonly IOfferRepository _offerRepository;

    public GetPopularSuppliersQueryHandler(IOfferRepository offerRepository)
    {
        _offerRepository = offerRepository;
    }

    public async Task<IEnumerable<PopularSupplierDto>> Handle(GetPopularSuppliersQuery request, CancellationToken cancellationToken)
    {
        return await _offerRepository.GetPopularSuppliersAsync(request.Count, cancellationToken);
    }
} 