# AutoWorkshopService (ASP.NET Core Web API) - Teacher-like project (not 1:1)

This project is intentionally similar in structure to a typical "CarService" demo, but with different names,
different endpoints and business rules to avoid 1:1 copy/paste.

## What it includes (per assignment)
- N-tier: Api, Application, Domain, Infrastructure, Tests
- MongoDB storage
- 2+ models: Car, Appointment
- 2+ repositories: CarRepository, AppointmentRepository
- 2+ services: CarService, AppointmentService
- Business service with 2 injected interfaces: SchedulingService (uses ICarRepository + IAppointmentRepository + IOptionsMonitor)
- CRUD controller: CarsController
- Business controller: SchedulingController
- DTOs, AutoMapper, FluentValidation
- Serilog, Swagger
- HealthCheck: /health (custom Mongo ping)
- Unit tests (xUnit + Moq): positive + negative test for business method

## Run
1. Start MongoDB (default: mongodb://localhost:27017)
2. Open `AutoWorkshopService.Api/AutoWorkshopService.Api.csproj` and run
Swagger: /swagger
Health: /health
