// Tests/Domain/Entities/ShoppingListTests.cs

public class ShoppingListTests
{
    private readonly Guid _validListId = Guid.NewGuid();
    private readonly string _validWeekMenuId = "2024-10";
    private readonly Guid _validTenantId = Guid.NewGuid();
    private readonly Guid _validItemId = Guid.NewGuid();

    // --- Create ---

    [Fact]
    public void Create_WithValidData_ReturnsShoppingList()
    {
        var shoppingList = ShoppingList.Create(_validListId, _validWeekMenuId, _validTenantId);

        Assert.Equal(_validListId, shoppingList.Id);
        Assert.Equal(_validWeekMenuId, shoppingList.WeekMenuId);
        Assert.Equal(_validTenantId, shoppingList.TenantId);
        Assert.Empty(shoppingList.Items);
    }

    // --- State Management of Items ---

    [Fact]
    public void AddItem_WithNewIngredient_AddsToList()
    {
        var shoppingList = ShoppingList.Create(_validListId, _validWeekMenuId, _validTenantId);

        shoppingList.AddItem(_validItemId, "Tomato", 5, "units");

        Assert.Single(shoppingList.Items);
        var item = shoppingList.Items.First();
        Assert.Equal("Tomato", item.IngredientName);
        Assert.Equal(5, item.Quantity);
        Assert.Equal("units", item.Unit);
        Assert.False(item.IsPurchased);
    }

    [Fact]
    public void AddItem_WithExistingIngredient_CombinesQuantities()
    {
        var shoppingList = ShoppingList.Create(_validListId, _validWeekMenuId, _validTenantId);
        
        shoppingList.AddItem(Guid.NewGuid(), "Tomato", 5, "units");
        shoppingList.AddItem(Guid.NewGuid(), "tomato", 3, "Units"); // Should match case-insensitively

        Assert.Single(shoppingList.Items);
        var item = shoppingList.Items.First();
        Assert.Equal(8, item.Quantity);
    }

    [Fact]
    public void AddItem_WhenExistingIngredientIsPurchased_UnmarksIt()
    {
        var shoppingList = ShoppingList.Create(_validListId, _validWeekMenuId, _validTenantId);
        shoppingList.AddItem(_validItemId, "Tomato", 5, "units");
        shoppingList.MarkItemAsPurchased(_validItemId);
        Assert.True(shoppingList.Items.First().IsPurchased);

        // Add more tomato
        shoppingList.AddItem(Guid.NewGuid(), "Tomato", 2, "units");

        Assert.Single(shoppingList.Items);
        var item = shoppingList.Items.First();
        Assert.False(item.IsPurchased);
        Assert.Equal(7, item.Quantity);
    }

    [Fact]
    public void MarkItemAsPurchased_UpdatesState()
    {
        var shoppingList = ShoppingList.Create(_validListId, _validWeekMenuId, _validTenantId);
        shoppingList.AddItem(_validItemId, "Tomato", 5, "units");

        shoppingList.MarkItemAsPurchased(_validItemId);

        Assert.True(shoppingList.Items.First().IsPurchased);
    }

    [Fact]
    public void UnmarkItem_UpdatesState()
    {
        var shoppingList = ShoppingList.Create(_validListId, _validWeekMenuId, _validTenantId);
        shoppingList.AddItem(_validItemId, "Tomato", 5, "units");
        shoppingList.MarkItemAsPurchased(_validItemId);

        shoppingList.UnmarkItem(_validItemId);

        Assert.False(shoppingList.Items.First().IsPurchased);
    }

    [Fact]
    public void UpdateItemQuantity_ValidQuantity_UpdatesQuantity()
    {
        var shoppingList = ShoppingList.Create(_validListId, _validWeekMenuId, _validTenantId);
        shoppingList.AddItem(_validItemId, "Tomato", 5, "units");

        shoppingList.UpdateItemQuantity(_validItemId, 10);

        Assert.Equal(10, shoppingList.Items.First().Quantity);
    }

    [Fact]
    public void UpdateItemQuantity_InvalidQuantity_ThrowsDomainException()
    {
        var shoppingList = ShoppingList.Create(_validListId, _validWeekMenuId, _validTenantId);
        shoppingList.AddItem(_validItemId, "Tomato", 5, "units");

        Assert.Throws<DomainException>(() => shoppingList.UpdateItemQuantity(_validItemId, 0));
        Assert.Throws<DomainException>(() => shoppingList.UpdateItemQuantity(_validItemId, -2));
    }

    [Fact]
    public void RemoveItem_WhenExists_RemovesFromList()
    {
        var shoppingList = ShoppingList.Create(_validListId, _validWeekMenuId, _validTenantId);
        shoppingList.AddItem(_validItemId, "Tomato", 5, "units");

        shoppingList.RemoveItem(_validItemId);

        Assert.Empty(shoppingList.Items);
    }
}
