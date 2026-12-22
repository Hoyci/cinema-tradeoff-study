using Inventory.Application.Seats.DTOs;
using Inventory.Application.Seats.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Bilheteria.Api.Controllers.Seats;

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
}