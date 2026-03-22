// Application/DTOs/RecipeSearchCriteria.cs
using MenuSemanal.Domain.Enums;

namespace MenuSemanal.Application.DTOs;

public record RecipeSearchCriteria(
    Guid TenantId,
    string? SearchTerm,
    MealType? MealType,
    IEnumerable<string>? IncludedIngredients,
    int Page = 1,
    int PageSize = 20
);
