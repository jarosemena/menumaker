// Domain/Interfaces/IMenuDayRepository.cs
public interface IMenuDayRepository
{
    Task<MenuDay?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<MenuDay>> GetByWeekMenuIdAsync(string weekMenuId, CancellationToken cancellationToken = default);
    Task AddAsync(MenuDay menuDay, CancellationToken cancellationToken = default);
    Task UpdateAsync(MenuDay menuDay, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
