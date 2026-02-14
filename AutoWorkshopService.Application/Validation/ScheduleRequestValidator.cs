using AutoWorkshopService.Application.DTOs.Scheduling;
using FluentValidation;

namespace AutoWorkshopService.Application.Validation;

public class ScheduleRequestValidator : AbstractValidator<ScheduleRequest>
{
    public ScheduleRequestValidator()
    {
        RuleFor(x => x.CarId).NotEmpty();
        RuleFor(x => x.DurationMinutes).InclusiveBetween(15, 240);
        RuleFor(x => x.ServiceType).NotEmpty().MaximumLength(60);
    }
}
