using WhatFits.Catalog.Domain.Primitives;

namespace WhatFits.Catalog.Domain.Entities;

/// <summary>
/// A store/shop where products are purchased (e.g. "Carrefour Lyon Part-Dieu").
/// Used to track product prices per store over time.
/// </summary>
public sealed class Store : AggregateRoot
{
    public Guid Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Location { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    // Required by EF Core
    private Store() { }

    public static Store Create(string userId, string name, string? location)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return new Store
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = name.Trim(),
            Location = string.IsNullOrWhiteSpace(location) ? null : location.Trim(),
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    public void Update(string? name, string? location)
    {
        if (!string.IsNullOrWhiteSpace(name)) Name = name.Trim();
        if (location is not null) Location = string.IsNullOrWhiteSpace(location) ? null : location.Trim();
    }
}
