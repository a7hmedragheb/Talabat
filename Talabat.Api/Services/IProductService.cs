namespace Talabat.Api.Services;

public interface IProductService
{
	Task<IEnumerable<ProductResponse>> GetAllAsync(CancellationToken cancellationToken = default);
	Task<ProductResponse?> GetAsync(int id, CancellationToken cancellationToken = default);
	Task<ProductResponse?> AddAsync(int storeId, ProductRequest request, CancellationToken cancellationToken = default);
	Task<bool> UpdateAsync(int storeId, int id, ProductRequest request, CancellationToken cancellationToken = default);
	Task<bool> DeleteAsync(int storeId, int id, CancellationToken cancellationToken = default);
	Task<bool> ToggleStatusAsync(int storeId, int id, CancellationToken cancellationToken = default);
}
