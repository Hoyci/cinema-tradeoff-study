using Catalog.Domain.Showtimes;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Showtimes.Persistence;

public sealed class ShowtimeSeatDbContext(DbContextOptions<ShowtimeSeatDbContext> options) : DbContext(options)
{
    public DbSet<ShowtimeSeat> ShowtimeSeats => Set<ShowtimeSeat>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ShowtimeSeat>(builder =>
        {
            builder.ToTable("showtime_seats");
            builder.HasKey(x => new { x.ShowtimeId, x.RoomSeatId });
            builder.Property(x => x.ShowtimeId).IsRequired();
            builder.Property(x => x.RoomSeatId).IsRequired();
            builder.Property(x => x.Status).HasConversion<string>().IsRequired().HasMaxLength(20);
        });
    }
}
