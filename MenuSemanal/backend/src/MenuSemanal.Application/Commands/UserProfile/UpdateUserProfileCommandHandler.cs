// Application/Commands/UserProfile/UpdateUserProfileCommandHandler.cs
using MediatR;
using MenuSemanal.Application.Interfaces;

namespace MenuSemanal.Application.Commands.UserProfile;

public class UpdateUserProfileCommandHandler : IRequestHandler<UpdateUserProfileCommand>
{
    private readonly IUserRepository _userRepository;

    public UpdateUserProfileCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task Handle(UpdateUserProfileCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        
        if (user == null)
            throw new KeyNotFoundException($"User with ID {request.UserId} not found.");

        user.UpdateProfile(request.Name, request.PhotoUrl);
        
        await _userRepository.UpdateAsync(user, cancellationToken);
    }
}
