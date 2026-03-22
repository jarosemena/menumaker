// Domain/Entities/RecipeIngredient.cs

public class RecipeIngredient
{
    public Guid Id { get; private set; }
    public Guid RecipeId { get; private set; }
    public string Name { get; private set; }
    public decimal Quantity { get; private set; }
    public string Unit { get; private set; }

    // Constructor privado para EF Core
    private RecipeIngredient()
    {
        Name = string.Empty;
        Unit = string.Empty;
    }

    internal RecipeIngredient(Guid id, Guid recipeId, string name, decimal quantity, string unit)
    {
        Id = id;
        RecipeId = recipeId;
        
        UpdateContent(name, quantity, unit);
    }

    internal void UpdateContent(string name, decimal quantity, string unit)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Ingredient name cannot be empty.");
            
        if (name.Length > 100)
            throw new DomainException("Ingredient name cannot exceed 100 characters.");

        if (quantity <= 0)
            throw new DomainException("Ingredient quantity must be greater than zero.");

        if (string.IsNullOrWhiteSpace(unit))
            throw new DomainException("Ingredient unit cannot be empty.");

        if (unit.Length > 50)
            throw new DomainException("Ingredient unit cannot exceed 50 characters.");

        Name = name.Trim();
        Quantity = quantity;
        Unit = unit.Trim();
    }
}
