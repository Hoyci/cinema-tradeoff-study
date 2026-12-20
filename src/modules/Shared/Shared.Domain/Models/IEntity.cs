namespace Shared.Domain.Models;

public interface IEntity
{
    Guid Id { get; }
    DateTime DateCreated { get; }
    DateTime? DateUpdated { get; }
    DateTime? DateDeleted { get; }
    bool IsDeleted { get; }
}
