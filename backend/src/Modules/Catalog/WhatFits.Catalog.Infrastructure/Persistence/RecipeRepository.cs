using Microsoft.EntityFrameworkCore;
using WhatFits.Catalog.Domain.Entities;
using WhatFits.Catalog.Domain.Repositories;

namespace WhatFits.Catalog.Infrastructure.Persistence;

public sealed class RecipeRepository(CatalogDbContext context) : IRecipeRepository
{
    public async Task<IEnumerable<Recipe>> GetAllAsync(string userId, CancellationToken ct = default) =>
        await context.Recipes
            .Where(r => r.UserId == userId)
            .OrderBy(r => r.Name)
            .ToListAsync(ct);

    public Task<Recipe?> GetByIdForUserAsync(Guid id, string userId, CancellationToken ct = default) =>
        context.Recipes.FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId, ct);

    public async Task AddAsync(Recipe recipe, CancellationToken ct = default) =>
        await context.Recipes.AddAsync(recipe, ct);

    public void Update(Recipe recipe) =>
        context.Recipes.Update(recipe);

    public void Remove(Recipe recipe) =>
        context.Recipes.Remove(recipe);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        context.SaveChangesAsync(ct);
}
