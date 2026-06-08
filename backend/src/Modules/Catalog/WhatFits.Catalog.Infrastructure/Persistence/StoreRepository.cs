using Microsoft.EntityFrameworkCore;
using WhatFits.Catalog.Domain.Entities;
using WhatFits.Catalog.Domain.Repositories;

namespace WhatFits.Catalog.Infrastructure.Persistence;

public sealed class StoreRepository(CatalogDbContext context) : IStoreRepository
{
    public async Task<IEnumerable<Store>> GetAllAsync(string userId, CancellationToken ct = default) =>
        await context.Stores
            .Where(s => s.UserId == userId)
            .OrderBy(s => s.Name)
            .ToListAsync(ct);

    public Task<Store?> GetByIdForUserAsync(Guid id, string userId, CancellationToken ct = default) =>
        context.Stores.FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId, ct);

    public Task<bool> ExistsForUserAsync(Guid id, string userId, CancellationToken ct = default) =>
        context.Stores.AnyAsync(s => s.Id == id && s.UserId == userId, ct);

    public async Task AddAsync(Store store, CancellationToken ct = default) =>
        await context.Stores.AddAsync(store, ct);

    public void Update(Store store) =>
        context.Stores.Update(store);

    public void Remove(Store store) =>
        context.Stores.Remove(store);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        context.SaveChangesAsync(ct);
}
