namespace AutoWorkshopService.Application.DTOs.Scheduling;

public record ScheduleRequest(string CarId, DateTime StartUtc, int DurationMinutes, string ServiceType);
