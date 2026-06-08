using WhatFits.Catalog.Application.DTOs;
using WhatFits.Catalog.Application.UseCases;

namespace WhatFits.Api.Modules.Catalog;

public static class StoresEndpoints
{
    public static IEndpointRouteBuilder MapStoresEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/stores")
            .RequireAuthorization()
            .WithTags("Stores");

        group.MapGet("/", async (HttpContext ctx, StoreService service, CancellationToken ct) =>
            Results.Ok(await service.GetAllAsync(CatalogUser.Id(ctx), ct)));

        group.MapGet("/{id:guid}", async (HttpContext ctx, Guid id, StoreService service, CancellationToken ct) =>
        {
            var store = await service.GetByIdAsync(id, CatalogUser.Id(ctx), ct);
            return store is null ? Results.NotFound() : Results.Ok(store);
        });

        group.MapPost("/", async (HttpContext ctx, CreateStoreRequest request, StoreService service, CancellationToken ct) =>
        {
            var store = await service.CreateAsync(request, CatalogUser.Id(ctx), ct);
            return Results.Created($"/stores/{store.Id}", store);
        });

        group.MapPut("/{id:guid}", async (HttpContext ctx, Guid id, UpdateStoreRequest request, StoreService service, CancellationToken ct) =>
        {
            var store = await service.UpdateAsync(id, request, CatalogUser.Id(ctx), ct);
            return store is null ? Results.NotFound() : Results.Ok(store);
        });

        group.MapDelete("/{id:guid}", async (HttpContext ctx, Guid id, StoreService service, CancellationToken ct) =>
        {
            var deleted = await service.DeleteAsync(id, CatalogUser.Id(ctx), ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}
