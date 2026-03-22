// Tests/Domain/Entities/WeekMenuTests.cs
using MenuSemanal.Domain.Enums;

public class WeekMenuTests
{
    private readonly Guid _validTenantId = Guid.NewGuid();
    private readonly Guid _validRecipeId = Guid.NewGuid();
    private readonly string _validName = "Menu Semanal Marzo";

    // --- Create ---

    [Fact]
    public void Create_WithValidData_ReturnsWeekMenu()
    {
        var weekMenu = WeekMenu.Create(_validTenantId, 2024, 10, _validName);

        Assert.Equal("2024-10", weekMenu.Id);
        Assert.Equal(_validTenantId, weekMenu.TenantId);
        Assert.Equal(2024, weekMenu.Year);
        Assert.Equal(10, weekMenu.WeekNumber);
        Assert.Equal("Menu Semanal Marzo", weekMenu.Name);
        Assert.False(weekMenu.IsFavorite);
        Assert.Empty(weekMenu.Days);
    }

    [Fact]
    public void Create_WithInvalidYear_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            WeekMenu.Create(_validTenantId, 1999, 10, _validName));
        
        Assert.Throws<DomainException>(() =>
            WeekMenu.Create(_validTenantId, 2101, 10, _validName));
    }

    [Fact]
    public void Create_WithInvalidWeek_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            WeekMenu.Create(_validTenantId, 2024, 0, _validName));
        
        Assert.Throws<DomainException>(() =>
            WeekMenu.Create(_validTenantId, 2024, 54, _validName));
    }

    // --- Assign Recipe & MenuDay ---

    [Fact]
    public void AssignRecipe_WithValidData_AddsMenuDay()
    {
        var weekMenu = WeekMenu.Create(_validTenantId, 2024, 10, _validName);
        var menuDayId = Guid.NewGuid();

        weekMenu.AssignRecipe(menuDayId, DayOfWeek.Monday, MealType.Lunch, _validRecipeId);

        Assert.Single(weekMenu.Days);
        var menuDay = weekMenu.Days.First();
        Assert.Equal(menuDayId, menuDay.Id);
        Assert.Equal("2024-10", menuDay.WeekMenuId);
        Assert.Equal(DayOfWeek.Monday, menuDay.DayOfWeek);
        Assert.Equal(MealType.Lunch, menuDay.MealType);
        Assert.Equal(_validRecipeId, menuDay.RecipeId);
    }

    [Fact]
    public void AssignRecipe_OverwritesExisting_SameDayAndMeal()
    {
        var weekMenu = WeekMenu.Create(_validTenantId, 2024, 10, _validName);
        var menuDayId1 = Guid.NewGuid();
        var menuDayId2 = Guid.NewGuid();
        var newRecipeId = Guid.NewGuid();

        weekMenu.AssignRecipe(menuDayId1, DayOfWeek.Tuesday, MealType.Dinner, _validRecipeId);
        weekMenu.AssignRecipe(menuDayId2, DayOfWeek.Tuesday, MealType.Dinner, newRecipeId);

        Assert.Single(weekMenu.Days);
        var menuDay = weekMenu.Days.First();
        Assert.Equal(menuDayId2, menuDay.Id);
        Assert.Equal(newRecipeId, menuDay.RecipeId);
    }

    [Fact]
    public void AssignRecipe_WithInvalidMealType_ThrowsDomainException()
    {
        var weekMenu = WeekMenu.Create(_validTenantId, 2024, 10, _validName);

        Assert.Throws<DomainException>(() =>
            weekMenu.AssignRecipe(Guid.NewGuid(), DayOfWeek.Wednesday, MealType.None, _validRecipeId));
    }

    // --- Validate Completion ---

    [Fact]
    public void ValidateCompletion_WhenIncomplete_ThrowsDomainException()
    {
        var weekMenu = WeekMenu.Create(_validTenantId, 2024, 10, _validName);
        // Add only 1 meal for Monday
        weekMenu.AssignRecipe(Guid.NewGuid(), DayOfWeek.Monday, MealType.Lunch, _validRecipeId);

        var ex = Assert.Throws<DomainException>(() => weekMenu.ValidateCompletion());
        Assert.Contains("Monday", ex.Message);
        Assert.Contains("Tuesday", ex.Message); // Tuesday holds 0 which is < 3
    }

    [Fact]
    public void ValidateCompletion_WhenComplete_DoesNotThrow()
    {
        var weekMenu = WeekMenu.Create(_validTenantId, 2024, 10, _validName);
        
        foreach (DayOfWeek day in Enum.GetValues<DayOfWeek>())
        {
            weekMenu.AssignRecipe(Guid.NewGuid(), day, MealType.Breakfast, _validRecipeId);
            weekMenu.AssignRecipe(Guid.NewGuid(), day, MealType.Lunch, _validRecipeId);
            weekMenu.AssignRecipe(Guid.NewGuid(), day, MealType.Dinner, _validRecipeId);
        }

        // Should not throw
        weekMenu.ValidateCompletion();
    }
}
