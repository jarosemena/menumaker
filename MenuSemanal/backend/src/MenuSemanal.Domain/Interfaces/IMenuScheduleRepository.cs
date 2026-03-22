// Domain/Interfaces/IMenuScheduleRepository.cs
public interface IMenuScheduleRepository
{
    Task<MenuSchedule?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<MenuSchedule>> GetActiveSchedulesAsync(DayOfWeek executionDay, CancellationToken cancellationToken = default);
    Task<IEnumerable<MenuSchedule>> GetByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task AddAsync(MenuSchedule menuSchedule, CancellationToken cancellationToken = default);
    Task UpdateAsync(MenuSchedule menuSchedule, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
