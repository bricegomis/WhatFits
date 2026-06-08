using WhatFits.Catalog.Domain.Enums;

namespace WhatFits.Catalog.Application.DTOs;

public record ProductDto(
    Guid Id,
    Guid IngredientId,
    string Name,
    string? Brand,
    string? Barcode,
    Unit PricingUnit,
    double? PackageSize,
    NutritionFactsDto Nutrition,
    DateTimeOffset CreatedAt);

public record CreateProductRequest(
    Guid IngredientId,
    string Name,
    Unit PricingUnit,
    string? Brand = null,
    string? Barcode = null,
    double? PackageSize = null,
    NutritionFactsDto? Nutrition = null);

public record UpdateProductRequest(
    string? Name = null,
    string? Brand = null,
    string? Barcode = null,
    Unit? PricingUnit = null,
    double? PackageSize = null,
    NutritionFactsDto? Nutrition = null);
