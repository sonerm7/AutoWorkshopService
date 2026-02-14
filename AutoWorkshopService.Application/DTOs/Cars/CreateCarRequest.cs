namespace AutoWorkshopService.Application.DTOs.Cars;

public record CreateCarRequest(string PlateNumber, string Brand, string Model, int Year);
