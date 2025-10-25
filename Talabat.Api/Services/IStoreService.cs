namespace Talabat.Api.Services;

public interface IStoreService
{
	Task<IEnumerable<StoreResponse>> GetAllAsync(CancellationToken cancellationToken = default);
	Task<IEnumerable<StoreResponse>> GetAvailable(CancellationToken cancellationToken = default);
	Task<StoreResponse?> GetAsync(int id, CancellationToken cancellationToken = default);
	Task<StoreResponse?> AddAsync(StoreRequest request, CancellationToken cancellationToken = default);
	Task<bool> UpdateAsync(int id, StoreRequest request, CancellationToken cancellationToken = default);
	Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
	Task<bool> ToggleStatusAsync(int id, CancellationToken cancellationToken = default);
}
