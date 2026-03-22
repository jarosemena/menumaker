// Application/Commands/Tenant/CreateTenantCommandHandler.cs
using MediatR;
using MenuSemanal.Domain.Enums;
using MenuSemanal.Domain.Interfaces;

namespace MenuSemanal.Application.Commands.Tenant;

public class CreateTenantCommandHandler : IRequestHandler<CreateTenantCommand, Guid>
{
    private readonly ITenantRepository _tenantRepository;
    private readonly ITenantUserRepository _tenantUserRepository;

    public CreateTenantCommandHandler(ITenantRepository tenantRepository, ITenantUserRepository tenantUserRepository)
    {
        _tenantRepository = tenantRepository;
        _tenantUserRepository = tenantUserRepository;
    }

    public async Task<Guid> Handle(CreateTenantCommand request, CancellationToken cancellationToken)
    {
        var domainSlug = Slug.Create(request.Slug);

        // 1. Verify slug uniqueness
        var exists = await _tenantRepository.SlugExistsAsync(domainSlug.Value, cancellationToken);
        if (exists)
            throw new InvalidOperationException($"The slug '{request.Slug}' is already taken.");

        // 2. Create the tenant
        var newTenantId = Guid.NewGuid();
        var tenant = global::Tenant.Create(newTenantId, request.Name, domainSlug); // using global:: since Tenant entity is in global namespace in this project structure
        
        await _tenantRepository.AddAsync(tenant, cancellationToken);

        // 3. Assign the user as the owner
        await _tenantUserRepository.AddUserToTenantAsync(newTenantId, request.UserId, TenantRole.Owner, cancellationToken);

        return newTenantId;
    }
}
