using AutoWorkshopService.Domain.Entities;

namespace AutoWorkshopService.Application.Interfaces.Repositories;

public interface IAppointmentRepository
{
    Task<Appointment?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<List<Appointment>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Appointment appointment, CancellationToken ct = default);
    Task UpdateAsync(Appointment appointment, CancellationToken ct = default);
    Task DeleteAsync(string id, CancellationToken ct = default);

    Task<List<Appointment>> GetAppointmentsForDayAsync(DateTime dayUtc, CancellationToken ct = default);
    Task<bool> HasOverlapAsync(DateTime startUtc, DateTime endUtc, CancellationToken ct = default);
}
