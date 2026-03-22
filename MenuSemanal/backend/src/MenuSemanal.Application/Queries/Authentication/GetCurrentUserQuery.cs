// Application/Queries/Authentication/GetCurrentUserQuery.cs
using MediatR;
using MenuSemanal.Application.DTOs;

namespace MenuSemanal.Application.Queries.Authentication;

public record GetCurrentUserQuery(Guid UserId) : IRequest<UserDto>;

public record UserDto(
    Guid Id,
    string Name,
    string Email,
    string? PhotoUrl,
    DateTime CreatedAt
);
