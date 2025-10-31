using System.Linq.Dynamic.Core;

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

	public async Task<Result<PaginatedList<StoreResponse>>> GetAvailableV1(RequestFilters filters, CancellationToken cancellationToken = default)
	{
		var query = _context.Stores
			.Where(x => x.IsActive);


		if (!string.IsNullOrEmpty(filters.SearchValue))
		{
			query = query.Where(x => x.Name.Contains(filters.SearchValue));
		}


		if (!string.IsNullOrEmpty(filters.SortColumn))
		{
			query = query.OrderBy($"{filters.SortColumn} {filters.SortDirection}");
		}

		var source = query
			.ProjectToType<StoreResponse>()
			.AsNoTracking();


		var stores = await PaginatedList<StoreResponse>
			.CreateAsync(source, filters.PageNumber, filters.PageSize, cancellationToken);

		return Result.Success(stores);
	}
	public async Task<Result<PaginatedList<StoreResponseV2>>> GetAvailableV2(RequestFilters filters, CancellationToken cancellationToken = default)
	{
		var query = _context.Stores
			.Where(x => x.IsActive);


		if (!string.IsNullOrEmpty(filters.SearchValue))
		{
			query = query.Where(x => x.Name.Contains(filters.SearchValue));
		}


		if (!string.IsNullOrEmpty(filters.SortColumn))
		{
			query = query.OrderBy($"{filters.SortColumn} {filters.SortDirection}");
		}

		var source = query
			.ProjectToType<StoreResponseV2>()
			.AsNoTracking();


		var stores = await PaginatedList<StoreResponseV2>
			.CreateAsync(source, filters.PageNumber, filters.PageSize, cancellationToken);

		return Result.Success(stores);
	}

	public async Task<Result<StoreResponse>> GetAsync(int id, CancellationToken cancellationToken = default)
	{
		var store = await _context.Stores.FindAsync(id, cancellationToken);

		return store is not null
			? Result.Success(store.Adapt<StoreResponse>())
			: Result.Failure<StoreResponse>(StoreErrors.StoreNotFound);
	}

	public async Task<Result<StoreResponse>> AddAsync(StoreRequest request, CancellationToken cancellationToken = default)
	{
		var isExistingStoreName = await _context.Stores.AnyAsync(x => x.Name == request.Name, cancellationToken);

		if (isExistingStoreName)
			return Result.Failure<StoreResponse>(StoreErrors.DuplicatedStoreName);

		var store = request.Adapt<Store>();

		await _context.Stores.AddAsync(store, cancellationToken);
		await _context.SaveChangesAsync(cancellationToken);

		var storeResponse = store.Adapt<StoreResponse>();

		return Result.Success(storeResponse);
	}

	public async Task<Result> UpdateAsync(int id, StoreRequest request, CancellationToken cancellationToken = default)
	{
		var isExistingStoreName = await _context.Stores.AnyAsync(x => x.Name == request.Name && x.Id != id, cancellationToken);

		if (isExistingStoreName)
			return Result.Failure<StoreResponse>(StoreErrors.DuplicatedStoreName);

		var currentStore = await _context.Stores.FindAsync(id, cancellationToken);

		if (currentStore is null)
			return Result.Failure(StoreErrors.StoreNotFound);


		currentStore = request.Adapt(currentStore);

		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}

	public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
	{
		var currentStore = await _context.Stores.FindAsync(id, cancellationToken);

		if (currentStore is null)
			return Result.Failure(StoreErrors.StoreNotFound);


		currentStore.IsActive = false;

		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}

	public async Task<Result> ToggleStatusAsync(int id, CancellationToken cancellationToken = default)
	{
		var currentStore = await _context.Stores.FindAsync(id, cancellationToken);

		if (currentStore is null)
			return Result.Failure(StoreErrors.StoreNotFound);


		currentStore.IsActive = !currentStore.IsActive;

		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}
}
