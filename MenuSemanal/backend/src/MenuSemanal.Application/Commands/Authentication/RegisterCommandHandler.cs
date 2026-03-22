// Application/Commands/Authentication/RegisterCommandHandler.cs
using MediatR;
using MenuSemanal.Application.Interfaces;

namespace MenuSemanal.Application.Commands.Authentication;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthenticationResult>
{
    private readonly IAuthService _authService;
    private readonly IUserRepository _userRepository;

    public RegisterCommandHandler(IAuthService authService, IUserRepository userRepository)
    {
        _authService = authService;
        _userRepository = userRepository;
    }

    public async Task<AuthenticationResult> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        // 1. Validate rules (could be done via FluentValidation pipeline)
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            throw new ArgumentException("Email and password are required.");

        // 2. Register user with external auth provider (Supabase)
        var authResult = await _authService.RegisterAsync(request.Email, request.Password, request.Name, cancellationToken);
        
        var userId = Guid.Parse(authResult.UserId);

        // 3. Create user in local database
        var domainEmail = Email.Create(request.Email);
        var existingUser = await _userRepository.GetByEmailAsync(domainEmail, cancellationToken);
        
        if (existingUser != null)
            throw new InvalidOperationException("User already exists in local database.");

        var user = User.Create(userId, request.Name, domainEmail);
        await _userRepository.AddAsync(user, cancellationToken);

        // 4. Return authentication result
        return new AuthenticationResult(
            Token: authResult.Token, 
            RefreshToken: authResult.RefreshToken, 
            UserId: userId, 
            Email: request.Email, 
            Name: request.Name
        );
    }
}
