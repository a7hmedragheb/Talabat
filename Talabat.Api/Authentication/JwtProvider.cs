using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Talabat.Api.Authentication;

public class JwtProvider : IJwtProvider
{
	private readonly JwtOptions _options;

	public JwtProvider(IOptions<JwtOptions> options)
	{
		_options = options.Value;
	}

	public (string token, int expiresIn) GenerateToken(ApplicationUser user)
	{
		Claim[] claims = [
			new(JwtRegisteredClaimNames.Sub , user.Id),
			new(JwtRegisteredClaimNames.Email , user.Email!),
			new(JwtRegisteredClaimNames.GivenName , user.FirstName),
			new(JwtRegisteredClaimNames.FamilyName , user.LastName),
			new(JwtRegisteredClaimNames.Jti , Guid.NewGuid().ToString())
		];

		var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.key));

		var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

		var expirationDate = DateTime.UtcNow.AddMinutes(_options.ExpiryMinutes);

		var token = new JwtSecurityToken(
			issuer: _options.Issuer,
			audience: _options.Audience,
			claims: claims,
			expires: expirationDate,
			signingCredentials: signingCredentials
		);

		return (token: new JwtSecurityTokenHandler().WriteToken(token), expiresIn: _options.ExpiryMinutes * 60);
	}
}