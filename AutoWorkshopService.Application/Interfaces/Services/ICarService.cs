using AutoWorkshopService.Application.DTOs.Cars;

namespace AutoWorkshopService.Application.Interfaces.Services;

public interface ICarService
{
    Task<CarResponse> CreateAsync(CreateCarRequest request, CancellationToken ct = default);
    Task<CarResponse?> GetAsync(string id, CancellationToken ct = default);
    Task<List<CarResponse>> GetAllAsync(CancellationToken ct = default);
    Task<CarResponse> UpdateAsync(string id, UpdateCarRequest request, CancellationToken ct = default);
    Task DeleteAsync(string id, CancellationToken ct = default);
}
