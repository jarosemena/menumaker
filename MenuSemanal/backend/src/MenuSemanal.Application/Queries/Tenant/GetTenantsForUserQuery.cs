// Application/Queries/Tenant/GetTenantsForUserQuery.cs
using MediatR;
using MenuSemanal.Application.DTOs;

namespace MenuSemanal.Application.Queries.Tenant;

public record GetTenantsForUserQuery(Guid UserId) : IRequest<IEnumerable<TenantDto>>;
