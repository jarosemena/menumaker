// Application/Commands/Tenant/CreateTenantCommand.cs
using MediatR;

namespace MenuSemanal.Application.Commands.Tenant;

public record CreateTenantCommand(
    Guid UserId,
    string Name,
    string Slug
) : IRequest<Guid>;
