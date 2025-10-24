
namespace Talabat.Api.Services;

public class StoreService : IStoreService
{
	private static readonly List<Store> _stores = [
	 new Store { Id = 1, Name = "Store 1",Description = "Description 1" },
	 new Store { Id = 2, Name = "Store 2",Description = "Description 2" }
	];
	public IEnumerable<Store> GetAll()
	{
		return _stores;
	}

	public Store? GetById(int id)
	{
		return _stores.FirstOrDefault(s => s.Id == id);
	}

	public Store Add(Store store)
	{
		store.Id = _stores.Count + 1;

		_stores.Add(store);
		return store;
	}

	public bool Delete(int id)
	{
		var store = GetById(id);

		if (store is null)
			return false;

		_stores.Remove(store);
		return true;
	}

	public bool Update(int id, Store store)
	{
		var currentStore = GetById(id);

		if (currentStore is null)
			return false;

		currentStore.Name = store.Name;
		currentStore.Description = store.Description;

		return true;
	}
}
