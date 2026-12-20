using Catalog.Domain.Theaters;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Theaters.Persistence;

public sealed class TheaterDbContext(DbContextOptions<TheaterDbContext> options) : DbContext(options)
{
    public DbSet<Theater> Theaters => Set<Theater>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Theater>(builder =>
        {
            builder.ToTable("theaters");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(150);
            builder.Property(x => x.Address).HasMaxLength(300);
        });
    }
}
