namespace Shared.Domain.Exceptions;

/// <summary>Um valor informado é inválido por si só, independentemente do estado do sistema.</summary>
public class InvalidInputException(string message, string field) : AppException(message)
{
    public string Field { get; } = field;
}
