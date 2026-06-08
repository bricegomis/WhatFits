using Microsoft.EntityFrameworkCore;
using WhatFits.Catalog.Domain.Entities;

namespace WhatFits.Catalog.Infrastructure.Persistence;

/// <summary>
/// EF Core DbContext scoped to the Catalog module.
/// HasDefaultSchema("catalog") isolates this module's tables in their own PostgreSQL schema
/// (no cross-module foreign keys).
/// </summary>
public sealed class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
{
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Store> Stores => Set<Store>();
    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<Receipt> Receipts => Set<Receipt>();
    public DbSet<PriceRecord> PriceRecords => Set<PriceRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("catalog");

        modelBuilder.Entity<Ingredient>(entity =>
        {
            entity.ToTable("ingredients");
            entity.HasKey(i => i.Id);

            entity.Property(i => i.Id).ValueGeneratedNever();
            entity.Property(i => i.UserId).IsRequired().HasMaxLength(200);
            entity.Property(i => i.Name).IsRequired().HasMaxLength(300);
            entity.Property(i => i.Category).HasMaxLength(200);
            entity.Property(i => i.CreatedAt).IsRequired();

            entity.HasIndex(i => i.UserId);

            MapNutrition(entity.OwnsOne(i => i.Nutrition));

            entity.Ignore(i => i.DomainEvents);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("products");
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Id).ValueGeneratedNever();
            entity.Property(p => p.UserId).IsRequired().HasMaxLength(200);
            entity.Property(p => p.IngredientId).IsRequired();
            entity.Property(p => p.Name).IsRequired().HasMaxLength(300);
            entity.Property(p => p.Brand).HasMaxLength(200);
            entity.Property(p => p.Barcode).HasMaxLength(64);
            entity.Property(p => p.PricingUnit).HasConversion<string>().IsRequired();
            entity.Property(p => p.PackageSize);
            entity.Property(p => p.CreatedAt).IsRequired();

            entity.HasIndex(p => p.UserId);
            entity.HasIndex(p => p.IngredientId);

            entity.HasOne<Ingredient>()
                .WithMany()
                .HasForeignKey(p => p.IngredientId)
                .OnDelete(DeleteBehavior.Cascade);

            MapNutrition(entity.OwnsOne(p => p.Nutrition));

            entity.Ignore(p => p.DomainEvents);
        });

        modelBuilder.Entity<Store>(entity =>
        {
            entity.ToTable("stores");
            entity.HasKey(s => s.Id);

            entity.Property(s => s.Id).ValueGeneratedNever();
            entity.Property(s => s.UserId).IsRequired().HasMaxLength(200);
            entity.Property(s => s.Name).IsRequired().HasMaxLength(300);
            entity.Property(s => s.Location).HasMaxLength(500);
            entity.Property(s => s.CreatedAt).IsRequired();

            entity.HasIndex(s => s.UserId);

            entity.Ignore(s => s.DomainEvents);
        });

        modelBuilder.Entity<Recipe>(entity =>
        {
            entity.ToTable("recipes");
            entity.HasKey(r => r.Id);

            entity.Property(r => r.Id).ValueGeneratedNever();
            entity.Property(r => r.UserId).IsRequired().HasMaxLength(200);
            entity.Property(r => r.Name).IsRequired().HasMaxLength(300);
            entity.Property(r => r.Description).HasMaxLength(2000);
            entity.Property(r => r.Servings).IsRequired();
            entity.Property(r => r.CreatedAt).IsRequired();

            entity.HasIndex(r => r.UserId);

            entity.OwnsMany(r => r.Ingredients, line =>
            {
                line.ToTable("recipe_ingredients");
                line.WithOwner().HasForeignKey("RecipeId");
                line.Property<int>("Id");
                line.HasKey("Id");

                line.Property(l => l.IngredientId).IsRequired();
                line.Property(l => l.Quantity).IsRequired();
                line.Property(l => l.Unit).HasConversion<string>().IsRequired();
            });
            entity.Navigation(r => r.Ingredients).UsePropertyAccessMode(PropertyAccessMode.Field);

            entity.Ignore(r => r.DomainEvents);
        });

        modelBuilder.Entity<Receipt>(entity =>
        {
            entity.ToTable("receipts");
            entity.HasKey(r => r.Id);

            entity.Property(r => r.Id).ValueGeneratedNever();
            entity.Property(r => r.UserId).IsRequired().HasMaxLength(200);
            entity.Property(r => r.StoreId).IsRequired();
            entity.Property(r => r.PurchasedAt).IsRequired();
            entity.Property(r => r.CreatedAt).IsRequired();

            entity.HasIndex(r => r.UserId);
            entity.HasIndex(r => r.StoreId);

            entity.HasOne<Store>()
                .WithMany()
                .HasForeignKey(r => r.StoreId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.OwnsMany(r => r.Lines, line =>
            {
                line.ToTable("receipt_lines");
                line.WithOwner().HasForeignKey("ReceiptId");
                line.Property<int>("Id");
                line.HasKey("Id");

                line.Property(l => l.ProductId).IsRequired();
                line.Property(l => l.Quantity).IsRequired();
                line.Property(l => l.Unit).HasConversion<string>().IsRequired();
                line.Property(l => l.UnitPrice).HasPrecision(18, 2).IsRequired();
                line.Ignore(l => l.LineTotal);
            });
            entity.Navigation(r => r.Lines).UsePropertyAccessMode(PropertyAccessMode.Field);

            entity.Ignore(r => r.Total);
            entity.Ignore(r => r.DomainEvents);
        });

        modelBuilder.Entity<PriceRecord>(entity =>
        {
            entity.ToTable("price_records");
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Id).ValueGeneratedNever();
            entity.Property(p => p.UserId).IsRequired().HasMaxLength(200);
            entity.Property(p => p.ProductId).IsRequired();
            entity.Property(p => p.StoreId).IsRequired();
            entity.Property(p => p.UnitPrice).HasPrecision(18, 2).IsRequired();
            entity.Property(p => p.Unit).HasConversion<string>().IsRequired();
            entity.Property(p => p.ObservedAt).IsRequired();
            entity.Property(p => p.ReceiptId);
            entity.Property(p => p.CreatedAt).IsRequired();

            entity.HasIndex(p => new { p.ProductId, p.StoreId });
            entity.HasIndex(p => p.UserId);

            entity.Ignore(p => p.DomainEvents);
        });
    }

    private static void MapNutrition<T>(Microsoft.EntityFrameworkCore.Metadata.Builders.OwnedNavigationBuilder<T, Domain.ValueObjects.NutritionFacts> owned)
        where T : class
    {
        owned.Property(n => n.Energy).HasColumnName("nutrition_energy");
        owned.Property(n => n.Protein).HasColumnName("nutrition_protein");
        owned.Property(n => n.Carbohydrates).HasColumnName("nutrition_carbohydrates");
        owned.Property(n => n.Sugars).HasColumnName("nutrition_sugars");
        owned.Property(n => n.Fat).HasColumnName("nutrition_fat");
        owned.Property(n => n.SaturatedFat).HasColumnName("nutrition_saturated_fat");
        owned.Property(n => n.Fiber).HasColumnName("nutrition_fiber");
        owned.Property(n => n.Salt).HasColumnName("nutrition_salt");
    }
}
