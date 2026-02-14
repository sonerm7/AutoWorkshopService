using AutoMapper;
using AutoWorkshopService.Application.DTOs.Cars;
using AutoWorkshopService.Application.Exceptions;
using AutoWorkshopService.Application.Interfaces.Repositories;
using AutoWorkshopService.Application.Interfaces.Services;
using AutoWorkshopService.Domain.Entities;

namespace AutoWorkshopService.Application.Services;

public class CarService : ICarService
{
    private readonly ICarRepository _cars;
    private readonly IMapper _mapper;

    public CarService(ICarRepository cars, IMapper mapper)
    {
        _cars = cars;
        _mapper = mapper;
    }

    public async Task<CarResponse> CreateAsync(CreateCarRequest request, CancellationToken ct = default)
    {
        var existing = await _cars.GetByPlateAsync(request.PlateNumber, ct);
        if (existing is not null)
            throw new BusinessRuleException("Car with this plate number already exists.");

        var entity = _mapper.Map<Car>(request);
        await _cars.AddAsync(entity, ct);
        return _mapper.Map<CarResponse>(entity);
    }

    public async Task<CarResponse?> GetAsync(string id, CancellationToken ct = default)
    {
        var entity = await _cars.GetByIdAsync(id, ct);
        return entity is null ? null : _mapper.Map<CarResponse>(entity);
    }

    public async Task<List<CarResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var all = await _cars.GetAllAsync(ct);
        return all.Select(_mapper.Map<CarResponse>).ToList();
    }

    public async Task<CarResponse> UpdateAsync(string id, UpdateCarRequest request, CancellationToken ct = default)
    {
        var existing = await _cars.GetByIdAsync(id, ct);
        if (existing is null) throw new NotFoundException($"Car '{id}' not found.");

        existing.PlateNumber = request.PlateNumber;
        existing.Brand = request.Brand;
        existing.Model = request.Model;
        existing.Year = request.Year;

        await _cars.UpdateAsync(existing, ct);
        return _mapper.Map<CarResponse>(existing);
    }

    public async Task DeleteAsync(string id, CancellationToken ct = default)
        => await _cars.DeleteAsync(id, ct);
}
