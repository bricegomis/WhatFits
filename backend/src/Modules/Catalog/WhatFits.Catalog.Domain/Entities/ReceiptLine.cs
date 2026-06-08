using WhatFits.Catalog.Domain.Enums;

namespace WhatFits.Catalog.Domain.Entities;

/// <summary>
/// A single purchased line of a <see cref="Receipt"/>: a product, the quantity bought,
/// and the price paid. Owned by the receipt aggregate.
/// </summary>
public sealed class ReceiptLine
{
    public Guid ProductId { get; private set; }
    public double Quantity { get; private set; }
    public Unit Unit { get; private set; }

    /// <summary>Price paid per <see cref="Unit"/> (e.g. €/kg).</summary>
    public decimal UnitPrice { get; private set; }

    /// <summary>Total paid for this line (Quantity × UnitPrice).</summary>
    public decimal LineTotal => Math.Round((decimal)Quantity * UnitPrice, 2);

    // Required by EF Core
    private ReceiptLine() { }

    public ReceiptLine(Guid productId, double quantity, Unit unit, decimal unitPrice)
    {
        if (productId == Guid.Empty) throw new ArgumentException("ProductId is required.", nameof(productId));
        if (quantity <= 0) throw new ArgumentException("Quantity must be positive.", nameof(quantity));
        if (unitPrice < 0) throw new ArgumentException("Unit price cannot be negative.", nameof(unitPrice));

        ProductId = productId;
        Quantity = quantity;
        Unit = unit;
        UnitPrice = unitPrice;
    }
}
