// Application/Commands/Tenant/UpdateTenantCommandHandler.cs
using MediatR;
using MenuSemanal.Domain.Enums;
using MenuSemanal.Domain.Interfaces;

namespace MenuSemanal.Application.Commands.Tenant;

public class UpdateTenantCommandHandler : IRequestHandler<UpdateTenantCommand>
{
    private readonly ITenantRepository _tenantRepository;
    private readonly ITenantUserRepository _tenantUserRepository;

    public UpdateTenantCommandHandler(ITenantRepository tenantRepository, ITenantUserRepository tenantUserRepository)
    {
        _tenantRepository = tenantRepository;
        _tenantUserRepository = tenantUserRepository;
    }

    public async Task Handle(UpdateTenantCommand request, CancellationToken cancellationToken)
    {
        // 1. Validate permissions
        var role = await _tenantUserRepository.GetUserRoleInTenantAsync(request.TenantId, request.UserId, cancellationToken);
        
        if (role != TenantRole.Owner)
            throw new UnauthorizedAccessException("Only the tenant owner can update tenant settings.");

        // 2. Fetch tenant
        var tenant = await _tenantRepository.GetByIdAsync(request.TenantId, cancellationToken);
        if (tenant == null)
            throw new KeyNotFoundException($"Tenant {request.TenantId} not found.");

        // 3. Domain validation within custom domain overlaps (optional cross-tenant uniqueness check could go here)
        if (!string.IsNullOrWhiteSpace(request.CustomDomain))
        {
            var existingWithDomain = await _tenantRepository.GetByCustomDomainAsync(request.CustomDomain, cancellationToken);
            if (existingWithDomain != null && existingWithDomain.Id != tenant.Id)
            {
                throw new InvalidOperationException($"The custom domain '{request.CustomDomain}' is already in use.");
            }
        }

        // 4. Update
        tenant.UpdateName(request.Name);
        tenant.SetCustomDomain(request.CustomDomain);

        await _tenantRepository.UpdateAsync(tenant, cancellationToken);
    }
}
