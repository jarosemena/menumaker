// Domain/Entities/MenuDay.cs
using MenuSemanal.Domain.Enums;

public class MenuDay
{
    public Guid Id { get; private set; }
    public string WeekMenuId { get; private set; }
    public DayOfWeek DayOfWeek { get; private set; }
    public MealType MealType { get; private set; }
    public Guid RecipeId { get; private set; }

    // Constructor privado para EF Core
    private MenuDay() 
    {
        WeekMenuId = string.Empty;
    }

    internal MenuDay(Guid id, string weekMenuId, DayOfWeek dayOfWeek, MealType mealType, Guid recipeId)
    {
        if (id == Guid.Empty)
            throw new DomainException("MenuDay id cannot be empty.");

        if (string.IsNullOrWhiteSpace(weekMenuId))
            throw new DomainException("WeekMenuId cannot be empty.");

        if (recipeId == Guid.Empty)
            throw new DomainException("RecipeId cannot be empty.");

        // Validar que el MealType sea válido para el menú semanal
        // (los requerimientos mencionan Breakfast, Lunch, Dinner)
        if (mealType != MealType.Breakfast && 
            mealType != MealType.Lunch && 
            mealType != MealType.Dinner && 
            mealType != MealType.Dessert && 
            mealType != MealType.Snack)
        {
            throw new DomainException("Invalid meal type for a menu day.");
        }

        Id = id;
        WeekMenuId = weekMenuId;
        DayOfWeek = dayOfWeek;
        MealType = mealType;
        RecipeId = recipeId;
    }

    internal void UpdateRecipe(Guid newRecipeId)
    {
        if (newRecipeId == Guid.Empty)
            throw new DomainException("RecipeId cannot be empty.");

        RecipeId = newRecipeId;
    }
}
