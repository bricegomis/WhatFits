using Microsoft.EntityFrameworkCore;
using WhatFits.Catalog.Domain.Entities;
using WhatFits.Catalog.Domain.Repositories;

namespace WhatFits.Catalog.Infrastructure.Persistence;

public sealed class ProductRepository(CatalogDbContext context) : IProductRepository
{
    public async Task<IEnumerable<Product>> GetAllAsync(string userId, CancellationToken ct = default) =>
        await context.Products
            .Where(p => p.UserId == userId)
            .OrderBy(p => p.Name)
            .ToListAsync(ct);

    public async Task<IEnumerable<Product>> GetByIngredientAsync(Guid ingredientId, string userId, CancellationToken ct = default) =>
        await context.Products
            .Where(p => p.IngredientId == ingredientId && p.UserId == userId)
            .OrderBy(p => p.Name)
            .ToListAsync(ct);

    public Task<Product?> GetByIdForUserAsync(Guid id, string userId, CancellationToken ct = default) =>
        context.Products.FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId, ct);

    public Task<bool> ExistsForUserAsync(Guid id, string userId, CancellationToken ct = default) =>
        context.Products.AnyAsync(p => p.Id == id && p.UserId == userId, ct);

    public async Task AddAsync(Product product, CancellationToken ct = default) =>
        await context.Products.AddAsync(product, ct);

    public void Update(Product product) =>
        context.Products.Update(product);

    public void Remove(Product product) =>
        context.Products.Remove(product);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        context.SaveChangesAsync(ct);
}
