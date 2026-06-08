using WhatFits.Catalog.Domain.Enums;

namespace WhatFits.Catalog.Application.DTOs;

public record ReceiptLineDto(
    Guid ProductId,
    double Quantity,
    Unit Unit,
    decimal UnitPrice,
    decimal LineTotal);

public record ReceiptDto(
    Guid Id,
    Guid StoreId,
    DateTimeOffset PurchasedAt,
    IReadOnlyList<ReceiptLineDto> Lines,
    decimal Total,
    DateTimeOffset CreatedAt);

public record CreateReceiptLineRequest(
    Guid ProductId,
    double Quantity,
    Unit Unit,
    decimal UnitPrice);

public record CreateReceiptRequest(
    Guid StoreId,
    DateTimeOffset PurchasedAt,
    IReadOnlyList<CreateReceiptLineRequest> Lines);
