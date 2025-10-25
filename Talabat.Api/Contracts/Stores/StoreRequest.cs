using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Talabat.Api.Contracts;
public record StoreRequest(
	 string Name,
	 string Description,
	 string Address,
	 string	PhoneNumber,
	 string Category
);

