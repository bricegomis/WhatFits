namespace WhatFits.Catalog.Application.DTOs;

public record StoreDto(
    Guid Id,
    string Name,
    string? Location,
    DateTimeOffset CreatedAt);

public record CreateStoreRequest(
    string Name,
    string? Location = null);

public record UpdateStoreRequest(
    string? Name = null,
    string? Location = null);
