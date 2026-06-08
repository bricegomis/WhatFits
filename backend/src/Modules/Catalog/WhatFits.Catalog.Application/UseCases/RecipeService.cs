using WhatFits.Catalog.Application.DTOs;
using WhatFits.Catalog.Domain.Entities;
using WhatFits.Catalog.Domain.Repositories;

namespace WhatFits.Catalog.Application.UseCases;

/// <summary>Application service for recipes and their ingredient lines.</summary>
public sealed class RecipeService(IRecipeRepository repository)
{
    public async Task<IEnumerable<RecipeDto>> GetAllAsync(string userId, CancellationToken ct = default)
    {
        var recipes = await repository.GetAllAsync(userId, ct);
        return recipes.Select(ToDto);
    }

    public async Task<RecipeDto?> GetByIdAsync(Guid id, string userId, CancellationToken ct = default)
    {
        var recipe = await repository.GetByIdForUserAsync(id, userId, ct);
        return recipe is null ? null : ToDto(recipe);
    }

    public async Task<RecipeDto> CreateAsync(CreateRecipeRequest request, string userId, CancellationToken ct = default)
    {
        var recipe = Recipe.Create(
            userId,
            request.Name,
            request.Description,
            request.Servings,
            request.Ingredients.Select(ToDomain));

        await repository.AddAsync(recipe, ct);
        await repository.SaveChangesAsync(ct);

        return ToDto(recipe);
    }

    public async Task<RecipeDto?> UpdateAsync(Guid id, UpdateRecipeRequest request, string userId, CancellationToken ct = default)
    {
        var recipe = await repository.GetByIdForUserAsync(id, userId, ct);
        if (recipe is null) return null;

        recipe.Update(
            request.Name,
            request.Description,
            request.Servings,
            request.Ingredients?.Select(ToDomain));

        repository.Update(recipe);
        await repository.SaveChangesAsync(ct);

        return ToDto(recipe);
    }

    public async Task<bool> DeleteAsync(Guid id, string userId, CancellationToken ct = default)
    {
        var recipe = await repository.GetByIdForUserAsync(id, userId, ct);
        if (recipe is null) return false;

        repository.Remove(recipe);
        await repository.SaveChangesAsync(ct);
        return true;
    }

    private static RecipeIngredient ToDomain(RecipeIngredientDto d) =>
        new(d.IngredientId, d.Quantity, d.Unit);

    private static RecipeDto ToDto(Recipe r) =>
        new(r.Id, r.Name, r.Description, r.Servings,
            r.Ingredients.Select(i => new RecipeIngredientDto(i.IngredientId, i.Quantity, i.Unit)).ToList(),
            r.CreatedAt);
}
