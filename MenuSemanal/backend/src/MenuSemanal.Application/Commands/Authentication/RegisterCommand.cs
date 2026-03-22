// Application/Commands/Authentication/RegisterCommand.cs
using MediatR;

namespace MenuSemanal.Application.Commands.Authentication;

public record RegisterCommand(
    string Email,
    string Password,
    string Name
) : IRequest<AuthenticationResult>;

public record AuthenticationResult(
    string Token,
    string RefreshToken,
    Guid UserId,
    string Email,
    string Name
);
