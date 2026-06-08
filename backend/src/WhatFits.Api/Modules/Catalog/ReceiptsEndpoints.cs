using WhatFits.Catalog.Application.DTOs;
using WhatFits.Catalog.Application.UseCases;

namespace WhatFits.Api.Modules.Catalog;

public static class ReceiptsEndpoints
{
    public static IEndpointRouteBuilder MapReceiptsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/receipts")
            .RequireAuthorization()
            .WithTags("Receipts");

        group.MapGet("/", async (HttpContext ctx, ReceiptService service, CancellationToken ct) =>
            Results.Ok(await service.GetAllAsync(CatalogUser.Id(ctx), ct)));

        group.MapGet("/{id:guid}", async (HttpContext ctx, Guid id, ReceiptService service, CancellationToken ct) =>
        {
            var receipt = await service.GetByIdAsync(id, CatalogUser.Id(ctx), ct);
            return receipt is null ? Results.NotFound() : Results.Ok(receipt);
        });

        // Registering a receipt also generates price observations per line.
        group.MapPost("/", async (HttpContext ctx, CreateReceiptRequest request, ReceiptService service, CancellationToken ct) =>
        {
            var receipt = await service.CreateAsync(request, CatalogUser.Id(ctx), ct);
            return receipt is null
                ? Results.BadRequest(new { error = "Store or one of the products was not found." })
                : Results.Created($"/receipts/{receipt.Id}", receipt);
        });

        group.MapDelete("/{id:guid}", async (HttpContext ctx, Guid id, ReceiptService service, CancellationToken ct) =>
        {
            var deleted = await service.DeleteAsync(id, CatalogUser.Id(ctx), ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}
