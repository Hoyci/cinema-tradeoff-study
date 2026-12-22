using Inventory.Application.Seats.DTOs;
using Inventory.Application.Seats.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BoxOffice.Api.Controllers.Seats;

[ApiController]
[Route("/api/seats")]
public sealed class SeatsController(ISeatService seatService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateSeats([FromBody] CreateSeatsRequestDTO dto, CancellationToken cancellationToken)
    {
        var seats = await seatService.CreateManyAsync(dto, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, seats);
    }

    [HttpGet("/api/showtimes/{showtimeId:guid}/available-seats")]
    public async Task<IActionResult> GetAvailableSeatsAsync(Guid showtimeId, CancellationToken cancellationToken)
    {
        var seats = await seatService.GetAvailableSeatsAsync(showtimeId, cancellationToken);
        return Ok(seats);
    }
}