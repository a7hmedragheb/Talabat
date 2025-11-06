using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Talabat.Application.Common.Interfaces.Repositories;
using Talabat.Infrastructure.Repositories;

namespace Talabat.Infrastructure;
public static class ConfigureServices
{
	public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddDbContext<ApplicationDbContext>(options =>
		{
			options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
			builder => builder.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName));
		});

		services.AddScoped<IApplicationDbContext, ApplicationDbContext>();


		services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
		services.AddScoped<IStoreRepository, StoreRepository>();
		services.AddScoped<IProductRepository, ProductRepository>();
		services.AddScoped<IUserRepository, UserRepository>();
		services.AddScoped<ICartRepository, CartRepository>();
		services.AddScoped<ICartItemRepository, CartItemRepository>();
		services.AddScoped<IOrderRepository, OrderRepository>();
		services.AddScoped<IGenericRepository<Payment>, GenericRepository<Payment>>();

		// Unit of Work
		services.AddScoped<IUnitOfWork, UnitOfWork>();

		return services;
	}
}