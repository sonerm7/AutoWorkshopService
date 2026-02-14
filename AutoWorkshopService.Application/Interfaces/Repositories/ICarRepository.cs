using AutoWorkshopService.Domain.Entities;

namespace AutoWorkshopService.Application.Interfaces.Repositories;

public interface ICarRepository
{
    Task<Car?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<List<Car>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Car car, CancellationToken ct = default);
    Task UpdateAsync(Car car, CancellationToken ct = default);
    Task DeleteAsync(string id, CancellationToken ct = default);
    Task<Car?> GetByPlateAsync(string plateNumber, CancellationToken ct = default);
}
