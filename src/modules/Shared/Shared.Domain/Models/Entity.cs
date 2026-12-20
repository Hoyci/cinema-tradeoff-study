namespace Shared.Domain.Models;

public abstract class Entity : IEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    public DateTime? DateUpdated { get; private set; }
    public DateTime? DateDeleted { get; private set; }
    public bool IsDeleted => DateDeleted.HasValue;
    public void Disable()
    {
        if (IsDeleted) return;

        DateUpdated = DateTime.UtcNow;
        DateDeleted = DateTime.UtcNow;
    }

    public void Restore()
    {
        if (!IsDeleted) return;

        DateUpdated = DateTime.UtcNow;
        DateDeleted = null;
    }
}
