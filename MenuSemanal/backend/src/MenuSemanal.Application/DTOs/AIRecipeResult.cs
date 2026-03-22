// Application/DTOs/AIRecipeResult.cs
using MenuSemanal.Domain.Enums;

namespace MenuSemanal.Application.DTOs;

public record AIRecipeSuggestion(
    string Name,
    string Description,
    int Servings,
    MealType MealTypes,
    IEnumerable<RecipeIngredientDto> Ingredients,
    string Instructions
);

public record AIRecipeResult(
    IEnumerable<AIRecipeSuggestion> Suggestions
);
