using AutoWorkshopService.Application.Interfaces.Repositories;
using AutoWorkshopService.Domain.Entities;
using AutoWorkshopService.Infrastructure.Mongo;
using MongoDB.Driver;

namespace AutoWorkshopService.Infrastructure.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly IMongoCollection<Appointment> _appointments;

    public AppointmentRepository(MongoContext ctx)
    {
        _appointments = ctx.Database.GetCollection<Appointment>("appointments");
        var startIndex = Builders<Appointment>.IndexKeys.Ascending(x => x.StartUtc);
        _appointments.Indexes.CreateOne(new CreateIndexModel<Appointment>(startIndex));
    }

    public Task AddAsync(Appointment appointment, CancellationToken ct = default)
        => _appointments.InsertOneAsync(appointment, cancellationToken: ct);

    public Task DeleteAsync(string id, CancellationToken ct = default)
        => _appointments.DeleteOneAsync(x => x.Id == id, ct);

    public Task<List<Appointment>> GetAllAsync(CancellationToken ct = default)
        => _appointments.Find(FilterDefinition<Appointment>.Empty).ToListAsync(ct);

    public Task<Appointment?> GetByIdAsync(string id, CancellationToken ct = default)
        => _appointments.Find(x => x.Id == id).FirstOrDefaultAsync(ct);

    public Task UpdateAsync(Appointment appointment, CancellationToken ct = default)
        => _appointments.ReplaceOneAsync(x => x.Id == appointment.Id, appointment, cancellationToken: ct);

    public async Task<List<Appointment>> GetAppointmentsForDayAsync(DateTime dayUtc, CancellationToken ct = default)
    {
        var nextDay = dayUtc.AddDays(1);
        var filter = Builders<Appointment>.Filter.Gte(x => x.StartUtc, dayUtc) &
                     Builders<Appointment>.Filter.Lt(x => x.StartUtc, nextDay) &
                     Builders<Appointment>.Filter.Eq(x => x.Status, "SCHEDULED");
        return await _appointments.Find(filter).ToListAsync(ct);
    }

    public async Task<bool> HasOverlapAsync(DateTime startUtc, DateTime endUtc, CancellationToken ct = default)
    {
        // overlap if existing.Start < end && existing.End > start
        var filter = Builders<Appointment>.Filter.Eq(x => x.Status, "SCHEDULED") &
                     Builders<Appointment>.Filter.Lt(x => x.StartUtc, endUtc);

        var candidates = await _appointments.Find(filter).ToListAsync(ct);
        foreach (var a in candidates)
        {
            var aEnd = a.StartUtc.AddMinutes(a.DurationMinutes);
            if (a.StartUtc < endUtc && aEnd > startUtc)
                return true;
        }
        return false;
    }
}
