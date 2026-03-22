// Domain/Interfaces/ITenantUserRepository.cs
using MenuSemanal.Domain.Enums;

namespace MenuSemanal.Domain.Interfaces;

public interface ITenantUserRepository
{
    Task AddUserToTenantAsync(Guid tenantId, Guid userId, TenantRole role, CancellationToken cancellationToken = default);
    Task RemoveUserFromTenantAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken = default);
    Task<TenantRole?> GetUserRoleInTenantAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken = default);
}
