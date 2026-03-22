// Application/Commands/UserProfile/UpdateUserProfileCommand.cs
using MediatR;

namespace MenuSemanal.Application.Commands.UserProfile;

public record UpdateUserProfileCommand(
    Guid UserId,
    string Name,
    string? PhotoUrl
) : IRequest;
