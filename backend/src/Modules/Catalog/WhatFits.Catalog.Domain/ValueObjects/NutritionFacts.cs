namespace WhatFits.Catalog.Domain.ValueObjects;

/// <summary>
/// Nutritional values expressed per 100 g (solids) or per 100 ml (liquids).
/// Owned value object — persisted inline with its owner (Ingredient / Product).
/// All values are optional-by-default (0) so partial data is allowed.
/// </summary>
public sealed class NutritionFacts
{
    /// <summary>Energy in kilocalories (kcal).</summary>
    public double Energy { get; init; }

    /// <summary>Protein in grams.</summary>
    public double Protein { get; init; }

    /// <summary>Total carbohydrates in grams.</summary>
    public double Carbohydrates { get; init; }

    /// <summary>Of which sugars, in grams.</summary>
    public double Sugars { get; init; }

    /// <summary>Total fat in grams.</summary>
    public double Fat { get; init; }

    /// <summary>Of which saturated fat, in grams.</summary>
    public double SaturatedFat { get; init; }

    /// <summary>Dietary fibre in grams.</summary>
    public double Fiber { get; init; }

    /// <summary>Salt in grams.</summary>
    public double Salt { get; init; }

    /// <summary>An all-zero set of facts (used as a sensible default).</summary>
    public static NutritionFacts Empty => new();
}
