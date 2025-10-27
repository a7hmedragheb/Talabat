namespace Talabat.Api.Controllers;

[Route("[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
	private readonly IAuthService _authorService;

	public AuthController(IAuthService authorService)
	{
		_authorService = authorService;
	}

	[HttpPost("")]
	public async Task<IActionResult> LoginAsync([FromBody] LoginRequest request, CancellationToken cancellationToken)
	{
		var authorResult = await _authorService.GetTokenAsync(request.Email, request.Password, cancellationToken);

		return authorResult is null ? BadRequest("Invalid email/password") : Ok(authorResult);
	}

	[HttpPost("refresh")]
	public async Task<IActionResult> RefreshAsync([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
	{
		var authorResult = await _authorService.GetRefreshTokenAsync(request.Token, request.RefreshToken, cancellationToken);

		return authorResult is null ? BadRequest("Invalid Token") : Ok(authorResult);
	}

	[HttpPost("revoke-refresh-token")]
	public async Task<IActionResult> revokeRefreshTokenAsync([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
	{
		var isRevoked = await _authorService.RevokeRefreshTokenAsync(request.Token, request.RefreshToken, cancellationToken);

		return isRevoked ? Ok() : BadRequest("Operation failed");
	}
}
