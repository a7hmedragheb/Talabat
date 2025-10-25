namespace Talabat.Api.Contracts;

public record ProductResponse(
	int Id,
	string Name,
	string Description,
	decimal Price,
	string Department,
	int StoreId
);