namespace AutoWorkshopService.Application.Options;

public class WorkshopRulesOptions
{
    public int MinMinutesBetweenAppointments { get; set; } = 30;
    public int MaxAppointmentsPerDay { get; set; } = 10;
}
