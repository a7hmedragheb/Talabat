namespace Talabat.Api.Contracts;
public record UpdateUserRequest(
	string FirstName,
	string LastName,
	string Email,
	IList<string> Roles
);
