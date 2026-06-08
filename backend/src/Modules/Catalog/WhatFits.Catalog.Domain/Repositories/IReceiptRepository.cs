using WhatFits.Catalog.Domain.Entities;

namespace WhatFits.Catalog.Domain.Repositories;

public interface IReceiptRepository
{
    Task<IEnumerable<Receipt>> GetAllAsync(string userId, CancellationToken ct = default);
    Task<Receipt?> GetByIdForUserAsync(Guid id, string userId, CancellationToken ct = default);
    Task AddAsync(Receipt receipt, CancellationToken ct = default);
    void Remove(Receipt receipt);
    Task SaveChangesAsync(CancellationToken ct = default);
}
