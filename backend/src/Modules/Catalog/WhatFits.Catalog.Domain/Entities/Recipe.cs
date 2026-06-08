using WhatFits.Catalog.Domain.Primitives;

namespace WhatFits.Catalog.Domain.Entities;

/// <summary>
/// A recipe built from generic <see cref="Ingredient"/> items and their quantities.
/// The ingredient lines are part of this aggregate and managed exclusively through it.
/// </summary>
public sealed class Recipe : AggregateRoot
{
    private readonly List<RecipeIngredient> _ingredients = [];

    public Guid Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public int Servings { get; private set; }
    public IReadOnlyList<RecipeIngredient> Ingredients => _ingredients.AsReadOnly();
    public DateTimeOffset CreatedAt { get; private set; }

    // Required by EF Core
    private Recipe() { }

    public static Recipe Create(
        string userId,
        string name,
        string? description,
        int servings,
        IEnumerable<RecipeIngredient> ingredients)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (servings <= 0) throw new ArgumentException("Servings must be positive.", nameof(servings));

        var recipe = new Recipe
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = name.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            Servings = servings,
            CreatedAt = DateTimeOffset.UtcNow
        };
        recipe._ingredients.AddRange(ingredients);
        return recipe;
    }

    public void Update(string? name, string? description, int? servings, IEnumerable<RecipeIngredient>? ingredients)
    {
        if (!string.IsNullOrWhiteSpace(name)) Name = name.Trim();
        if (description is not null) Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        if (servings is > 0) Servings = servings.Value;

        if (ingredients is not null)
        {
            _ingredients.Clear();
            _ingredients.AddRange(ingredients);
        }
    }
}
