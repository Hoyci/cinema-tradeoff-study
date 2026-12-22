using Catalog.Application.Showtimes.DTOs;
using Catalog.Application.Showtimes.Exceptions;
using Catalog.Application.Showtimes.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.Api.Controllers.Showtimes;

[ApiController]
[Route("api/showtimes")]
public sealed class ShowtimesController(IShowtimeService showtimeService) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetShowtimeByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var showtime = await showtimeService.GetShowtimeByIdAsync(id, cancellationToken);
        return showtime is null ? NotFound() : Ok(showtime);
    }

    [HttpGet]
    public async Task<IActionResult> GetShowtimesByMovieIdAsync(
        [FromQuery] Guid movieId,
        [FromQuery] DateTime date,
        CancellationToken cancellationToken)
    {
        var showtimes = await showtimeService.GetShowtimesByMovieIdAsync(movieId, date, cancellationToken);
        return Ok(showtimes);
    }

    [HttpPost]
    public async Task<IActionResult> CreateShowtimeAsync([FromBody] CreateShowtimeDTO dto, CancellationToken cancellationToken)
    {
        try
        {
            var showtime = await showtimeService.CreateShowtimeAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetShowtimeByIdAsync), new { id = showtime.Id }, showtime);
        }
        catch (ShowtimeOverlapException exception)
        {
            return Problem(detail: exception.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> CancelShowtimeAsync(Guid id, CancellationToken cancellationToken)
    {
        await showtimeService.CancelShowtimeAsync(id, cancellationToken);
        return NoContent();
    }
}
