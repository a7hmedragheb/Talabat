namespace Talabat.Api.Contracts;

public record StoreResponse(
	 int Id,
	 string Name,
	 string Description,
	 bool IsActive
);
