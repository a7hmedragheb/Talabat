using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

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

		return services;
	}
}