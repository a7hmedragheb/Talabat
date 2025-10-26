namespace Talabat.Api.Services;

public interface IAuthService
{
	Task<AuthorResponse?> GetTokenAsync(string email, string Password, CancellationToken cancellationToken = default);
}
