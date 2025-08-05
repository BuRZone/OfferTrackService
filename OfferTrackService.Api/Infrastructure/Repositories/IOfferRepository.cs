using OfferTrackService.Api.Models.DTOs;
using OfferTrackService.Api.Models.Entities;

namespace OfferTrackService.Api.Infrastructure.Repositories;

public interface IOfferRepository : IBaseRepository<Offer>
{
    Task<OfferSearchResultDto> SearchOffersAsync(
        string? searchTerm,
        int pageNumber = 1,
        int pageSize = 10,
        string? sortBy = "RegistrationDate",
        string sortOrder = "desc",
        CancellationToken cancellationToken = default);
    
    Task<IEnumerable<PopularSupplierDto>> GetPopularSuppliersAsync(
        int count = 3,
        CancellationToken cancellationToken = default);
} 