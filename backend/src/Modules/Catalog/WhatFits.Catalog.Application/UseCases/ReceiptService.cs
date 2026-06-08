using WhatFits.Catalog.Application.DTOs;
using WhatFits.Catalog.Domain.Entities;
using WhatFits.Catalog.Domain.Repositories;

namespace WhatFits.Catalog.Application.UseCases;

/// <summary>
/// Application service for till receipts.
/// Registering a receipt also generates a <see cref="PriceRecord"/> per line so that
/// product prices can be tracked per store over time.
/// </summary>
public sealed class ReceiptService(
    IReceiptRepository repository,
    IStoreRepository storeRepository,
    IProductRepository productRepository,
    IPriceRecordRepository priceRecordRepository)
{
    public async Task<IEnumerable<ReceiptDto>> GetAllAsync(string userId, CancellationToken ct = default)
    {
        var receipts = await repository.GetAllAsync(userId, ct);
        return receipts.Select(ToDto);
    }

    public async Task<ReceiptDto?> GetByIdAsync(Guid id, string userId, CancellationToken ct = default)
    {
        var receipt = await repository.GetByIdForUserAsync(id, userId, ct);
        return receipt is null ? null : ToDto(receipt);
    }

    /// <summary>
    /// Registers a receipt and derives price observations from it.
    /// Returns null when the store or any referenced product does not exist for the user.
    /// </summary>
    public async Task<ReceiptDto?> CreateAsync(CreateReceiptRequest request, string userId, CancellationToken ct = default)
    {
        if (!await storeRepository.ExistsForUserAsync(request.StoreId, userId, ct))
            return null;

        foreach (var line in request.Lines)
        {
            if (!await productRepository.ExistsForUserAsync(line.ProductId, userId, ct))
                return null;
        }

        var receipt = Receipt.Create(
            userId,
            request.StoreId,
            request.PurchasedAt,
            request.Lines.Select(l => new ReceiptLine(l.ProductId, l.Quantity, l.Unit, l.UnitPrice)));

        await repository.AddAsync(receipt, ct);
        await repository.SaveChangesAsync(ct);

        var priceRecords = receipt.Lines.Select(l => PriceRecord.Create(
            userId,
            l.ProductId,
            receipt.StoreId,
            l.UnitPrice,
            l.Unit,
            receipt.PurchasedAt,
            receipt.Id));

        await priceRecordRepository.AddRangeAsync(priceRecords, ct);
        await priceRecordRepository.SaveChangesAsync(ct);

        return ToDto(receipt);
    }

    public async Task<bool> DeleteAsync(Guid id, string userId, CancellationToken ct = default)
    {
        var receipt = await repository.GetByIdForUserAsync(id, userId, ct);
        if (receipt is null) return false;

        repository.Remove(receipt);
        await repository.SaveChangesAsync(ct);
        return true;
    }

    private static ReceiptDto ToDto(Receipt r) =>
        new(r.Id, r.StoreId, r.PurchasedAt,
            r.Lines.Select(l => new ReceiptLineDto(l.ProductId, l.Quantity, l.Unit, l.UnitPrice, l.LineTotal)).ToList(),
            r.Total, r.CreatedAt);
}
