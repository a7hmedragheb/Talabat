using Azure.Core;

namespace Talabat.Api.Services;

public class StoreService : IStoreService
{
	private readonly ApplicationDbContext _context;

	public StoreService(ApplicationDbContext context)
	{
		_context = context;
	}

	public async Task<IEnumerable<StoreResponse>> GetAllAsync(CancellationToken cancellationToken = default)
	{
		var stores = await _context.Stores.AsNoTracking().ToListAsync(cancellationToken);

		return stores.Adapt<IEnumerable<StoreResponse>>();
	}

	public async Task<IEnumerable<StoreResponse>> GetAvailable(CancellationToken cancellationToken = default)
	{
		return await _context.Stores
			.Where(x => x.IsActive)
			.AsNoTracking()
			.ProjectToType<StoreResponse>()
			.ToListAsync(cancellationToken);
	}

	public async Task<StoreResponse?> GetAsync(int id, CancellationToken cancellationToken = default)
	{
		var store = await _context.Stores.FindAsync(id, cancellationToken);
		return store?.Adapt<StoreResponse>();
	}

	public async Task<StoreResponse?> AddAsync(StoreRequest request, CancellationToken cancellationToken = default)
	{
		var isExistingStoreName = await _context.Stores.AnyAsync(x => x.Name == request.Name, cancellationToken);

		if (isExistingStoreName)
			return null;

		var store = request.Adapt<Store>();

		await _context.Stores.AddAsync(store, cancellationToken);
		await _context.SaveChangesAsync(cancellationToken);

		var storeResponse = store.Adapt<StoreResponse>();

		return storeResponse;
	}

	public async Task<bool> UpdateAsync(int id, StoreRequest request, CancellationToken cancellationToken = default)
	{
		var isExistingStoreName = await _context.Stores.AnyAsync(x => x.Name == request.Name && x.Id != id, cancellationToken);

		if (isExistingStoreName)
			return false;

		var currentStore = await _context.Stores.FindAsync(id, cancellationToken);

		if (currentStore is null)
			return false;

		currentStore = request.Adapt(currentStore);

		await _context.SaveChangesAsync(cancellationToken);

		return true;
	}

	public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
	{
		var currentStore = await _context.Stores.FindAsync(id, cancellationToken);

		if (currentStore is null)
			return false;

		currentStore.IsActive = false;

		await _context.SaveChangesAsync(cancellationToken);

		return true;
	}

	public async Task<bool> ToggleStatusAsync(int id, CancellationToken cancellationToken = default)
	{
		var currentStore = await _context.Stores.FindAsync(id, cancellationToken);

		if (currentStore is null)
			return false;

		currentStore.IsActive = !currentStore.IsActive;

		await _context.SaveChangesAsync(cancellationToken);

		return true;
	}
}
