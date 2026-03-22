// Application/Commands/Tenant/UpdateTenantCommand.cs
using MediatR;

namespace MenuSemanal.Application.Commands.Tenant;

public record UpdateTenantCommand(
    Guid TenantId,
    Guid UserId,
    string Name,
    string? CustomDomain
) : IRequest;
