namespace Shared.Domain.Exceptions;

/// <summary>O recurso pedido não existe.</summary>
public class NotFoundException(string resource, object id)
    : AppException($"{resource} '{id}' was not found.");
