// Domain/Interfaces/IRecipeRepository.cs
using MenuSemanal.Domain.Enums;

public interface IRecipeRepository
{
    Task<Recipe?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(IEnumerable<Recipe> Items, int TotalCount)> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<IEnumerable<Recipe>> SearchByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<IEnumerable<Recipe>> GetByIngredientsAsync(IEnumerable<string> ingredients, CancellationToken cancellationToken = default);
    Task<IEnumerable<Recipe>> GetByMealTypeAsync(MealType mealType, CancellationToken cancellationToken = default);
    Task AddAsync(Recipe recipe, CancellationToken cancellationToken = default);
    Task UpdateAsync(Recipe recipe, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
