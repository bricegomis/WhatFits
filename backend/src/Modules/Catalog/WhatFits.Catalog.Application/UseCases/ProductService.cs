using WhatFits.Catalog.Application.DTOs;
using WhatFits.Catalog.Domain.Entities;
using WhatFits.Catalog.Domain.Repositories;

namespace WhatFits.Catalog.Application.UseCases;

/// <summary>
/// Application service for purchasable products.
/// A product must reference an existing ingredient owned by the same user.
/// </summary>
public sealed class ProductService(IProductRepository repository, IIngredientRepository ingredientRepository)
{
    public async Task<IEnumerable<ProductDto>> GetAllAsync(string userId, CancellationToken ct = default)
    {
        var products = await repository.GetAllAsync(userId, ct);
        return products.Select(ToDto);
    }

    public async Task<IEnumerable<ProductDto>> GetByIngredientAsync(Guid ingredientId, string userId, CancellationToken ct = default)
    {
        var products = await repository.GetByIngredientAsync(ingredientId, userId, ct);
        return products.Select(ToDto);
    }

    public async Task<ProductDto?> GetByIdAsync(Guid id, string userId, CancellationToken ct = default)
    {
        var product = await repository.GetByIdForUserAsync(id, userId, ct);
        return product is null ? null : ToDto(product);
    }

    /// <summary>Creates a product. Returns null when the referenced ingredient does not exist for the user.</summary>
    public async Task<ProductDto?> CreateAsync(CreateProductRequest request, string userId, CancellationToken ct = default)
    {
        var ingredient = await ingredientRepository.GetByIdForUserAsync(request.IngredientId, userId, ct);
        if (ingredient is null) return null;

        var product = Product.Create(
            userId,
            request.IngredientId,
            request.Name,
            request.Brand,
            request.Barcode,
            request.PricingUnit,
            request.PackageSize,
            request.Nutrition.ToDomain());

        await repository.AddAsync(product, ct);
        await repository.SaveChangesAsync(ct);

        return ToDto(product);
    }

    public async Task<ProductDto?> UpdateAsync(Guid id, UpdateProductRequest request, string userId, CancellationToken ct = default)
    {
        var product = await repository.GetByIdForUserAsync(id, userId, ct);
        if (product is null) return null;

        product.Update(
            request.Name,
            request.Brand,
            request.Barcode,
            request.PricingUnit,
            request.PackageSize,
            request.Nutrition?.ToDomain());

        repository.Update(product);
        await repository.SaveChangesAsync(ct);

        return ToDto(product);
    }

    public async Task<bool> DeleteAsync(Guid id, string userId, CancellationToken ct = default)
    {
        var product = await repository.GetByIdForUserAsync(id, userId, ct);
        if (product is null) return false;

        repository.Remove(product);
        await repository.SaveChangesAsync(ct);
        return true;
    }

    private static ProductDto ToDto(Product p) =>
        new(p.Id, p.IngredientId, p.Name, p.Brand, p.Barcode, p.PricingUnit, p.PackageSize, p.Nutrition.ToDto(), p.CreatedAt);
}
