using WhatFits.Catalog.Domain.Primitives;

namespace WhatFits.Catalog.Domain.Entities;

/// <summary>
/// A till receipt: the list of products bought at a given <see cref="Store"/> on a date.
/// Registering a receipt is the primary source of price observations (see PriceRecord).
/// </summary>
public sealed class Receipt : AggregateRoot
{
    private readonly List<ReceiptLine> _lines = [];

    public Guid Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public Guid StoreId { get; private set; }
    public DateTimeOffset PurchasedAt { get; private set; }
    public IReadOnlyList<ReceiptLine> Lines => _lines.AsReadOnly();
    public DateTimeOffset CreatedAt { get; private set; }

    public decimal Total => _lines.Sum(l => l.LineTotal);

    // Required by EF Core
    private Receipt() { }

    public static Receipt Create(
        string userId,
        Guid storeId,
        DateTimeOffset purchasedAt,
        IEnumerable<ReceiptLine> lines)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        if (storeId == Guid.Empty) throw new ArgumentException("StoreId is required.", nameof(storeId));

        var materialized = lines.ToList();
        if (materialized.Count == 0) throw new ArgumentException("A receipt must have at least one line.", nameof(lines));

        var receipt = new Receipt
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            StoreId = storeId,
            PurchasedAt = purchasedAt,
            CreatedAt = DateTimeOffset.UtcNow
        };
        receipt._lines.AddRange(materialized);
        return receipt;
    }
}
