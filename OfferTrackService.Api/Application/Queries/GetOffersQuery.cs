using MediatR;
using OfferTrackService.Api.Models.DTOs;

namespace OfferTrackService.Api.Application.Queries;

public record GetOffersQuery(
    string? SearchTerm,
    int PageNumber = 1,
    int PageSize = 10,
    string? SortBy = "RegistrationDate",
    string SortOrder = "desc") : IRequest<OfferSearchResultDto>; 