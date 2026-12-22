namespace Shared.Domain.Exceptions;

/// <summary>Os dados são válidos, mas uma regra de negócio impede a operação.</summary>
public class BusinessRuleException(string message) : AppException(message);
