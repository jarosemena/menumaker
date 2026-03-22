// Domain/Interfaces/IWeekMenuRepository.cs
public interface IWeekMenuRepository
{
    Task<WeekMenu?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<WeekMenu?> GetByYearAndWeekAsync(int year, int weekNumber, CancellationToken cancellationToken = default);
    Task<IEnumerable<WeekMenu>> GetByYearAsync(int year, CancellationToken cancellationToken = default);
    Task<IEnumerable<WeekMenu>> GetFavoritesAsync(CancellationToken cancellationToken = default);
    Task AddAsync(WeekMenu menu, CancellationToken cancellationToken = default);
    Task UpdateAsync(WeekMenu menu, CancellationToken cancellationToken = default);
    Task DeleteAsync(string id, CancellationToken cancellationToken = default);
}
