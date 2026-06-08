using WhatFits.Catalog.Application.DTOs;
using WhatFits.Catalog.Application.UseCases;

namespace WhatFits.Api.Modules.Catalog;

public static class ProductsEndpoints
{
    public static IEndpointRouteBuilder MapProductsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/products")
            .RequireAuthorization()
            .WithTags("Products");

        group.MapGet("/", async (HttpContext ctx, Guid? ingredientId, ProductService service, CancellationToken ct) =>
            ingredientId is null
                ? Results.Ok(await service.GetAllAsync(CatalogUser.Id(ctx), ct))
                : Results.Ok(await service.GetByIngredientAsync(ingredientId.Value, CatalogUser.Id(ctx), ct)));

        group.MapGet("/{id:guid}", async (HttpContext ctx, Guid id, ProductService service, CancellationToken ct) =>
        {
            var product = await service.GetByIdAsync(id, CatalogUser.Id(ctx), ct);
            return product is null ? Results.NotFound() : Results.Ok(product);
        });

        group.MapGet("/{id:guid}/prices", async (HttpContext ctx, Guid id, Guid? storeId, PriceService service, CancellationToken ct) =>
            storeId is null
                ? Results.Ok(await service.GetByProductAsync(id, CatalogUser.Id(ctx), ct))
                : Results.Ok(await service.GetByProductAndStoreAsync(id, storeId.Value, CatalogUser.Id(ctx), ct)));

        group.MapPost("/", async (HttpContext ctx, CreateProductRequest request, ProductService service, CancellationToken ct) =>
        {
            var product = await service.CreateAsync(request, CatalogUser.Id(ctx), ct);
            return product is null
                ? Results.BadRequest(new { error = "Ingredient not found." })
                : Results.Created($"/products/{product.Id}", product);
        });

        group.MapPut("/{id:guid}", async (HttpContext ctx, Guid id, UpdateProductRequest request, ProductService service, CancellationToken ct) =>
        {
            var product = await service.UpdateAsync(id, request, CatalogUser.Id(ctx), ct);
            return product is null ? Results.NotFound() : Results.Ok(product);
        });

        group.MapDelete("/{id:guid}", async (HttpContext ctx, Guid id, ProductService service, CancellationToken ct) =>
        {
            var deleted = await service.DeleteAsync(id, CatalogUser.Id(ctx), ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}
