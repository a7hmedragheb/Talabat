
namespace Talabat.Api.Services;

public interface IStoreService
{
	IEnumerable<Store> GetAll();
	Store? GetById(int id);
	Store Add(Store store);
	bool Update(int id, Store store);
	bool Delete(int id);
	bool ToggleStatus(int id); 
}
