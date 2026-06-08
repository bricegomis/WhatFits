using WhatFits.Catalog.Application.DTOs;
using WhatFits.Catalog.Domain.Entities;
using WhatFits.Catalog.Domain.Repositories;

namespace WhatFits.Catalog.Application.UseCases;

/// <summary>Read-side service to track a product's price history across stores.</summary>
public sealed class PriceService(IPriceRecordRepository repository)
{
    public async Task<IEnumerable<PriceRecordDto>> GetByProductAsync(Guid productId, string userId, CancellationToken ct = default)
    {
        var records = await repository.GetByProductAsync(productId, userId, ct);
        return records.Select(ToDto);
    }

    public async Task<IEnumerable<PriceRecordDto>> GetByProductAndStoreAsync(Guid productId, Guid storeId, string userId, CancellationToken ct = default)
    {
        var records = await repository.GetByProductAndStoreAsync(productId, storeId, userId, ct);
        return records.Select(ToDto);
    }

    private static PriceRecordDto ToDto(PriceRecord p) =>
        new(p.Id, p.ProductId, p.StoreId, p.UnitPrice, p.Unit, p.ObservedAt, p.ReceiptId);
}
