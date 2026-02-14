namespace AutoWorkshopService.Domain.Entities;

public class Appointment
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string CarId { get; set; } = string.Empty;
    public DateTime StartUtc { get; set; }
    public int DurationMinutes { get; set; } = 60;
    public string ServiceType { get; set; } = "Inspection";
    public string Status { get; set; } = "SCHEDULED"; // SCHEDULED / CANCELLED / DONE
}
