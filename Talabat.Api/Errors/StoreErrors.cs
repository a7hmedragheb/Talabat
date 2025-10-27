namespace Talabat.Api.Errors;

public static class StoreErrors
{
	public static readonly Error StoreNotFound =
	new("Store.NotFound", "No Store was found with the given ID");

	public static readonly Error DuplicatedStoreName =
		new("Store.DuplicatedName", "Another Store with the same Name is already exists");
}
