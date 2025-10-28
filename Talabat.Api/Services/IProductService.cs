namespace Talabat.Api.Services;

public interface IProductService
{
	Task<Result<IEnumerable<ProductResponse>>> GetAllAsync(int storeId, CancellationToken cancellationToken = default);
	Task<Result<ProductResponse>> GetAsync(int storeId, int id, CancellationToken cancellationToken = default);
	Task<Result<ProductResponse>> AddAsync(int storeId, ProductRequest request, CancellationToken cancellationToken = default);
	Task<Result> UpdateAsync(int storeId, int id, ProductRequest request, CancellationToken cancellationToken = default);
	Task<Result> DeleteAsync(int storeId, int id, CancellationToken cancellationToken = default);
	Task<Result> ToggleStatusAsync(int storeId, int id, CancellationToken cancellationToken = default);
}
