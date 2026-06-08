using Microsoft.EntityFrameworkCore;
using WhatFits.Catalog.Domain.Entities;
using WhatFits.Catalog.Domain.Repositories;

namespace WhatFits.Catalog.Infrastructure.Persistence;

public sealed class IngredientRepository(CatalogDbContext context) : IIngredientRepository
{
    public async Task<IEnumerable<Ingredient>> GetAllAsync(string userId, CancellationToken ct = default) =>
        await context.Ingredients
            .Where(i => i.UserId == userId)
            .OrderBy(i => i.Name)
            .ToListAsync(ct);

    public Task<Ingredient?> GetByIdForUserAsync(Guid id, string userId, CancellationToken ct = default) =>
        context.Ingredients.FirstOrDefaultAsync(i => i.Id == id && i.UserId == userId, ct);

    public async Task AddAsync(Ingredient ingredient, CancellationToken ct = default) =>
        await context.Ingredients.AddAsync(ingredient, ct);

    public void Update(Ingredient ingredient) =>
        context.Ingredients.Update(ingredient);

    public void Remove(Ingredient ingredient) =>
        context.Ingredients.Remove(ingredient);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        context.SaveChangesAsync(ct);
}
