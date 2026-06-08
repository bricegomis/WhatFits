namespace WhatFits.Catalog.Application.DTOs;

/// <summary>Nutritional values per 100 g/ml.</summary>
public record NutritionFactsDto(
    double Energy = 0,
    double Protein = 0,
    double Carbohydrates = 0,
    double Sugars = 0,
    double Fat = 0,
    double SaturatedFat = 0,
    double Fiber = 0,
    double Salt = 0);
