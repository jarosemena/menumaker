// Domain/Interfaces/INotificationConfigRepository.cs
public interface INotificationConfigRepository
{
    Task<IEnumerable<NotificationConfig>> GetByUserAndTenantAsync(Guid userId, Guid tenantId, CancellationToken cancellationToken = default);
    Task<IEnumerable<NotificationConfig>> GetActiveConfigsForTimeAsync(DayOfWeek dayOfWeek, TimeSpan timeOfDay, CancellationToken cancellationToken = default);
    Task AddAsync(NotificationConfig config, CancellationToken cancellationToken = default);
    Task UpdateAsync(NotificationConfig config, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
