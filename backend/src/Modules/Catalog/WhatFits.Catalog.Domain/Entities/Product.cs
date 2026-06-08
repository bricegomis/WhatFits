using WhatFits.Catalog.Domain.Enums;
using WhatFits.Catalog.Domain.Primitives;
using WhatFits.Catalog.Domain.ValueObjects;

namespace WhatFits.Catalog.Domain.Entities;

/// <summary>
/// A concrete purchasable article (e.g. "Organic Flour 1 kg — Carrefour brand").
/// Always linked to a generic <see cref="Ingredient"/>.
/// Priced by <see cref="Unit"/> (per kg / per litre / per piece) and may carry
/// its own nutrition facts that refine the ingredient's reference values.
/// </summary>
public sealed class Product : AggregateRoot
{
    public Guid Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public Guid IngredientId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Brand { get; private set; }
    public string? Barcode { get; private set; }

    /// <summary>Unit the product is priced/measured in.</summary>
    public Unit PricingUnit { get; private set; }

    /// <summary>Package size expressed in <see cref="PricingUnit"/> (e.g. 1.0 for a 1 kg bag). Optional.</summary>
    public double? PackageSize { get; private set; }

    /// <summary>Product-specific nutrition facts (per 100 g/ml). Defaults to the ingredient's reference values.</summary>
    public NutritionFacts Nutrition { get; private set; } = NutritionFacts.Empty;

    public DateTimeOffset CreatedAt { get; private set; }

    // Required by EF Core
    private Product() { }

    public static Product Create(
        string userId,
        Guid ingredientId,
        string name,
        string? brand,
        string? barcode,
        Unit pricingUnit,
        double? packageSize,
        NutritionFacts? nutrition)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (ingredientId == Guid.Empty) throw new ArgumentException("IngredientId is required.", nameof(ingredientId));
        if (packageSize is <= 0) throw new ArgumentException("Package size must be positive.", nameof(packageSize));

        return new Product
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            IngredientId = ingredientId,
            Name = name.Trim(),
            Brand = string.IsNullOrWhiteSpace(brand) ? null : brand.Trim(),
            Barcode = string.IsNullOrWhiteSpace(barcode) ? null : barcode.Trim(),
            PricingUnit = pricingUnit,
            PackageSize = packageSize,
            Nutrition = nutrition ?? NutritionFacts.Empty,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    public void Update(
        string? name,
        string? brand,
        string? barcode,
        Unit? pricingUnit,
        double? packageSize,
        NutritionFacts? nutrition)
    {
        if (!string.IsNullOrWhiteSpace(name)) Name = name.Trim();
        if (brand is not null) Brand = string.IsNullOrWhiteSpace(brand) ? null : brand.Trim();
        if (barcode is not null) Barcode = string.IsNullOrWhiteSpace(barcode) ? null : barcode.Trim();
        if (pricingUnit.HasValue) PricingUnit = pricingUnit.Value;
        if (packageSize is > 0) PackageSize = packageSize;
        if (nutrition is not null) Nutrition = nutrition;
    }
}
