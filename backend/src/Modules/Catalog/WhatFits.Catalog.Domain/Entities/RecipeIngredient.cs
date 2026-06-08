using WhatFits.Catalog.Domain.Enums;

namespace WhatFits.Catalog.Domain.Entities;

/// <summary>
/// A single line of a <see cref="Recipe"/>: a generic ingredient with a required quantity.
/// Owned by the recipe aggregate (no independent lifecycle).
/// </summary>
public sealed class RecipeIngredient
{
    public Guid IngredientId { get; private set; }
    public double Quantity { get; private set; }
    public Unit Unit { get; private set; }

    // Required by EF Core
    private RecipeIngredient() { }

    public RecipeIngredient(Guid ingredientId, double quantity, Unit unit)
    {
        if (ingredientId == Guid.Empty) throw new ArgumentException("IngredientId is required.", nameof(ingredientId));
        if (quantity <= 0) throw new ArgumentException("Quantity must be positive.", nameof(quantity));

        IngredientId = ingredientId;
        Quantity = quantity;
        Unit = unit;
    }
}
