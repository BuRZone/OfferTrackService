using AutoMapper;
using MediatR;
using OfferTrackService.Api.Application.Commands;
using OfferTrackService.Api.Application.Exceptions;
using OfferTrackService.Api.Infrastructure.Repositories;
using OfferTrackService.Api.Models.DTOs;
using OfferTrackService.Api.Models.Entities;

namespace OfferTrackService.Api.Application.Handlers;

public class CreateOfferCommandHandler : IRequestHandler<CreateOfferCommand, OfferDto>
{
    private readonly IOfferRepository _offerRepository;
    private readonly ISupplierRepository _supplierRepository;
    private readonly IMapper _mapper;

    public CreateOfferCommandHandler(
        IOfferRepository offerRepository,
        ISupplierRepository supplierRepository,
        IMapper mapper)
    {
        _offerRepository = offerRepository;
        _supplierRepository = supplierRepository;
        _mapper = mapper;
    }

    public async Task<OfferDto> Handle(CreateOfferCommand request, CancellationToken cancellationToken)
    {
        var supplier = await _supplierRepository.GetByIdAsync(request.OfferDto.SupplierId);
        if (supplier == null)
        {
            throw new NotFoundException($"Поставщик с ID {request.OfferDto.SupplierId} не найден");
        }

        var offer = _mapper.Map<Offer>(request.OfferDto);
        var createdOffer = await _offerRepository.AddAsync(offer);

        return _mapper.Map<OfferDto>(createdOffer);
    }
} 