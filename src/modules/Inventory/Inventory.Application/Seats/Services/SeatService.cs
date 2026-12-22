using Catalog.Contracts;
using Inventory.Application.Seats.DTOs;
using Inventory.Application.Seats.Interfaces;
using Inventory.Domain.Seats;
using Shared.Domain.Exceptions;

namespace Inventory.Application.Seats.Services;

public sealed class SeatService(ISeatRepository repository, ICatalogModule catalog) : ISeatService
{
    public async Task<CreatedSeatsResponseDTO> CreateManyAsync(
        CreateSeatsRequestDTO dto,
        CancellationToken cancellationToken)
    {
        if (dto.Seats.Count == 0 || dto.Seats.Any(seat => seat is null))
        {
            throw new InvalidInputException("At least one seat is required, and none can be null.", nameof(dto.Seats));
        }

       var seats = dto.Seats.Select(x => Seat.Create(
            dto.RoomId,
            x.Row,
            x.Number,
            x.Type
        )).ToList();

        var duplicates = seats
            .GroupBy(seat => (seat.RoomId, seat.Row, seat.Number))
            .Where(group => group.Count() > 1)
            .Select(group => $"{group.Key.Row}{group.Key.Number}")
            .ToList();
        if (duplicates.Count > 0)
            throw new InvalidInputException($"Duplicate seats: {string.Join(", ", duplicates)}", nameof(dto.Seats));

        // Chamada entre módulos (Inventory -> Catalog), em memória, enquanto o projeto é um monólito modular.
        // Quando virarem microsserviços, será trocada por eventos: o Catalog publicará as mudanças nas salas
        // e o Inventory consultará sua própria cópia, sem depender do Catalog no ar.
        var room = await catalog.RoomExistsAsync(dto.RoomId, cancellationToken);
        if (room == false)
        {
            throw new NotFoundException("Room", dto.RoomId);
        }

        var createdSeats = await repository.CreateManyAsync(seats, cancellationToken);

        return new CreatedSeatsResponseDTO
        {
            Data = createdSeats.Select(seat => new CreatedSeatDTO
            {
                Id = seat.Id,
                RoomId = seat.RoomId,
                Row = seat.Row,
                Number = seat.Number,
                Type = seat.Type
            }).ToList()
        };
    }
}