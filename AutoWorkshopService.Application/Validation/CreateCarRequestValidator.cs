using AutoWorkshopService.Application.DTOs.Cars;
using FluentValidation;

namespace AutoWorkshopService.Application.Validation;

public class CreateCarRequestValidator : AbstractValidator<CreateCarRequest>
{
    public CreateCarRequestValidator()
    {
        RuleFor(x => x.PlateNumber).NotEmpty().MaximumLength(12);
        RuleFor(x => x.Brand).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Model).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Year).InclusiveBetween(1950, DateTime.UtcNow.Year + 1);
    }
}
