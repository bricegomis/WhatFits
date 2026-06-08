using WhatFits.Catalog.Domain.Entities;

namespace WhatFits.Catalog.Domain.Repositories;

public interface IRecipeRepository
{
    Task<IEnumerable<Recipe>> GetAllAsync(string userId, CancellationToken ct = default);
    Task<Recipe?> GetByIdForUserAsync(Guid id, string userId, CancellationToken ct = default);
    Task AddAsync(Recipe recipe, CancellationToken ct = default);
    void Update(Recipe recipe);
    void Remove(Recipe recipe);
    Task SaveChangesAsync(CancellationToken ct = default);
}
