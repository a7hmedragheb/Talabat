namespace Talabat.Api.Contracts;

public record ProductRequest(
	string Name,
	string Description,
	decimal Price,
	int Quantity,
	string Department
);