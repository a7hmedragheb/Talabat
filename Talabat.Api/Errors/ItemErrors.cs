namespace Talabat.Api.Errors;

public record ItemErrors
{
	public static readonly Error ItemNotFound = 
			new("Item.NotFound", "No Item was found with the given ID", StatusCodes.Status404NotFound);

	public static readonly Error InvalidQuantity =
		new("Item.InvalidQuantity", "Quantity must be greater than zero.", StatusCodes.Status400BadRequest);
}
