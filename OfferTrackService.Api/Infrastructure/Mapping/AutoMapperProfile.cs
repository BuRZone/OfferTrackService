using AutoMapper;
using OfferTrackService.Api.Models.DTOs;
using OfferTrackService.Api.Models.Entities;

namespace OfferTrackService.Api.Infrastructure.Mapping;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<Offer, OfferDto>()
            .ForMember(dest => dest.SupplierName, opt => opt.MapFrom(src => src.Supplier.Name));

        CreateMap<CreateOfferDto, Offer>()
            .ForMember(dest => dest.RegistrationDate, opt => opt.MapFrom(src => DateTime.Now));

        CreateMap<Supplier, SupplierDto>();
    }
} 