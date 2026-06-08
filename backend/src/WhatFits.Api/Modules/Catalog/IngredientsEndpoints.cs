using WhatFits.Catalog.Application.DTOs;
using WhatFits.Catalog.Application.UseCases;

namespace WhatFits.Api.Modules.Catalog;

public static class IngredientsEndpoints
{
    public static IEndpointRouteBuilder MapIngredientsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/ingredients")
            .RequireAuthorization()
            .WithTags("Ingredients");

        group.MapGet("/", async (HttpContext ctx, IngredientService service, CancellationToken ct) =>
            Results.Ok(await service.GetAllAsync(CatalogUser.Id(ctx), ct)));

        group.MapGet("/{id:guid}", async (HttpContext ctx, Guid id, IngredientService service, CancellationToken ct) =>
        {
            var ingredient = await service.GetByIdAsync(id, CatalogUser.Id(ctx), ct);
            return ingredient is null ? Results.NotFound() : Results.Ok(ingredient);
        });

        group.MapPost("/", async (HttpContext ctx, CreateIngredientRequest request, IngredientService service, CancellationToken ct) =>
        {
            var ingredient = await service.CreateAsync(request, CatalogUser.Id(ctx), ct);
            return Results.Created($"/ingredients/{ingredient.Id}", ingredient);
        });

        group.MapPut("/{id:guid}", async (HttpContext ctx, Guid id, UpdateIngredientRequest request, IngredientService service, CancellationToken ct) =>
        {
            var ingredient = await service.UpdateAsync(id, request, CatalogUser.Id(ctx), ct);
            return ingredient is null ? Results.NotFound() : Results.Ok(ingredient);
        });

        group.MapDelete("/{id:guid}", async (HttpContext ctx, Guid id, IngredientService service, CancellationToken ct) =>
        {
            var deleted = await service.DeleteAsync(id, CatalogUser.Id(ctx), ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}
