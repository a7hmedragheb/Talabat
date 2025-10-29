namespace Talabat.Api.Mapping;

public class MappingConfigurations : IRegister
{
	public void Register(TypeAdapterConfig config)
	{
		config.NewConfig<Product, ProductResponse>()
		.Map(dest => dest.UnitPrice, src => src.Price);
	}
}
