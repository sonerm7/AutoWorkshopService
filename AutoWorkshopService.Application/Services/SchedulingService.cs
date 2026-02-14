using AutoWorkshopService.Application.DTOs.Scheduling;
using AutoWorkshopService.Application.Exceptions;
using AutoWorkshopService.Application.Interfaces.Repositories;
using AutoWorkshopService.Application.Interfaces.Services;
using AutoWorkshopService.Application.Options;
using AutoWorkshopService.Domain.Entities;
using Microsoft.Extensions.Options;

namespace AutoWorkshopService.Application.Services;

/// <summary>
/// Business service: schedules an appointment for a car.
/// Injects 2 interfaces (ICarRepository, IAppointmentRepository) + IOptionsMonitor.
/// </summary>
public class SchedulingService : ISchedulingService
{
    private readonly ICarRepository _cars;
    private readonly IAppointmentRepository _appointments;
    private readonly IOptionsMonitor<WorkshopRulesOptions> _rules;

    public SchedulingService(ICarRepository cars, IAppointmentRepository appointments, IOptionsMonitor<WorkshopRulesOptions> rules)
    {
        _cars = cars;
        _appointments = appointments;
        _rules = rules;
    }

    public async Task<ScheduleResultResponse> ScheduleAsync(ScheduleRequest request, CancellationToken ct = default)
    {
        var car = await _cars.GetByIdAsync(request.CarId, ct);
        if (car is null) throw new NotFoundException($"Car '{request.CarId}' not found.");

        var start = request.StartUtc;
        var end = request.StartUtc.AddMinutes(request.DurationMinutes);

        // Rule: no overlaps
        if (await _appointments.HasOverlapAsync(start, end, ct))
            throw new BusinessRuleException("Time slot is already taken (overlap).");

        // Rule: max appointments per day
        var day = new DateTime(start.Year, start.Month, start.Day, 0, 0, 0, DateTimeKind.Utc);
        var todays = await _appointments.GetAppointmentsForDayAsync(day, ct);
        if (todays.Count >= _rules.CurrentValue.MaxAppointmentsPerDay)
            throw new BusinessRuleException($"Max appointments per day reached ({_rules.CurrentValue.MaxAppointmentsPerDay}).");

        // Rule: keep some gap between appointments (simplified check by overlap with expanded window)
        var gap = TimeSpan.FromMinutes(_rules.CurrentValue.MinMinutesBetweenAppointments);
        if (await _appointments.HasOverlapAsync(start.Subtract(gap), end.Add(gap), ct))
            throw new BusinessRuleException($"Not enough gap between appointments (min {_rules.CurrentValue.MinMinutesBetweenAppointments} minutes).");

        var appointment = new Appointment
        {
            CarId = request.CarId,
            StartUtc = start,
            DurationMinutes = request.DurationMinutes,
            ServiceType = request.ServiceType,
            Status = "SCHEDULED"
        };

        await _appointments.AddAsync(appointment, ct);

        return new ScheduleResultResponse(appointment.Id, appointment.CarId, appointment.StartUtc, appointment.Status);
    }
}
