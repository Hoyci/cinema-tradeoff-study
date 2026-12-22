using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Shared.Domain.Exceptions;

namespace Shared.Api.ExceptionHandling;

/// <summary>Único lugar que traduz os erros da aplicação em respostas HTTP.</summary>
internal sealed class AppExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<AppExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        // Qualquer outra exceção é um bug ou falha de infraestrutura: false deixa o
        // middleware registrar o erro e responder um 500 sem expor detalhes.
        if (exception is not AppException appException)
            return false;

        var statusCode = appException switch
        {
            InvalidInputException => StatusCodes.Status400BadRequest,
            NotFoundException => StatusCodes.Status404NotFound,
            ConflictException => StatusCodes.Status409Conflict,
            BusinessRuleException => StatusCodes.Status422UnprocessableEntity,
            _ => StatusCodes.Status400BadRequest
        };

        logger.LogInformation(
            "Request rejected with {StatusCode}: {Message}", statusCode, appException.Message);

        httpContext.Response.StatusCode = statusCode;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = CreateProblemDetails(appException, statusCode)
        });
    }

    private static ProblemDetails CreateProblemDetails(AppException exception, int statusCode)
    {
        // Mesmo formato que o [ApiController] usa quando a validação do DTO falha.
        if (exception is InvalidInputException invalidInput)
        {
            return new HttpValidationProblemDetails(new Dictionary<string, string[]>
            {
                [invalidInput.Field] = [invalidInput.Message]
            })
            {
                Status = statusCode
            };
        }

        return new ProblemDetails { Status = statusCode, Detail = exception.Message };
    }
}
