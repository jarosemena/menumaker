// Application/Commands/Authentication/LoginCommandHandler.cs
using MediatR;
using MenuSemanal.Application.Interfaces;

namespace MenuSemanal.Application.Commands.Authentication;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthenticationResult>
{
    private readonly IAuthService _authService;
    private readonly IUserRepository _userRepository;

    public LoginCommandHandler(IAuthService authService, IUserRepository userRepository)
    {
        _authService = authService;
        _userRepository = userRepository;
    }

    public async Task<AuthenticationResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // 1. Authenticate with external provider
        var authResult = await _authService.LoginAsync(request.Email, request.Password, cancellationToken);
        
        var userId = Guid.Parse(authResult.UserId);

        // 2. Load user profile from local database
        var domainEmail = Email.Create(request.Email);
        var user = await _userRepository.GetByEmailAsync(domainEmail, cancellationToken);
        
        if (user == null)
            throw new UnauthorizedAccessException("User authenticated but not found in local database.");

        // 3. Return user context with tokens
        return new AuthenticationResult(
            Token: authResult.Token,
            RefreshToken: authResult.RefreshToken,
            UserId: userId,
            Email: request.Email,
            Name: user.Name
        );
    }
}
