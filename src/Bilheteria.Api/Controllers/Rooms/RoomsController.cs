using Catalog.Application.Rooms.DTOs;
using Catalog.Application.Rooms.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Bilheteria.Api.Controllers.Rooms;

[ApiController]
[Route("api/rooms")]
public sealed class RoomsController(IRoomService roomService) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetRoomByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var room = await roomService.GetRoomByIdAsync(id, cancellationToken);
        return room is null ? NotFound() : Ok(room);
    }

    [HttpPost]
    public async Task<IActionResult> CreateRoomAsync([FromBody] CreateRoomDTO dto, CancellationToken cancellationToken)
    {
        var room = await roomService.CreateRoomAsync(dto, cancellationToken);
        return Created($"/api/rooms/{room.Id}", room);
    }
}
