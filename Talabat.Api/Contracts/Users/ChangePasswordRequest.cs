namespace Talabat.Api.Contracts;

public record ChangePasswordRequest(
		string CurrentPassword,
		string NewPassword
);

