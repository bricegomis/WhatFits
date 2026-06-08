using WhatFits.Catalog.Domain.Enums;
using WhatFits.Catalog.Domain.Primitives;

namespace WhatFits.Catalog.Domain.Entities;

/// <summary>
/// A single observation of a product's price at a store on a given date.
/// Built from receipts (or entered manually) to track how a product's price
/// evolves across stores and time.
/// </summary>
public sealed class PriceRecord : AggregateRoot
{
    public Guid Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public Guid ProductId { get; private set; }
    public Guid StoreId { get; private set; }

    /// <summary>Observed price per <see cref="Unit"/> (e.g. €/kg).</summary>
    public decimal UnitPrice { get; private set; }
    public Unit Unit { get; private set; }
    public DateTimeOffset ObservedAt { get; private set; }

    /// <summary>Receipt this observation was derived from, when applicable.</summary>
    public Guid? ReceiptId { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    // Required by EF Core
    private PriceRecord() { }

    public static PriceRecord Create(
        string userId,
        Guid productId,
        Guid storeId,
        decimal unitPrice,
        Unit unit,
        DateTimeOffset observedAt,
        Guid? receiptId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        if (productId == Guid.Empty) throw new ArgumentException("ProductId is required.", nameof(productId));
        if (storeId == Guid.Empty) throw new ArgumentException("StoreId is required.", nameof(storeId));
        if (unitPrice < 0) throw new ArgumentException("Unit price cannot be negative.", nameof(unitPrice));

        return new PriceRecord
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ProductId = productId,
            StoreId = storeId,
            UnitPrice = unitPrice,
            Unit = unit,
            ObservedAt = observedAt,
            ReceiptId = receiptId,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }
}
