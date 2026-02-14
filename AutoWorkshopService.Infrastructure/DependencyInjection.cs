using AutoWorkshopService.Application.Interfaces.Repositories;
using AutoWorkshopService.Infrastructure.Mongo;
using AutoWorkshopService.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace AutoWorkshopService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<MongoContext>();
        services.AddScoped<ICarRepository, CarRepository>();
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        return services;
    }
}
