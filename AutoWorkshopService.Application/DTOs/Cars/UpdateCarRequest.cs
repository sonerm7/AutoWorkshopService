namespace AutoWorkshopService.Application.DTOs.Cars;

public record UpdateCarRequest(string PlateNumber, string Brand, string Model, int Year);
