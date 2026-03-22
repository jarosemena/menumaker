// Application/Queries/Tenant/GetTenantsForUserQueryHandler.cs
using MediatR;
using MenuSemanal.Application.DTOs;
using MenuSemanal.Domain.Interfaces;

namespace MenuSemanal.Application.Queries.Tenant;

public class GetTenantsForUserQueryHandler : IRequestHandler<GetTenantsForUserQuery, IEnumerable<TenantDto>>
{
    private readonly ITenantRepository _tenantRepository;
    private readonly ITenantUserRepository _tenantUserRepository;

    public GetTenantsForUserQueryHandler(ITenantRepository tenantRepository, ITenantUserRepository tenantUserRepository)
    {
        _tenantRepository = tenantRepository;
        _tenantUserRepository = tenantUserRepository;
    }

    public async Task<IEnumerable<TenantDto>> Handle(GetTenantsForUserQuery request, CancellationToken cancellationToken)
    {
        var tenants = await _tenantRepository.GetTenantsForUserAsync(request.UserId, cancellationToken);
        var dtos = new List<TenantDto>();

        foreach (var tenant in tenants)
        {
            var role = await _tenantUserRepository.GetUserRoleInTenantAsync(tenant.Id, request.UserId, cancellationToken);
            
            dtos.Add(new TenantDto(
                Id: tenant.Id,
                Name: tenant.Name,
                Slug: tenant.Slug.Value,
                CustomDomain: tenant.CustomDomain,
                Plan: tenant.Plan,
                CurrentUserRole: role.Value, // Role exists if they are in the tenant
                CreatedAt: tenant.CreatedAt
            ));
        }

        return dtos;
    }
}
