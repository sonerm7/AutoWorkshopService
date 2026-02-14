using AutoMapper;
using FluentValidation.AspNetCore;
using AutoWorkshopService.Application.Interfaces.Services;
using AutoWorkshopService.Application.Mapping;
using AutoWorkshopService.Application.Options;
using AutoWorkshopService.Application.Services;
using AutoWorkshopService.Application.Validation;
using AutoWorkshopService.Infrastructure;
using AutoWorkshopService.Api.Health;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();
builder.Host.UseSerilog();

// Options (IOptionsMonitor)
builder.Services.Configure<MongoSettings>(builder.Configuration.GetSection("Mongo"));
builder.Services.Configure<WorkshopRulesOptions>(builder.Configuration.GetSection("WorkshopRules"));

// Controllers + FluentValidation
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.PropertyNamingPolicy = null);

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateCarRequestValidator>();

// AutoMapper
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<WorkshopMappingProfile>());

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// HealthChecks
builder.Services.AddHealthChecks().AddCheck<MongoPingHealthCheck>("mongo_ping");

// DI
builder.Services.AddInfrastructure();
builder.Services.AddScoped<ICarService, CarService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddScoped<ISchedulingService, SchedulingService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseSerilogRequestLogging();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
