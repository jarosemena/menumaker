// Application/DTOs/TenantDto.cs
using MenuSemanal.Domain.Enums;

namespace MenuSemanal.Application.DTOs;

public record TenantDto(
    Guid Id,
    string Name,
    string Slug,
    string? CustomDomain,
    TenantPlan Plan,
    TenantRole CurrentUserRole, // the role of the user that requested the DTO
    DateTime CreatedAt
);
