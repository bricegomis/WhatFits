namespace WhatFits.Catalog.Application.DTOs;

public record IngredientDto(
    Guid Id,
    string Name,
    string? Category,
    NutritionFactsDto Nutrition,
    DateTimeOffset CreatedAt);

public record CreateIngredientRequest(
    string Name,
    string? Category = null,
    NutritionFactsDto? Nutrition = null);

public record UpdateIngredientRequest(
    string? Name = null,
    string? Category = null,
    NutritionFactsDto? Nutrition = null);
