using AutoWorkshopService.Application.DTOs.Cars;
using AutoWorkshopService.Application.Exceptions;
using AutoWorkshopService.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace AutoWorkshopService.Api.Controllers;

[ApiController]
[Route("api/cars")]
public class CarsController : ControllerBase
{
    private readonly ICarService _cars;

    public CarsController(ICarService cars)
    {
        _cars = cars;
    }

    [HttpPost]
    public async Task<ActionResult<CarResponse>> Create([FromBody] CreateCarRequest request, CancellationToken ct)
    {
        try
        {
            var created = await _cars.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (BusinessRuleException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CarResponse>> GetById(string id, CancellationToken ct)
    {
        var car = await _cars.GetAsync(id, ct);
        return car is null ? NotFound() : Ok(car);
    }

    [HttpGet]
    public async Task<ActionResult<List<CarResponse>>> GetAll(CancellationToken ct)
        => Ok(await _cars.GetAllAsync(ct));

    [HttpPut("{id}")]
    public async Task<ActionResult<CarResponse>> Update(string id, [FromBody] UpdateCarRequest request, CancellationToken ct)
    {
        try
        {
            var updated = await _cars.UpdateAsync(id, request, ct);
            return Ok(updated);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken ct)
    {
        await _cars.DeleteAsync(id, ct);
        return NoContent();
    }
}
