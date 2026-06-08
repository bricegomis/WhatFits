using WhatFits.Catalog.Application.DTOs;
using WhatFits.Catalog.Application.UseCases;

namespace WhatFits.Api.Modules.Catalog;

public static class RecipesEndpoints
{
    public static IEndpointRouteBuilder MapRecipesEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/recipes")
            .RequireAuthorization()
            .WithTags("Recipes");

        group.MapGet("/", async (HttpContext ctx, RecipeService service, CancellationToken ct) =>
            Results.Ok(await service.GetAllAsync(CatalogUser.Id(ctx), ct)));

        group.MapGet("/{id:guid}", async (HttpContext ctx, Guid id, RecipeService service, CancellationToken ct) =>
        {
            var recipe = await service.GetByIdAsync(id, CatalogUser.Id(ctx), ct);
            return recipe is null ? Results.NotFound() : Results.Ok(recipe);
        });

        group.MapPost("/", async (HttpContext ctx, CreateRecipeRequest request, RecipeService service, CancellationToken ct) =>
        {
            var recipe = await service.CreateAsync(request, CatalogUser.Id(ctx), ct);
            return Results.Created($"/recipes/{recipe.Id}", recipe);
        });

        group.MapPut("/{id:guid}", async (HttpContext ctx, Guid id, UpdateRecipeRequest request, RecipeService service, CancellationToken ct) =>
        {
            var recipe = await service.UpdateAsync(id, request, CatalogUser.Id(ctx), ct);
            return recipe is null ? Results.NotFound() : Results.Ok(recipe);
        });

        group.MapDelete("/{id:guid}", async (HttpContext ctx, Guid id, RecipeService service, CancellationToken ct) =>
        {
            var deleted = await service.DeleteAsync(id, CatalogUser.Id(ctx), ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}
