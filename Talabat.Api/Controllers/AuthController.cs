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
	public async Task<IActionResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
	{
		var authorResult = await _authorService.GetTokenAsync(request.Email, request.Password, cancellationToken);

		return authorResult is null ? BadRequest("Invalid email/password") : Ok(authorResult);
	}
}
