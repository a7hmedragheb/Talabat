using Microsoft.AspNetCore.Identity;

namespace Talabat.Api.Entities;

public sealed class ApplicationUser : IdentityUser
{
	public string FirstName { get; set; } = string.Empty;
	public string LastName { get; set; } = string.Empty;

}
