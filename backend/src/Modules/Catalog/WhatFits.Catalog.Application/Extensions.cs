using Microsoft.Extensions.DependencyInjection;
using WhatFits.Catalog.Application.UseCases;

namespace WhatFits.Catalog.Application;

public static class Extensions
{
    public static IServiceCollection AddCatalogApplication(this IServiceCollection services)
    {
        services.AddScoped<IngredientService>();
        services.AddScoped<ProductService>();
        services.AddScoped<StoreService>();
        services.AddScoped<RecipeService>();
        services.AddScoped<ReceiptService>();
        services.AddScoped<PriceService>();

        // Registers any INotificationHandlers (domain event handlers) in this assembly
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(Extensions).Assembly));

        return services;
    }
}
