using Catalog.Contracts;
using Inventory.Application.Seats.DTOs;
using Inventory.Application.Seats.Interfaces;
using Inventory.Domain.Seats;
using Shared.Domain.Exceptions;

namespace Inventory.Application.Seats.Services;

public sealed class SeatService(ISeatRepository repository, ICatalogModule catalog) : ISeatService
{
    public async Task<CreateSeatsResponseDTO> CreateManyAsync(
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

        return CreateSeatsResponseDTO.From(createdSeats);
    }

    public async Task<List<SeatResponseDTO>> GetAvailableSeatsAsync(Guid showtimeId, CancellationToken cancellationToken)
    {
        var showtime = await catalog.GetShowtimeAsync(showtimeId, cancellationToken)
            ?? throw new NotFoundException("Showtime", showtimeId);

        if (showtime.IsCancelled)
            throw new BusinessRuleException("Showtime is cancelled.");

        var seats = await repository.GetAvailableAsync(showtime.RoomId, showtime.Id, cancellationToken);
        return seats.Select(SeatResponseDTO.From).ToList();
    }
}