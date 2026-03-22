// Domain/Enums/MenuRuleType.cs
namespace MenuSemanal.Domain.Enums;

public enum MenuRuleType
{
    NoRepeatRecipeInWeek = 1,
    NoRepeatRecipeFromPreviousWeek = 2,
    NoRepeatRecipeInDays = 3,
    CopyMealBetweenDays = 4,
    RepeatMealPattern = 5,
    FreeDayRule = 6,
    FreeMealRule = 7,
    RequiredMealType = 8,
    ForbiddenMealType = 9,
    MinimumVariety = 10,
    MaximumRepetitions = 11
}
