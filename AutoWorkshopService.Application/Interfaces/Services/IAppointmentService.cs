using AutoWorkshopService.Application.DTOs.Appointments;

namespace AutoWorkshopService.Application.Interfaces.Services;

public interface IAppointmentService
{
    Task<AppointmentResponse> CreateAsync(CreateAppointmentRequest request, CancellationToken ct = default);
    Task<AppointmentResponse?> GetAsync(string id, CancellationToken ct = default);
    Task<List<AppointmentResponse>> GetAllAsync(CancellationToken ct = default);
    Task DeleteAsync(string id, CancellationToken ct = default);
}
