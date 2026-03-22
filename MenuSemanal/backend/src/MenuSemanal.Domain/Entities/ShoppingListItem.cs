// Domain/Entities/ShoppingListItem.cs
public class ShoppingListItem
{
    public Guid Id { get; private set; }
    public Guid ShoppingListId { get; private set; }
    public string IngredientName { get; private set; }
    public decimal Quantity { get; private set; }
    public string Unit { get; private set; }
    public bool IsPurchased { get; private set; }

    // Constructor privado para EF Core
    private ShoppingListItem()
    {
        IngredientName = string.Empty;
        Unit = string.Empty;
    }

    internal ShoppingListItem(Guid id, Guid shoppingListId, string ingredientName, decimal quantity, string unit)
    {
        if (id == Guid.Empty)
            throw new DomainException("ShoppingListItem id cannot be empty.");

        if (string.IsNullOrWhiteSpace(ingredientName))
            throw new DomainException("Ingredient name cannot be empty.");

        if (quantity <= 0)
            throw new DomainException("Ingredient quantity must be greater than zero.");

        if (string.IsNullOrWhiteSpace(unit))
            throw new DomainException("Ingredient unit cannot be empty.");

        Id = id;
        ShoppingListId = shoppingListId;
        IngredientName = ingredientName.Trim();
        Quantity = quantity;
        Unit = unit.Trim();
        IsPurchased = false;
    }

    internal void MarkAsPurchased()
    {
        IsPurchased = true;
    }

    internal void Unmark()
    {
        IsPurchased = false;
    }

    internal void UpdateQuantity(decimal newQuantity)
    {
        if (newQuantity <= 0)
            throw new DomainException("Ingredient quantity must be greater than zero.");

        Quantity = newQuantity;
    }
}
