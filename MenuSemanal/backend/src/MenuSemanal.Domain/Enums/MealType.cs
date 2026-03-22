// Domain/Enums/MealType.cs
namespace MenuSemanal.Domain.Enums;

[Flags]
public enum MealType
{
    None = 0,
    Breakfast = 1 << 0,
    Lunch = 1 << 1,
    Dinner = 1 << 2,
    Dessert = 1 << 3,
    Snack = 1 << 4
}
