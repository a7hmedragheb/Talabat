using MapsterMapper;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;
using System.Reflection;

namespace Talabat.Api;
public static class DependencyInjection
{
	public static IServiceCollection AddDependencies(this IServiceCollection services, IConfiguration configuration)
	{
		var connectionString = configuration.GetConnectionString("DefaultConnection")
			?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

		services.AddDbContext<ApplicationDbContext>(options =>
			options.UseSqlServer(connectionString));

		services.AddControllers();
		services.AddOpenApiServices();
		services.AddMapsterConfig();
		services.AddFluentValidationConfig();

		services.AddScoped<IStoreService, StoreService>();
		services.AddScoped<IProductService, ProductService>();
		
		return services;
	}

	private static IServiceCollection AddOpenApiServices(this IServiceCollection services)
	{
		services.AddOpenApi();
		return services;
	}

	public static IServiceCollection AddMapsterConfig(this IServiceCollection services)
	{

		//add Mapster
		var mappingCong = TypeAdapterConfig.GlobalSettings;
		mappingCong.Scan(Assembly.GetExecutingAssembly());

		services.AddSingleton<IMapper>(new Mapper(mappingCong));

		return services;
	}
	public static IServiceCollection AddFluentValidationConfig(this IServiceCollection services)
	{
		services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
		services.AddFluentValidationAutoValidation();
		return services;
	}
}