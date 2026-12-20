using Catalog.Domain.Showtimes;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Showtimes.Persistence;

public sealed class ShowtimeDbContext(DbContextOptions<ShowtimeDbContext> options) : DbContext(options)
{
    public DbSet<Showtime> Showtimes => Set<Showtime>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Showtime>(builder =>
        {
            builder.ToTable("showtimes");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.MovieId).IsRequired();
            builder.Property(x => x.RoomId).IsRequired();
            builder.Property(x => x.StartsAt).IsRequired();
            builder.Property(x => x.EndsAt).IsRequired();
            builder.Property(x => x.Format).HasConversion<string>().IsRequired().HasMaxLength(30);
            builder.Property(x => x.Language).HasConversion<string>().IsRequired().HasMaxLength(30);
            builder.Property(x => x.Status).HasConversion<string>().IsRequired().HasMaxLength(30);
            builder.OwnsOne(x => x.BasePrice, money =>
            {
                money.Property(x => x.Amount).HasColumnName("base_price_amount").IsRequired();
                money.Property(x => x.Currency).HasColumnName("base_price_currency").HasMaxLength(3).IsRequired();
            });
            builder.HasIndex(x => new { x.MovieId, x.StartsAt });
            builder.HasIndex(x => x.RoomId);
        });
    }
}
