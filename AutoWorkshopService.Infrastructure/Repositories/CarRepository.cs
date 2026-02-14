using AutoWorkshopService.Application.Interfaces.Repositories;
using AutoWorkshopService.Domain.Entities;
using AutoWorkshopService.Infrastructure.Mongo;
using MongoDB.Driver;

namespace AutoWorkshopService.Infrastructure.Repositories;

public class CarRepository : ICarRepository
{
    private readonly IMongoCollection<Car> _cars;

    public CarRepository(MongoContext ctx)
    {
        _cars = ctx.Database.GetCollection<Car>("cars");
        var plateIndex = Builders<Car>.IndexKeys.Ascending(x => x.PlateNumber);
        _cars.Indexes.CreateOne(new CreateIndexModel<Car>(plateIndex));
    }

    public Task AddAsync(Car car, CancellationToken ct = default)
        => _cars.InsertOneAsync(car, cancellationToken: ct);

    public Task DeleteAsync(string id, CancellationToken ct = default)
        => _cars.DeleteOneAsync(x => x.Id == id, ct);

    public Task<List<Car>> GetAllAsync(CancellationToken ct = default)
        => _cars.Find(FilterDefinition<Car>.Empty).ToListAsync(ct);

    public Task<Car?> GetByIdAsync(string id, CancellationToken ct = default)
        => _cars.Find(x => x.Id == id).FirstOrDefaultAsync(ct);

    public Task<Car?> GetByPlateAsync(string plateNumber, CancellationToken ct = default)
        => _cars.Find(x => x.PlateNumber == plateNumber).FirstOrDefaultAsync(ct);

    public Task UpdateAsync(Car car, CancellationToken ct = default)
        => _cars.ReplaceOneAsync(x => x.Id == car.Id, car, cancellationToken: ct);
}
