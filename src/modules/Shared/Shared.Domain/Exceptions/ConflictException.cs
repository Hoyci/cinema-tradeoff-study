namespace Shared.Domain.Exceptions;

/// <summary>A operação conflita com o estado atual de outro recurso.</summary>
public class ConflictException(string message, Exception? innerException = null)
    : AppException(message, innerException);
