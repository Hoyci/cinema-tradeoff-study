using Microsoft.Extensions.DependencyInjection;

namespace Shared.Api.ExceptionHandling;

public static class ExceptionHandlingExtensions
{
    /// <summary>Registra o tratamento central. Também é preciso chamar app.UseExceptionHandler().</summary>
    public static IServiceCollection AddAppExceptionHandling(this IServiceCollection services)
    {
        services.AddProblemDetails();
        services.AddExceptionHandler<AppExceptionHandler>();
        return services;
    }
}
