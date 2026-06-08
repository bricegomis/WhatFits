using WhatFits.Catalog.Domain.Enums;

namespace WhatFits.Catalog.Application.DTOs;

public record PriceRecordDto(
    Guid Id,
    Guid ProductId,
    Guid StoreId,
    decimal UnitPrice,
    Unit Unit,
    DateTimeOffset ObservedAt,
    Guid? ReceiptId);
