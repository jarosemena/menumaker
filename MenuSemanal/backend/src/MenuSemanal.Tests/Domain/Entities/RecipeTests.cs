// Tests/Domain/Entities/RecipeTests.cs
using MenuSemanal.Domain.Enums;

public class RecipeTests
{
    private readonly Guid _validRecipeId = Guid.NewGuid();
    private readonly Guid _validTenantId = Guid.NewGuid();
    private readonly Guid _validIngredientId = Guid.NewGuid();

    // --- Create ---

    [Fact]
    public void Create_WithValidData_ReturnsRecipe()
    {
        var recipe = Recipe.Create(
            _validRecipeId, 
            _validTenantId, 
            "Sushi Roll", 
            "Delicious sushi", 
            "Rice, fish, roll", 
            2, 
            MealType.Dinner | MealType.Lunch);

        Assert.Equal(_validRecipeId, recipe.Id);
        Assert.Equal(_validTenantId, recipe.TenantId);
        Assert.Equal("Sushi Roll", recipe.Name);
        Assert.Equal("Delicious sushi", recipe.Description);
        Assert.Equal("Rice, fish, roll", recipe.Instructions);
        Assert.Equal(2, recipe.Servings);
        Assert.Equal(MealType.Dinner | MealType.Lunch, recipe.MealTypes);
        Assert.Empty(recipe.Ingredients);
        Assert.Null(recipe.PhotoUrl);
        Assert.Null(recipe.UpdatedAt);
    }

    [Fact]
    public void Create_WithEmptyName_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            Recipe.Create(_validRecipeId, _validTenantId, "", "Desc", "Inst", 2, MealType.Lunch));
    }

    [Fact]
    public void Create_WithZeroServings_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            Recipe.Create(_validRecipeId, _validTenantId, "Name", "Desc", "Inst", 0, MealType.Lunch));
    }

    [Fact]
    public void Create_WithNoMealType_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            Recipe.Create(_validRecipeId, _validTenantId, "Name", "Desc", "Inst", 2, MealType.None));
    }

    // --- Update ---

    [Fact]
    public void Update_WithValidData_UpdatesRecipeAndSetsUpdatedAt()
    {
        var recipe = Recipe.Create(_validRecipeId, _validTenantId, "Sushi", null, null, 1, MealType.Lunch);

        recipe.Update("Sashimi", "Fish", "Cut fish", 2, MealType.Dinner);

        Assert.Equal("Sashimi", recipe.Name);
        Assert.Equal("Fish", recipe.Description);
        Assert.Equal("Cut fish", recipe.Instructions);
        Assert.Equal(2, recipe.Servings);
        Assert.Equal(MealType.Dinner, recipe.MealTypes);
        Assert.NotNull(recipe.UpdatedAt);
    }

    // --- Ingredients ---

    [Fact]
    public void AddIngredient_WithValidData_AddsIngredient()
    {
        var recipe = Recipe.Create(_validRecipeId, _validTenantId, "Sushi", null, null, 1, MealType.Lunch);

        recipe.AddIngredient(_validIngredientId, "Rice", 250, "g");

        Assert.Single(recipe.Ingredients);
        var ingredient = recipe.Ingredients.First();
        Assert.Equal(_validIngredientId, ingredient.Id);
        Assert.Equal("Rice", ingredient.Name);
        Assert.Equal(250, ingredient.Quantity);
        Assert.Equal("g", ingredient.Unit);
        Assert.NotNull(recipe.UpdatedAt);
    }

    [Fact]
    public void AddIngredient_WithInvalidData_ThrowsDomainException()
    {
        var recipe = Recipe.Create(_validRecipeId, _validTenantId, "Sushi", null, null, 1, MealType.Lunch);

        Assert.Throws<DomainException>(() =>
            recipe.AddIngredient(_validIngredientId, "", 250, "g"));

        Assert.Throws<DomainException>(() =>
            recipe.AddIngredient(_validIngredientId, "Rice", 0, "g"));

        Assert.Throws<DomainException>(() =>
            recipe.AddIngredient(_validIngredientId, "Rice", -5, "g"));

        Assert.Throws<DomainException>(() =>
            recipe.AddIngredient(_validIngredientId, "Rice", 250, ""));
    }

    [Fact]
    public void RemoveIngredient_WhenExists_RemovesIngredient()
    {
        var recipe = Recipe.Create(_validRecipeId, _validTenantId, "Sushi", null, null, 1, MealType.Lunch);
        recipe.AddIngredient(_validIngredientId, "Rice", 250, "g");

        recipe.RemoveIngredient(_validIngredientId);

        Assert.Empty(recipe.Ingredients);
    }

    [Fact]
    public void RemoveIngredient_WhenNotExists_ThrowsDomainException()
    {
        var recipe = Recipe.Create(_validRecipeId, _validTenantId, "Sushi", null, null, 1, MealType.Lunch);
        
        Assert.Throws<DomainException>(() =>
            recipe.RemoveIngredient(_validIngredientId));
    }
}
