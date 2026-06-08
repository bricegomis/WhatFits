using WhatFits.Catalog.Domain.Entities;

namespace WhatFits.Catalog.Domain.Repositories;

public interface IStoreRepository
{
    Task<IEnumerable<Store>> GetAllAsync(string userId, CancellationToken ct = default);
    Task<Store?> GetByIdForUserAsync(Guid id, string userId, CancellationToken ct = default);
    Task<bool> ExistsForUserAsync(Guid id, string userId, CancellationToken ct = default);
    Task AddAsync(Store store, CancellationToken ct = default);
    void Update(Store store);
    void Remove(Store store);
    Task SaveChangesAsync(CancellationToken ct = default);
}
