namespace Talabat.Api.Services;

public interface IAuthService
{
	Task<AuthorResponse?> GetTokenAsync(string email, string Password, CancellationToken cancellationToken = default);
	Task<AuthorResponse?> GetRefreshTokenAsync(string token, string refreshToken, CancellationToken cancellationToken = default);
	Task<bool> RevokeRefreshTokenAsync(string token, string refreshToken, CancellationToken cancellationToken = default);
}
