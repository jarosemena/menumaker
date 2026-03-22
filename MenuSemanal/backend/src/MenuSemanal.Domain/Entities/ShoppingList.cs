// Domain/Entities/ShoppingList.cs
public class ShoppingList
{
    private readonly List<ShoppingListItem> _items = new();

    public Guid Id { get; private set; }
    public string WeekMenuId { get; private set; }
    public Guid TenantId { get; private set; }
    
    public IReadOnlyCollection<ShoppingListItem> Items => _items.AsReadOnly();

    private ShoppingList()
    {
        WeekMenuId = string.Empty;
    }

    public static ShoppingList Create(Guid id, string weekMenuId, Guid tenantId)
    {
        if (id == Guid.Empty)
            throw new DomainException("ShoppingList id cannot be empty.");

        if (string.IsNullOrWhiteSpace(weekMenuId))
            throw new DomainException("WeekMenuId cannot be empty.");

        if (tenantId == Guid.Empty)
            throw new DomainException("TenantId cannot be empty.");

        return new ShoppingList
        {
            Id = id,
            WeekMenuId = weekMenuId,
            TenantId = tenantId
        };
    }

    public void AddItem(Guid itemId, string ingredientName, decimal quantity, string unit)
    {
        // Try to find an existing item with the same name and unit to combine quantities
        var existingItem = _items.FirstOrDefault(i => 
            i.IngredientName.Equals(ingredientName, StringComparison.OrdinalIgnoreCase) && 
            i.Unit.Equals(unit, StringComparison.OrdinalIgnoreCase));

        if (existingItem != null)
        {
            existingItem.UpdateQuantity(existingItem.Quantity + quantity);
            
            // If we are adding more to something marked purchased, normally unmark it.
            if (existingItem.IsPurchased)
                existingItem.Unmark();
        }
        else
        {
            var newItem = new ShoppingListItem(itemId, Id, ingredientName, quantity, unit);
            _items.Add(newItem);
        }
    }

    public void MarkItemAsPurchased(Guid itemId)
    {
        var item = _items.FirstOrDefault(i => i.Id == itemId);
        if (item == null)
            throw new DomainException($"Item with id {itemId} not found in this shopping list.");

        item.MarkAsPurchased();
    }

    public void UnmarkItem(Guid itemId)
    {
        var item = _items.FirstOrDefault(i => i.Id == itemId);
        if (item == null)
            throw new DomainException($"Item with id {itemId} not found in this shopping list.");

        item.Unmark();
    }

    public void UpdateItemQuantity(Guid itemId, decimal quantity)
    {
        var item = _items.FirstOrDefault(i => i.Id == itemId);
        if (item == null)
            throw new DomainException($"Item with id {itemId} not found in this shopping list.");

        item.UpdateQuantity(quantity);
    }

    public void RemoveItem(Guid itemId)
    {
        var item = _items.FirstOrDefault(i => i.Id == itemId);
        if (item == null)
            throw new DomainException($"Item with id {itemId} not found in this shopping list.");

        _items.Remove(item);
    }
}
