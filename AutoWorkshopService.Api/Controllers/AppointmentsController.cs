using AutoWorkshopService.Application.DTOs.Appointments;
using AutoWorkshopService.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace AutoWorkshopService.Api.Controllers;

[ApiController]
[Route("api/appointments")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointments;

    public AppointmentsController(IAppointmentService appointments)
    {
        _appointments = appointments;
    }

    [HttpPost]
    public async Task<ActionResult<AppointmentResponse>> Create([FromBody] CreateAppointmentRequest request, CancellationToken ct)
    {
        var created = await _appointments.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AppointmentResponse>> GetById(string id, CancellationToken ct)
    {
        var a = await _appointments.GetAsync(id, ct);
        return a is null ? NotFound() : Ok(a);
    }

    [HttpGet]
    public async Task<ActionResult<List<AppointmentResponse>>> GetAll(CancellationToken ct)
        => Ok(await _appointments.GetAllAsync(ct));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken ct)
    {
        await _appointments.DeleteAsync(id, ct);
        return NoContent();
    }
}
