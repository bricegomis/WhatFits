using WhatFits.Catalog.Domain.Entities;

namespace WhatFits.Catalog.Domain.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync(string userId, CancellationToken ct = default);
    Task<IEnumerable<Product>> GetByIngredientAsync(Guid ingredientId, string userId, CancellationToken ct = default);
    Task<Product?> GetByIdForUserAsync(Guid id, string userId, CancellationToken ct = default);
    Task<bool> ExistsForUserAsync(Guid id, string userId, CancellationToken ct = default);
    Task AddAsync(Product product, CancellationToken ct = default);
    void Update(Product product);
    void Remove(Product product);
    Task SaveChangesAsync(CancellationToken ct = default);
}
