using AutoWorkshopService.Application.DTOs.Scheduling;
using AutoWorkshopService.Application.Exceptions;
using AutoWorkshopService.Application.Interfaces.Repositories;
using AutoWorkshopService.Application.Options;
using AutoWorkshopService.Application.Services;
using AutoWorkshopService.Domain.Entities;
using AutoWorkshopService.Tests.Helpers;
using Moq;
using Xunit;

namespace AutoWorkshopService.Tests;

public class SchedulingServiceTests
{
    [Fact]
    public async Task ScheduleAsync_WhenSlotFree_ShouldCreateAppointment()
    {
        // Arrange
        var car = new Car { Id = "c1", PlateNumber = "CA1234AB", Brand = "VW", Model = "Golf", Year = 2017 };

        var carsRepo = new Mock<ICarRepository>();
        carsRepo.Setup(r => r.GetByIdAsync("c1", default)).ReturnsAsync(car);

        var appsRepo = new Mock<IAppointmentRepository>();
        appsRepo.Setup(r => r.HasOverlapAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>(), default)).ReturnsAsync(false);
        appsRepo.Setup(r => r.GetAppointmentsForDayAsync(It.IsAny<DateTime>(), default)).ReturnsAsync(new List<Appointment>());
        appsRepo.Setup(r => r.AddAsync(It.IsAny<Appointment>(), default)).Returns(Task.CompletedTask);

        var rules = new FakeOptionsMonitor<WorkshopRulesOptions>(new WorkshopRulesOptions
        {
            MinMinutesBetweenAppointments = 30,
            MaxAppointmentsPerDay = 10
        });

        var sut = new SchedulingService(carsRepo.Object, appsRepo.Object, rules);

        // Act
        var start = new DateTime(2026, 02, 10, 10, 0, 0, DateTimeKind.Utc);
        var result = await sut.ScheduleAsync(new ScheduleRequest("c1", start, 60, "Oil change"));

        // Assert
        Assert.Equal("c1", result.CarId);
        Assert.Equal("SCHEDULED", result.Status);
        appsRepo.Verify(r => r.AddAsync(It.IsAny<Appointment>(), default), Times.Once);
    }

    [Fact]
    public async Task ScheduleAsync_WhenOverlap_ShouldThrowBusinessRuleException()
    {
        // Arrange
        var car = new Car { Id = "c1", PlateNumber = "CA1234AB", Brand = "VW", Model = "Golf", Year = 2017 };

        var carsRepo = new Mock<ICarRepository>();
        carsRepo.Setup(r => r.GetByIdAsync("c1", default)).ReturnsAsync(car);

        var appsRepo = new Mock<IAppointmentRepository>();
        appsRepo.Setup(r => r.HasOverlapAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>(), default)).ReturnsAsync(true);

        var rules = new FakeOptionsMonitor<WorkshopRulesOptions>(new WorkshopRulesOptions());

        var sut = new SchedulingService(carsRepo.Object, appsRepo.Object, rules);

        // Act + Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            sut.ScheduleAsync(new ScheduleRequest("c1", DateTime.UtcNow.AddDays(1), 60, "Inspection")));
        appsRepo.Verify(r => r.AddAsync(It.IsAny<Appointment>(), default), Times.Never);
    }
}
