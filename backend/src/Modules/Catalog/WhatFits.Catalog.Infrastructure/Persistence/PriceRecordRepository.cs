using Microsoft.EntityFrameworkCore;
using WhatFits.Catalog.Domain.Entities;
using WhatFits.Catalog.Domain.Repositories;

namespace WhatFits.Catalog.Infrastructure.Persistence;

public sealed class PriceRecordRepository(CatalogDbContext context) : IPriceRecordRepository
{
    public async Task<IEnumerable<PriceRecord>> GetByProductAsync(Guid productId, string userId, CancellationToken ct = default) =>
        await context.PriceRecords
            .Where(p => p.ProductId == productId && p.UserId == userId)
            .OrderByDescending(p => p.ObservedAt)
            .ToListAsync(ct);

    public async Task<IEnumerable<PriceRecord>> GetByProductAndStoreAsync(Guid productId, Guid storeId, string userId, CancellationToken ct = default) =>
        await context.PriceRecords
            .Where(p => p.ProductId == productId && p.StoreId == storeId && p.UserId == userId)
            .OrderByDescending(p => p.ObservedAt)
            .ToListAsync(ct);

    public async Task AddRangeAsync(IEnumerable<PriceRecord> records, CancellationToken ct = default) =>
        await context.PriceRecords.AddRangeAsync(records, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        context.SaveChangesAsync(ct);
}
