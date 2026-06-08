using WhatFits.Catalog.Domain.Primitives;
using WhatFits.Catalog.Domain.ValueObjects;

namespace WhatFits.Catalog.Domain.Entities;

/// <summary>
/// Generic ingredient (e.g. "Flour", "Whole milk").
/// Acts as the canonical entity that one or more purchasable <see cref="Product"/> items refer to.
/// Carries reference nutrition facts (per 100 g/ml). Business rules live here.
/// </summary>
public sealed class Ingredient : AggregateRoot
{
    public Guid Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Category { get; private set; }
    public NutritionFacts Nutrition { get; private set; } = NutritionFacts.Empty;
    public DateTimeOffset CreatedAt { get; private set; }

    // Required by EF Core
    private Ingredient() { }

    public static Ingredient Create(string userId, string name, string? category, NutritionFacts? nutrition)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return new Ingredient
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = name.Trim(),
            Category = string.IsNullOrWhiteSpace(category) ? null : category.Trim(),
            Nutrition = nutrition ?? NutritionFacts.Empty,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    public void Update(string? name, string? category, NutritionFacts? nutrition)
    {
        if (!string.IsNullOrWhiteSpace(name)) Name = name.Trim();
        if (category is not null) Category = string.IsNullOrWhiteSpace(category) ? null : category.Trim();
        if (nutrition is not null) Nutrition = nutrition;
    }
}
