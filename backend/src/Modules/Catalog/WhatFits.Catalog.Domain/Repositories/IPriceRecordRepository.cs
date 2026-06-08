using WhatFits.Catalog.Domain.Entities;

namespace WhatFits.Catalog.Domain.Repositories;

public interface IPriceRecordRepository
{
    Task<IEnumerable<PriceRecord>> GetByProductAsync(Guid productId, string userId, CancellationToken ct = default);
    Task<IEnumerable<PriceRecord>> GetByProductAndStoreAsync(Guid productId, Guid storeId, string userId, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<PriceRecord> records, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
