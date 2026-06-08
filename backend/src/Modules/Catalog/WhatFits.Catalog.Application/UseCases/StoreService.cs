using WhatFits.Catalog.Application.DTOs;
using WhatFits.Catalog.Domain.Entities;
using WhatFits.Catalog.Domain.Repositories;

namespace WhatFits.Catalog.Application.UseCases;

/// <summary>Application service for stores.</summary>
public sealed class StoreService(IStoreRepository repository)
{
    public async Task<IEnumerable<StoreDto>> GetAllAsync(string userId, CancellationToken ct = default)
    {
        var stores = await repository.GetAllAsync(userId, ct);
        return stores.Select(ToDto);
    }

    public async Task<StoreDto?> GetByIdAsync(Guid id, string userId, CancellationToken ct = default)
    {
        var store = await repository.GetByIdForUserAsync(id, userId, ct);
        return store is null ? null : ToDto(store);
    }

    public async Task<StoreDto> CreateAsync(CreateStoreRequest request, string userId, CancellationToken ct = default)
    {
        var store = Store.Create(userId, request.Name, request.Location);

        await repository.AddAsync(store, ct);
        await repository.SaveChangesAsync(ct);

        return ToDto(store);
    }

    public async Task<StoreDto?> UpdateAsync(Guid id, UpdateStoreRequest request, string userId, CancellationToken ct = default)
    {
        var store = await repository.GetByIdForUserAsync(id, userId, ct);
        if (store is null) return null;

        store.Update(request.Name, request.Location);

        repository.Update(store);
        await repository.SaveChangesAsync(ct);

        return ToDto(store);
    }

    public async Task<bool> DeleteAsync(Guid id, string userId, CancellationToken ct = default)
    {
        var store = await repository.GetByIdForUserAsync(id, userId, ct);
        if (store is null) return false;

        repository.Remove(store);
        await repository.SaveChangesAsync(ct);
        return true;
    }

    private static StoreDto ToDto(Store s) =>
        new(s.Id, s.Name, s.Location, s.CreatedAt);
}
