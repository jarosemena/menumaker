// Application/Commands/Authentication/LoginCommand.cs
using MediatR;

namespace MenuSemanal.Application.Commands.Authentication;

public record LoginCommand(
    string Email,
    string Password
) : IRequest<AuthenticationResult>;
