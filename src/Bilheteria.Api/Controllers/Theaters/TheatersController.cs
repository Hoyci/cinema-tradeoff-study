using Catalog.Application.Theaters.DTOs;
using Catalog.Application.Theaters.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Bilheteria.Api.Controllers.Theaters;

[ApiController]
[Route("api/theaters")]
public sealed class TheatersController(ITheaterService theaterService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetTheatersAsync(CancellationToken cancellationToken)
    {
        var theaters = await theaterService.GetTheatersAsync(cancellationToken);
        return Ok(theaters);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTheaterAsync([FromBody] CreateTheaterDTO dto, CancellationToken cancellationToken)
    {
        var theater = await theaterService.CreateTheaterAsync(dto, cancellationToken);
        return Created($"/api/theaters/{theater.Id}", theater);
    }
}
