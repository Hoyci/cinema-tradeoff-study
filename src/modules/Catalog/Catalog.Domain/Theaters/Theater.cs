using Shared.Domain.Exceptions;
using Shared.Domain.Models;

namespace Catalog.Domain.Theaters;

public class Theater : Entity
{
    public string Name { get; private set; } = string.Empty;
    public string? Address { get; private set; }

    private Theater() { }

    public static Theater Create(string name, string? address)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidInputException("Name is required.", nameof(name));

        return new Theater
        {
            Name = name.Trim(),
            Address = string.IsNullOrWhiteSpace(address) ? null : address.Trim()
        };
    }
}
