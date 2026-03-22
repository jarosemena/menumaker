// Domain/Interfaces/IMenuValidationService.cs
using MenuSemanal.Domain.Enums;

// Domain Service for validating business rules matching across multiple entities
public interface IMenuValidationService
{
    Task<(bool IsValid, IEnumerable<string> Errors)> ValidateWeekMenuAsync(WeekMenu weekMenu, Guid tenantId, CancellationToken cancellationToken = default);
    Task<(bool CheckPassed, IEnumerable<string> Violations)> CheckRulesAsync(WeekMenu weekMenu, Guid tenantId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Recipe>> SuggestRecipesForSlotAsync(Guid tenantId, DayOfWeek day, MealType mealType, WeekMenu currentWeekMenu, CancellationToken cancellationToken = default);
}
