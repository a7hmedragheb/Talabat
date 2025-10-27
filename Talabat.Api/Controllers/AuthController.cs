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
		var result = await _authorService.GetTokenAsync(request.Email, request.Password, cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
	}

	[HttpPost("refresh")]
	public async Task<IActionResult> RefreshAsync([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
	{
		var result = await _authorService.GetRefreshTokenAsync(request.Token, request.RefreshToken, cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
	}

	[HttpPost("revoke-refresh-token")]
	public async Task<IActionResult> RevokeRefreshTokenAsync([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
	{
		var result = await _authorService.RevokeRefreshTokenAsync(request.Token, request.RefreshToken, cancellationToken);

		return result.IsSuccess ? Ok() : BadRequest(result.Error);
	}
}
