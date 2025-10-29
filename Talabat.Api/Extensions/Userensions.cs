using System.Security.Claims;

namespace Talabat.Api.Extensions;
public static class Userensions
{
	public static string? GetUserId(this ClaimsPrincipal user) => user.FindFirstValue(ClaimTypes.NameIdentifier);
}
