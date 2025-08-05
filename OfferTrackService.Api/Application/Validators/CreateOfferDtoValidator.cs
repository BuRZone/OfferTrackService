using FluentValidation;
using OfferTrackService.Api.Models.DTOs;

namespace OfferTrackService.Api.Application.Validators;

public class CreateOfferDtoValidator : AbstractValidator<CreateOfferDto>
{
    public CreateOfferDtoValidator()
    {
        RuleFor(x => x.Brand)
            .NotEmpty().WithMessage("Марка автомобиля обязательна")
            .MaximumLength(100).WithMessage("Марка не может быть длиннее 100 символов");

        RuleFor(x => x.Model)
            .NotEmpty().WithMessage("Модель автомобиля обязательна")
            .MaximumLength(100).WithMessage("Модель не может быть длиннее 100 символов");

        RuleFor(x => x.SupplierId)
            .GreaterThan(0).WithMessage("ID поставщика должен быть больше 0");
    }
} 