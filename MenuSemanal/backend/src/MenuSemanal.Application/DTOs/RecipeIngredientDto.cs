// Application/DTOs/RecipeIngredientDto.cs
namespace MenuSemanal.Application.DTOs;

public record RecipeIngredientDto(
    Guid Id,
    Guid RecipeId,
    string Name,
    decimal Quantity,
    string Unit
);
