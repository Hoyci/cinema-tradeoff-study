using Inventory.Domain.Reservations;
using Inventory.Domain.Seats;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inventory.Infrastructure.Reservations.Persistence;

internal sealed class SeatReservationConfiguration : IEntityTypeConfiguration<SeatReservation>
{
    public const string UniqueReservationIndex = "unique_reservation_per_showtime_seat";

    public void Configure(EntityTypeBuilder<SeatReservation> builder)
    {
        builder.ToTable("seat_reservations");
        builder.HasKey(x => x.Id);
        // Sem FK: a sessão pertence ao módulo Catalog.
        builder.Property(x => x.ShowtimeId).IsRequired();
        builder.Property(x => x.SeatId).IsRequired();
        // Impede reservar o mesmo assento duas vezes na mesma sessão. Reservas excluídas não contam.
        builder.HasIndex(x => new { x.ShowtimeId, x.SeatId })
            .IsUnique()
            .HasFilter("\"DateDeleted\" IS NULL")
            .HasDatabaseName(UniqueReservationIndex);
        builder.HasOne<Seat>().WithMany().HasForeignKey(x => x.SeatId).OnDelete(DeleteBehavior.Restrict);
    }
}
