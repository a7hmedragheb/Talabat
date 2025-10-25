namespace Talabat.Api.Services;

public class ProductService : IProductService
{
	private readonly ApplicationDbContext _context;

	public ProductService(ApplicationDbContext context)
	{
		_context = context;
	}

	public async Task<IEnumerable<ProductResponse>> GetAllAsync(CancellationToken cancellationToken = default)
	{
		return await _context.Products
			.Where(x => x.IsActive)
			.AsNoTracking()
			.ProjectToType<ProductResponse>()
			.ToListAsync(cancellationToken);
	}
	public async Task<ProductResponse?> GetAsync(int id, CancellationToken cancellationToken = default)
	{
		var store = await _context.Products.FindAsync(id, cancellationToken);

		return store?.Adapt<ProductResponse>();
	}

	public async Task<ProductResponse?> AddAsync(int storeId, ProductRequest request, CancellationToken cancellationToken = default)
	{
		var storeIsExists = await _context.Stores.AnyAsync(x => x.Id == storeId, cancellationToken);

		if (!storeIsExists)
			return null;

		var isExistingProductName = await _context.Products.AnyAsync(x => x.Name == request.Name && x.StoreId == storeId, cancellationToken);

		if (isExistingProductName)
			return null;

		var product = request.Adapt<Product>();
		product.StoreId = storeId;

		await _context.Products.AddAsync(product, cancellationToken);
		await _context.SaveChangesAsync(cancellationToken);

		var productResponse = product.Adapt<ProductResponse>();

		return productResponse;
	}

	public async Task<bool> UpdateAsync(int storeId, int id, ProductRequest request, CancellationToken cancellationToken = default)
	{
		var productIsExists = await _context.Products
			.AnyAsync(x => x.StoreId == storeId
				&& x.Id != id
				&& x.Name == request.Name,
				cancellationToken
			);

		if (productIsExists)
			return false;

		var product = await _context.Products.SingleOrDefaultAsync(x => x.Id == id && x.StoreId == storeId, cancellationToken);

		if (product is null)
			return false;

		product = request.Adapt(product);

		await _context.SaveChangesAsync(cancellationToken);

		return true;
	}

	public async Task<bool> DeleteAsync(int storeId, int id, CancellationToken cancellationToken = default)
	{
		var product = await _context.Products.SingleOrDefaultAsync(x => x.Id == id && x.StoreId == storeId, cancellationToken);

		if (product is null)
			return false;

		product.IsActive = !false;

		await _context.SaveChangesAsync(cancellationToken);

		return true;
	}

	public async Task<bool> ToggleStatusAsync(int storeId, int id, CancellationToken cancellationToken = default)
	{
		var product = await _context.Products.SingleOrDefaultAsync(x => x.Id == id && x.StoreId == storeId, cancellationToken);

		if (product is null)
			return false;

		product.IsActive = !product.IsActive;

		await _context.SaveChangesAsync(cancellationToken);

		return true;
	}
}