using Catalog.Application.Movies.Interfaces;
using Catalog.Application.Movies.Services;
using Catalog.Application.Rooms.Interfaces;
using Catalog.Application.Rooms.Services;
using Catalog.Application.Showtimes.Interfaces;
using Catalog.Application.Showtimes.Services;
using Catalog.Application.Theaters.Interfaces;
using Catalog.Application.Theaters.Services;
using Catalog.Infrastructure.Movies.Persistence;
using Catalog.Infrastructure.Movies.Repositories;
using Catalog.Infrastructure.Rooms.Persistence;
using Catalog.Infrastructure.Rooms.Repositories;
using Catalog.Infrastructure.Showtimes.Persistence;
using Catalog.Infrastructure.Showtimes.Repositories;
using Catalog.Infrastructure.Theaters.Persistence;
using Catalog.Infrastructure.Theaters.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Catalog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Catalog");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Connection string 'Catalog' not found.");

        services.AddDbContext<MovieDbContext>(options => options.UseNpgsql(connectionString));
        services.AddDbContext<TheaterDbContext>(options => options.UseNpgsql(connectionString));
        services.AddDbContext<RoomDbContext>(options => options.UseNpgsql(connectionString));
        services.AddDbContext<ShowtimeDbContext>(options => options.UseNpgsql(connectionString));
        services.AddDbContext<ShowtimeSeatDbContext>(options => options.UseNpgsql(connectionString));

        services.AddScoped<IMovieService, MovieService>();
        services.AddScoped<IMovieRepository, MovieRepository>();

        services.AddScoped<ITheaterService, TheaterService>();
        services.AddScoped<ITheaterRepository, TheaterRepository>();

        services.AddScoped<IRoomService, RoomService>();
        services.AddScoped<IRoomRepository, RoomRepository>();

        services.AddScoped<IShowtimeService, ShowtimeService>();
        services.AddScoped<IShowtimeRepository, ShowtimeRepository>();
        services.AddScoped<IShowtimeSeatRepository, ShowtimeSeatRepository>();

        return services;
    }
}
