namespace WhatFits.Catalog.Domain.Enums;

/// <summary>
/// How a product is measured and priced.
/// Kilogram → price per kg, Liter → price per litre, Piece → price per unit/item.
/// </summary>
public enum Unit
{
    Kilogram,
    Liter,
    Piece
}
