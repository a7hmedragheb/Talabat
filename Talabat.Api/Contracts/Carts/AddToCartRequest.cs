namespace Talabat.Api.Contracts;

public record AddToCartRequest(
	 int ProductId,
	 int Quantity 
);