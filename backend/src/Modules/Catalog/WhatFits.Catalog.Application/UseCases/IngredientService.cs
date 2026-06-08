using WhatFits.Catalog.Application.DTOs;
using WhatFits.Catalog.Domain.Entities;
using WhatFits.Catalog.Domain.Repositories;

namespace WhatFits.Catalog.Application.UseCases;

/// <summary>
/// Application service for generic ingredients.
/// Orchestrates use cases; business rules live in <see cref="Ingredient"/>.
/// </summary>
public sealed class IngredientService(IIngredientRepository repository)
{
    public async Task<IEnumerable<IngredientDto>> GetAllAsync(string userId, CancellationToken ct = default)
    {
        var ingredients = await repository.GetAllAsync(userId, ct);
        return ingredients.Select(ToDto);
    }

    public async Task<IngredientDto?> GetByIdAsync(Guid id, string userId, CancellationToken ct = default)
    {
        var ingredient = await repository.GetByIdForUserAsync(id, userId, ct);
        return ingredient is null ? null : ToDto(ingredient);
    }

    public async Task<IngredientDto> CreateAsync(CreateIngredientRequest request, string userId, CancellationToken ct = default)
    {
        var ingredient = Ingredient.Create(userId, request.Name, request.Category, request.Nutrition.ToDomain());

        await repository.AddAsync(ingredient, ct);
        await repository.SaveChangesAsync(ct);

        return ToDto(ingredient);
    }

    public async Task<IngredientDto?> UpdateAsync(Guid id, UpdateIngredientRequest request, string userId, CancellationToken ct = default)
    {
        var ingredient = await repository.GetByIdForUserAsync(id, userId, ct);
        if (ingredient is null) return null;

        ingredient.Update(request.Name, request.Category, request.Nutrition?.ToDomain());

        repository.Update(ingredient);
        await repository.SaveChangesAsync(ct);

        return ToDto(ingredient);
    }

    public async Task<bool> DeleteAsync(Guid id, string userId, CancellationToken ct = default)
    {
        var ingredient = await repository.GetByIdForUserAsync(id, userId, ct);
        if (ingredient is null) return false;

        repository.Remove(ingredient);
        await repository.SaveChangesAsync(ct);
        return true;
    }

    private static IngredientDto ToDto(Ingredient i) =>
        new(i.Id, i.Name, i.Category, i.Nutrition.ToDto(), i.CreatedAt);
}
