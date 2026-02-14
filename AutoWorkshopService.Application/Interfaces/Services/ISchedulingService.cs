using AutoWorkshopService.Application.DTOs.Scheduling;

namespace AutoWorkshopService.Application.Interfaces.Services;

public interface ISchedulingService
{
    Task<ScheduleResultResponse> ScheduleAsync(ScheduleRequest request, CancellationToken ct = default);
}
