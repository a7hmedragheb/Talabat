using Microsoft.Extensions.Caching.Hybrid;

namespace Talabat.Application.Services;

public class ProductService : IProductService
{
	private readonly IApplicationDbContext _context;
	private readonly HybridCache _hybridCache;

	private const string _cachePrefix = "availableProducts";

	public ProductService(IApplicationDbContext context, HybridCache hybridCache)
	{
		_context = context;
		_hybridCache = hybridCache;
	}
	 
	public async Task<Result<IEnumerable<ProductResponse>>> GetAllAsync(int storeId, CancellationToken cancellationToken = default)
	{
		var storeIsExists = await ValidateStoreExistsAsync(storeId, cancellationToken);

		if (!storeIsExists)
			return Result.Failure<IEnumerable<ProductResponse>>(StoreErrors.StoreNotFound);

		var cacheKey = $"{_cachePrefix}-{storeId}";


		var response = await _hybridCache.GetOrCreateAsync<IEnumerable<ProductResponse>>(
			cacheKey,

			async cacheEntry =>
			{
				return await _context.Products
							.Where(x => x.StoreId == storeId && x.IsActive)
							.AsNoTracking()
							.ProjectToType<ProductResponse>()
							.ToListAsync(cancellationToken);
			},
			cancellationToken: cancellationToken
		);


		return Result.Success<IEnumerable<ProductResponse>>(response);
	}

	public async Task<Result<ProductResponse>> GetAsync(int storeId, int id, CancellationToken cancellationToken = default)
	{
		var storeIsExists = await ValidateStoreExistsAsync(storeId, cancellationToken);

		if (!storeIsExists)
			return Result.Failure<ProductResponse>(StoreErrors.StoreNotFound);

		var product = await _context.Products.SingleOrDefaultAsync(x => x.Id == id && x.StoreId == storeId, cancellationToken);

		return product is not null
			? Result.Success(product.Adapt<ProductResponse>())
			: Result.Failure<ProductResponse>(ProductErrors.ProductNotFound);
	}

	public async Task<Result<ProductResponse>> AddAsync(string OwnerId, int storeId, ProductRequest request, CancellationToken cancellationToken = default)
	{
		var isStoreOwner = await ValidateStoreOwnerAsync(storeId, OwnerId, cancellationToken);

		if (!isStoreOwner)
			return Result.Failure<ProductResponse>(StoreErrors.Forbidden);

		var storeIsExists = await ValidateStoreExistsAsync(storeId, cancellationToken);

		if (!storeIsExists)
			return Result.Failure<ProductResponse>(StoreErrors.StoreNotFound);


		var isExistingProductName = await _context.Products.AnyAsync(x => x.Name == request.Name && x.StoreId == storeId, cancellationToken);

		if (isExistingProductName)
			return Result.Failure<ProductResponse>(ProductErrors.DuplicatedProductName);

		var product = request.Adapt<Domain.Entities.Product>();
		product.StoreId = storeId;

		await _context.Products.AddAsync(product, cancellationToken);
		await _context.SaveChangesAsync(cancellationToken);

		var response = product.Adapt<ProductResponse>();

		await _hybridCache.RemoveAsync($"{_cachePrefix}-{storeId}", cancellationToken);

		return Result.Success(response);
	}

	public async Task<Result> UpdateAsync(string OwnerId, int storeId, int id, ProductRequest request, CancellationToken cancellationToken = default)
	{
		var isStoreOwner = await ValidateStoreOwnerAsync(storeId, OwnerId, cancellationToken);

		if (!isStoreOwner)
			return Result.Failure<ProductResponse>(StoreErrors.Forbidden);

		var storeIsExists = await ValidateStoreExistsAsync(storeId, cancellationToken);

		if (!storeIsExists)
			return Result.Failure<ProductResponse>(StoreErrors.StoreNotFound);


		var productNameIsExists = await _context.Products
			.AnyAsync(x => x.StoreId == storeId
				&& x.Id != id
				&& x.Name == request.Name,
				cancellationToken
			);

		if (productNameIsExists)
			return Result.Failure<ProductResponse>(ProductErrors.DuplicatedProductName);


		var product = await _context.Products.SingleOrDefaultAsync(x => x.Id == id && x.StoreId == storeId, cancellationToken);

		if (product is null)
			return Result.Failure(ProductErrors.ProductNotFound);


		product = request.Adapt(product);

		await _context.SaveChangesAsync(cancellationToken);

		await _hybridCache.RemoveAsync($"{_cachePrefix}-{storeId}", cancellationToken);

		return Result.Success();
	}

	public async Task<Result> DeleteAsync(string OwnerId, int storeId, int id, CancellationToken cancellationToken = default)
	{
		var isStoreOwner = await ValidateStoreOwnerAsync(storeId, OwnerId, cancellationToken);

		if (!isStoreOwner)
			return Result.Failure<ProductResponse>(StoreErrors.Forbidden);

		var storeIsExists = await ValidateStoreExistsAsync(storeId, cancellationToken);

		if (!storeIsExists)
			return Result.Failure<ProductResponse>(StoreErrors.StoreNotFound);

		var product = await _context.Products.SingleOrDefaultAsync(x => x.Id == id && x.StoreId == storeId, cancellationToken);

		if (product is null)
			return Result.Failure(ProductErrors.ProductNotFound);

		product.IsActive = false;

		await _context.SaveChangesAsync(cancellationToken);

		await _hybridCache.RemoveAsync($"{_cachePrefix}-{storeId}", cancellationToken);

		return Result.Success();
	}

	public async Task<Result> ToggleStatusAsync(string OwnerId, int storeId, int id, CancellationToken cancellationToken = default)
	{
		var isStoreOwner = await ValidateStoreOwnerAsync(storeId, OwnerId, cancellationToken);

		if (!isStoreOwner)
			return Result.Failure<ProductResponse>(StoreErrors.Forbidden);

		var storeIsExists = await ValidateStoreExistsAsync(storeId, cancellationToken);

		if (!storeIsExists)
			return Result.Failure<ProductResponse>(StoreErrors.StoreNotFound);

		var product = await _context.Products.SingleOrDefaultAsync(x => x.Id == id && x.StoreId == storeId, cancellationToken);

		if (product is null)
			return Result.Failure(ProductErrors.ProductNotFound);

		product.IsActive = !product.IsActive;

		await _context.SaveChangesAsync(cancellationToken);

		await _hybridCache.RemoveAsync($"{_cachePrefix}-{storeId}", cancellationToken);

		return Result.Success();
	}

	private async Task<bool> ValidateStoreExistsAsync(int storeId, CancellationToken cancellationToken)
	{
		return await _context.Stores.AnyAsync(x => x.Id == storeId, cancellationToken);
	}

	private async Task<bool> ValidateStoreOwnerAsync(int storeId, string OwnerId, CancellationToken cancellationToken)
	{
		return await _context.Stores.AnyAsync(x => x.Id == storeId && x.OwnerId == OwnerId, cancellationToken);
	}
}