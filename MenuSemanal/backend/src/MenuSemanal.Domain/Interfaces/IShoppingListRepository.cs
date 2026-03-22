// Domain/Interfaces/IShoppingListRepository.cs
public interface IShoppingListRepository
{
    Task<ShoppingList?> GetByWeekMenuIdAsync(string weekMenuId, CancellationToken cancellationToken = default);
    Task AddAsync(ShoppingList shoppingList, CancellationToken cancellationToken = default);
    Task UpdateAsync(ShoppingList shoppingList, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
