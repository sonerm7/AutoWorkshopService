namespace AutoWorkshopService.Application.DTOs.Scheduling;

public record ScheduleResultResponse(string AppointmentId, string CarId, DateTime StartUtc, string Status);
