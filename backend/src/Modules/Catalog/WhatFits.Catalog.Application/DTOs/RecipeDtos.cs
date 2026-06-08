using WhatFits.Catalog.Domain.Enums;

namespace WhatFits.Catalog.Application.DTOs;

public record RecipeIngredientDto(
    Guid IngredientId,
    double Quantity,
    Unit Unit);

public record RecipeDto(
    Guid Id,
    string Name,
    string? Description,
    int Servings,
    IReadOnlyList<RecipeIngredientDto> Ingredients,
    DateTimeOffset CreatedAt);

public record CreateRecipeRequest(
    string Name,
    int Servings,
    IReadOnlyList<RecipeIngredientDto> Ingredients,
    string? Description = null);

public record UpdateRecipeRequest(
    string? Name = null,
    string? Description = null,
    int? Servings = null,
    IReadOnlyList<RecipeIngredientDto>? Ingredients = null);
