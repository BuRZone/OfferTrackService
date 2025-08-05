using MediatR;
using OfferTrackService.Api.Models.DTOs;

namespace OfferTrackService.Api.Application.Commands;

public record CreateOfferCommand(CreateOfferDto OfferDto) : IRequest<OfferDto>; 