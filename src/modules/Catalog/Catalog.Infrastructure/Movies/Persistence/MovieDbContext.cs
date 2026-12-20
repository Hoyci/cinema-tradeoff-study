using Catalog.Domain.Movies;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Catalog.Infrastructure.Movies.Persistence;

public sealed class MovieDbContext(DbContextOptions<MovieDbContext> options) : DbContext(options)
{
    public DbSet<Movie> Movies => Set<Movie>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Movie>(builder =>
        {
            builder.ToTable("movies");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
            builder.Property(x => x.OriginalTitle).HasMaxLength(200);
            builder.Property(x => x.Synopsis).HasMaxLength(2000);
            builder.Property(x => x.DurationMinutes).IsRequired();
            builder.Property(x => x.ReleaseDate).IsRequired();
            builder.Property(x => x.Status).HasConversion<string>().IsRequired().HasMaxLength(30);
            builder.Property(x => x.AgeRating).HasConversion<string>().IsRequired().HasMaxLength(30);
            var genresComparer = new ValueComparer<List<string>>(
                (a, b) => a == null ? b == null : b != null && a.SequenceEqual(b),
                v => v == null ? 0 : v.Aggregate(0, (hash, genre) => HashCode.Combine(hash, genre.GetHashCode())),
                v => v == null ? new List<string>() : v.ToList());

            builder.Property(x => x.Genres)
                .HasConversion(
                    v => string.Join(';', v),
                    v => v.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList())
                .Metadata.SetValueComparer(genresComparer);
        });
    }
}
