using Catalog.Domain.Rooms;
using Catalog.Domain.Theaters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Catalog.Infrastructure.Rooms.Persistence;

internal sealed class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.ToTable("rooms");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TheaterId).IsRequired();
        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Type).HasConversion<string>().IsRequired().HasMaxLength(30);
        builder.Property(x => x.Status).HasConversion<string>().IsRequired().HasMaxLength(30);
        builder.OwnsMany(x => x.Seats, seats =>
        {
            seats.ToTable("room_seats");
            seats.WithOwner().HasForeignKey("RoomId");
            seats.Property(x => x.Id).ValueGeneratedOnAdd();
            seats.HasKey(x => x.Id);
            seats.Property(x => x.Row).IsRequired().HasMaxLength(10);
            seats.Property(x => x.Number).IsRequired();
            seats.Property(x => x.Type).HasConversion<string>().IsRequired().HasMaxLength(30);
            seats.Ignore(x => x.Code);
            seats.HasIndex("RoomId", nameof(RoomSeat.Row), nameof(RoomSeat.Number)).IsUnique();
        });
        builder.Navigation(x => x.Seats).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasIndex(x => x.TheaterId);
        builder.HasOne<Theater>().WithMany().HasForeignKey(x => x.TheaterId);
    }
}
