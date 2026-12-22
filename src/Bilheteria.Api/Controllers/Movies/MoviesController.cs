using Catalog.Application.Movies.DTOs;
using Catalog.Application.Movies.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Bilheteria.Api.Controllers.Movies;

[ApiController]
[Route("api/movies")]
public sealed class MoviesController(IMovieService movieService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetMoviesAsync(CancellationToken cancellationToken)
    {
        var movies = await movieService.GetMoviesAsync(cancellationToken);
        return Ok(movies);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetMovieByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var movie = await movieService.GetMovieByIdAsync(id, cancellationToken);
        return movie is null ? NotFound() : Ok(movie);
    }

    [HttpPost]
    public async Task<IActionResult> CreateMovieAsync([FromBody] CreateMovieDTO dto, CancellationToken cancellationToken)
    {
        var movie = await movieService.CreateMovieAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetMovieByIdAsync), new { id = movie.Id }, movie);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateMovieAsync(Guid id, [FromBody] UpdateMovieDTO dto, CancellationToken cancellationToken)
    {
        if (id != dto.Id)
            return BadRequest("Route id does not match body id.");

        await movieService.UpdateMovieAsync(dto, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> RemoveMovieAsync(Guid id, CancellationToken cancellationToken)
    {
        await movieService.RemoveMovieAsync(id, cancellationToken);
        return NoContent();
    }
}
