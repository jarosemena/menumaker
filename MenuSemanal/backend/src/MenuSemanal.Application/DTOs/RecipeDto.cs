// Application/DTOs/RecipeDto.cs
using MenuSemanal.Domain.Enums;

namespace MenuSemanal.Application.DTOs;

public record RecipeDto(
    Guid Id,
    Guid TenantId,
    string Name,
    string? Description,
    string? Instructions,
    int Servings,
    MealType MealTypes,
    string? PhotoUrl,
    IEnumerable<RecipeIngredientDto> Ingredients,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
