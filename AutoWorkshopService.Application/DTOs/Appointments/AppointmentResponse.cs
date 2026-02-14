namespace AutoWorkshopService.Application.DTOs.Appointments;

public record AppointmentResponse(string Id, string CarId, DateTime StartUtc, int DurationMinutes, string ServiceType, string Status);
