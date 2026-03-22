// Domain/Interfaces/IMenuRuleRepository.cs
using MenuSemanal.Domain.Enums;

public interface IMenuRuleRepository
{
    Task<MenuRule?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<MenuRule>> GetActiveRulesByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<IEnumerable<MenuRule>> GetByTypeAsync(Guid tenantId, MenuRuleType type, CancellationToken cancellationToken = default);
    Task<IEnumerable<MenuRule>> GetByPriorityOrderAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task AddAsync(MenuRule rule, CancellationToken cancellationToken = default);
    Task UpdateAsync(MenuRule rule, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
