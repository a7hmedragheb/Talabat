using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System.Reflection;

namespace Talabat.Api.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :
	IdentityDbContext<ApplicationUser>(options)
{
	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
	
		var cascadeFKs = modelBuilder.Model
		.GetEntityTypes()
		.SelectMany(t => t.GetForeignKeys())
		.Where(fk => fk.DeleteBehavior == DeleteBehavior.Cascade && !fk.IsOwnership);

		foreach (var fk in cascadeFKs)
			fk.DeleteBehavior = DeleteBehavior.Restrict;
		
		base.OnModelCreating(modelBuilder);
	}

	public DbSet<Store> Stores { set; get; }
	public DbSet<Product> Products { set; get; }
}
