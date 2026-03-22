// Application/DTOs/MenuDayDto.cs
using MenuSemanal.Domain.Enums;

namespace MenuSemanal.Application.DTOs;

public record MenuDayDto(
    Guid Id,
    string WeekMenuId,
    DayOfWeek DayOfWeek,
    MealType MealType,
    Guid RecipeId,
    RecipeDto? Recipe // Optional navigation property for rich views
);
