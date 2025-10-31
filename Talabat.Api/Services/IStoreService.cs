using Talabat.Api.Contracts.Common;

namespace Talabat.Api.Services;

public interface IStoreService
{
	Task<IEnumerable<StoreResponse>> GetAllAsync(CancellationToken cancellationToken = default);
	Task<Result<PaginatedList<StoreResponse>>> GetAvailable(RequestFilters filters, CancellationToken cancellationToken = default);
	Task<Result<StoreResponse>> GetAsync(int id, CancellationToken cancellationToken = default);
	Task<Result<StoreResponse>> AddAsync(StoreRequest request, CancellationToken cancellationToken = default);
	Task<Result> UpdateAsync(int id, StoreRequest request, CancellationToken cancellationToken = default);
	Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);
	Task<Result> ToggleStatusAsync(int id, CancellationToken cancellationToken = default);
}
