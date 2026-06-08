using Microsoft.EntityFrameworkCore;
using WhatFits.Catalog.Domain.Entities;
using WhatFits.Catalog.Domain.Repositories;

namespace WhatFits.Catalog.Infrastructure.Persistence;

public sealed class ReceiptRepository(CatalogDbContext context) : IReceiptRepository
{
    public async Task<IEnumerable<Receipt>> GetAllAsync(string userId, CancellationToken ct = default) =>
        await context.Receipts
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.PurchasedAt)
            .ToListAsync(ct);

    public Task<Receipt?> GetByIdForUserAsync(Guid id, string userId, CancellationToken ct = default) =>
        context.Receipts.FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId, ct);

    public async Task AddAsync(Receipt receipt, CancellationToken ct = default) =>
        await context.Receipts.AddAsync(receipt, ct);

    public void Remove(Receipt receipt) =>
        context.Receipts.Remove(receipt);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        context.SaveChangesAsync(ct);
}
