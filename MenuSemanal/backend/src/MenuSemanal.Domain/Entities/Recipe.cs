// Domain/Entities/Recipe.cs
using MenuSemanal.Domain.Enums;

public class Recipe
{
    private readonly List<RecipeIngredient> _ingredients = new();

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public string? Instructions { get; private set; }
    public int Servings { get; private set; }
    public MealType MealTypes { get; private set; }
    public string? PhotoUrl { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public IReadOnlyCollection<RecipeIngredient> Ingredients => _ingredients.AsReadOnly();

    // Constructor privado para EF Core
    private Recipe()
    {
        Name = string.Empty;
    }

    public static Recipe Create(
        Guid id, 
        Guid tenantId, 
        string name, 
        string? description, 
        string? instructions, 
        int servings, 
        MealType mealTypes)
    {
        if (id == Guid.Empty)
            throw new DomainException("Recipe id cannot be empty.");

        if (tenantId == Guid.Empty)
            throw new DomainException("Tenant id cannot be empty.");

        ValidateBasicInfo(name, servings, mealTypes);

        return new Recipe
        {
            Id = id,
            TenantId = tenantId,
            Name = name.Trim(),
            Description = description?.Trim(),
            Instructions = instructions?.Trim(),
            Servings = servings,
            MealTypes = mealTypes,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(
        string name, 
        string? description, 
        string? instructions, 
        int servings, 
        MealType mealTypes)
    {
        ValidateBasicInfo(name, servings, mealTypes);

        Name = name.Trim();
        Description = description?.Trim();
        Instructions = instructions?.Trim();
        Servings = servings;
        MealTypes = mealTypes;
        UpdatedAt = DateTime.UtcNow;
    }

    private static void ValidateBasicInfo(string name, int servings, MealType mealTypes)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Recipe name cannot be empty.");

        if (name.Length > 200)
            throw new DomainException("Recipe name cannot exceed 200 characters.");

        if (servings <= 0)
            throw new DomainException("Recipe servings must be greater than zero.");

        if (mealTypes == MealType.None)
            throw new DomainException("At least one meal type must be selected.");
    }

    public void UpdatePhoto(string? photoUrl)
    {
        if (photoUrl is not null && photoUrl.Length > 500)
            throw new DomainException("Photo URL cannot exceed 500 characters.");

        PhotoUrl = photoUrl;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddIngredient(Guid id, string name, decimal quantity, string unit)
    {
        var ingredient = new RecipeIngredient(id, Id, name, quantity, unit);
        _ingredients.Add(ingredient);
        UpdatedAt = DateTime.UtcNow;
    }

    public void RemoveIngredient(Guid ingredientId)
    {
        var ingredient = _ingredients.FirstOrDefault(i => i.Id == ingredientId);
        if (ingredient is null)
            throw new DomainException($"Ingredient with id {ingredientId} not found in this recipe.");

        _ingredients.Remove(ingredient);
        UpdatedAt = DateTime.UtcNow;
    }
}
