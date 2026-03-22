// Application/Interfaces/IAuthService.cs
namespace MenuSemanal.Application.Interfaces;

public interface IAuthService
{
    Task<(string UserId, string Token, string RefreshToken)> RegisterAsync(string email, string password, string name, CancellationToken cancellationToken = default);
    Task<(string UserId, string Token, string RefreshToken)> LoginAsync(string email, string password, CancellationToken cancellationToken = default);
    Task<string> GenerateJwtTokenAsync(Guid userId, string email, CancellationToken cancellationToken = default);
}
