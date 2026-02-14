namespace AutoWorkshopService.Application.DTOs.Appointments;

public record CreateAppointmentRequest(string CarId, DateTime StartUtc, int DurationMinutes, string ServiceType);
