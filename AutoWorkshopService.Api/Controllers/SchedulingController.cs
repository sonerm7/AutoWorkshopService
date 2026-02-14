using AutoWorkshopService.Application.DTOs.Scheduling;
using AutoWorkshopService.Application.Exceptions;
using AutoWorkshopService.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace AutoWorkshopService.Api.Controllers;

[ApiController]
[Route("api/scheduling")]
public class SchedulingController : ControllerBase
{
    private readonly ISchedulingService _scheduling;

    public SchedulingController(ISchedulingService scheduling)
    {
        _scheduling = scheduling;
    }

    [HttpPost("schedule")]
    public async Task<ActionResult<ScheduleResultResponse>> Schedule([FromBody] ScheduleRequest request, CancellationToken ct)
    {
        try
        {
            var result = await _scheduling.ScheduleAsync(request, ct);
            return Ok(result);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (BusinessRuleException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
