using Catalog.Domain.Rooms;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Rooms.Persistence;

public sealed class RoomDbContext(DbContextOptions<RoomDbContext> options) : DbContext(options)
{
    public DbSet<Room> Rooms => Set<Room>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Room>(builder =>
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
        });
    }
}
