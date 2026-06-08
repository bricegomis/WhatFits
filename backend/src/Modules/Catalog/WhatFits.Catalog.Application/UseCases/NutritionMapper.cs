using WhatFits.Catalog.Application.DTOs;
using WhatFits.Catalog.Domain.ValueObjects;

namespace WhatFits.Catalog.Application.UseCases;

/// <summary>Maps <see cref="NutritionFacts"/> value objects to/from their DTO representation.</summary>
internal static class NutritionMapper
{
    public static NutritionFacts ToDomain(this NutritionFactsDto? dto) =>
        dto is null
            ? NutritionFacts.Empty
            : new NutritionFacts
            {
                Energy = dto.Energy,
                Protein = dto.Protein,
                Carbohydrates = dto.Carbohydrates,
                Sugars = dto.Sugars,
                Fat = dto.Fat,
                SaturatedFat = dto.SaturatedFat,
                Fiber = dto.Fiber,
                Salt = dto.Salt
            };

    public static NutritionFactsDto ToDto(this NutritionFacts n) =>
        new(n.Energy, n.Protein, n.Carbohydrates, n.Sugars, n.Fat, n.SaturatedFat, n.Fiber, n.Salt);
}
