using AutoMapper;
using AutoWorkshopService.Application.DTOs.Appointments;
using AutoWorkshopService.Application.Interfaces.Repositories;
using AutoWorkshopService.Application.Interfaces.Services;
using AutoWorkshopService.Domain.Entities;

namespace AutoWorkshopService.Application.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _appointments;
    private readonly IMapper _mapper;

    public AppointmentService(IAppointmentRepository appointments, IMapper mapper)
    {
        _appointments = appointments;
        _mapper = mapper;
    }

    public async Task<AppointmentResponse> CreateAsync(CreateAppointmentRequest request, CancellationToken ct = default)
    {
        var entity = _mapper.Map<Appointment>(request);
        await _appointments.AddAsync(entity, ct);
        return _mapper.Map<AppointmentResponse>(entity);
    }

    public async Task<AppointmentResponse?> GetAsync(string id, CancellationToken ct = default)
    {
        var entity = await _appointments.GetByIdAsync(id, ct);
        return entity is null ? null : _mapper.Map<AppointmentResponse>(entity);
    }

    public async Task<List<AppointmentResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var all = await _appointments.GetAllAsync(ct);
        return all.Select(_mapper.Map<AppointmentResponse>).ToList();
    }

    public async Task DeleteAsync(string id, CancellationToken ct = default)
        => await _appointments.DeleteAsync(id, ct);
}
