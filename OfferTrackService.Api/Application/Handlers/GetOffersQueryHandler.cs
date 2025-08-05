using MediatR;
using OfferTrackService.Api.Application.Queries;
using OfferTrackService.Api.Infrastructure.Repositories;
using OfferTrackService.Api.Models.DTOs;

namespace OfferTrackService.Api.Application.Handlers;

public class GetOffersQueryHandler : IRequestHandler<GetOffersQuery, OfferSearchResultDto>
{
    private readonly IOfferRepository _offerRepository;

    public GetOffersQueryHandler(IOfferRepository offerRepository)
    {
        _offerRepository = offerRepository;
    }

    public async Task<OfferSearchResultDto> Handle(GetOffersQuery request, CancellationToken cancellationToken)
    {
        return await _offerRepository.SearchOffersAsync(
            request.SearchTerm,
            request.PageNumber,
            request.PageSize,
            request.SortBy,
            request.SortOrder,
            cancellationToken);
    }
} 