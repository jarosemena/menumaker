// Domain/Interfaces/IInvitationRepository.cs
public interface IInvitationRepository
{
    Task<Invitation?> GetByTokenAsync(string token, CancellationToken cancellationToken = default);
    Task<IEnumerable<Invitation>> GetPendingByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task AddAsync(Invitation invitation, CancellationToken cancellationToken = default);
    Task UpdateAsync(Invitation invitation, CancellationToken cancellationToken = default);
}
