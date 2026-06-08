using WhatFits.Catalog.Domain.Entities;

namespace WhatFits.Catalog.Domain.Repositories;

public interface IIngredientRepository
{
    Task<IEnumerable<Ingredient>> GetAllAsync(string userId, CancellationToken ct = default);
    Task<Ingredient?> GetByIdForUserAsync(Guid id, string userId, CancellationToken ct = default);
    Task AddAsync(Ingredient ingredient, CancellationToken ct = default);
    void Update(Ingredient ingredient);
    void Remove(Ingredient ingredient);
    Task SaveChangesAsync(CancellationToken ct = default);
}
