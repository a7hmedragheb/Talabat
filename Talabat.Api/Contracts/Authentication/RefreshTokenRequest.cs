namespace Talabat.Api.Contracts;

public record RefreshTokenRequest(
	string Token,
	string RefreshToken
);
