namespace Shared.Domain.Exceptions;

/// <summary>
/// Base dos erros esperados da aplicação. A mensagem é devolvida ao cliente,
/// então não deve conter detalhes internos.
/// </summary>
public abstract class AppException(string message, Exception? innerException = null)
    : Exception(message, innerException);
