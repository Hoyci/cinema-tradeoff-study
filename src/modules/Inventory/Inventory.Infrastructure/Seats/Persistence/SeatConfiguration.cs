using Inventory.Domain.Seats;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inventory.Infrastructure.Seats.Persistence;

internal sealed class SeatConfiguration : IEntityTypeConfiguration<Seat>
{
    public const string UniqueSeatIndex = "unique_seat_per_room";

    public void Configure(EntityTypeBuilder<Seat> builder)
    {
        builder.ToTable("seats");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.RoomId).IsRequired();
        builder.Property(x => x.Row).IsRequired();
        builder.Property(x => x.Number).IsRequired();
        builder.Property(x => x.Type).HasConversion<string>().IsRequired().HasMaxLength(30);
        builder.HasIndex(x => new { x.RoomId, x.Row, x.Number })
            .IsUnique()
            .HasFilter("\"DateDeleted\" IS NULL")
            .HasDatabaseName(UniqueSeatIndex);
    }   
}