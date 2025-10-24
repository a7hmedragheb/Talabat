
namespace Talabat.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StoresController : ControllerBase
{
	private readonly IStoreService _storeService;
	public StoresController(IStoreService storeService)
	{
		_storeService = storeService;
	}

	[HttpGet("")]
	public IActionResult GetAll()
	{
		var stores = _storeService.GetAll();
		return Ok(stores);
	}

	[HttpGet("{id}")]
	public IActionResult Get(int id)
	{
		var store = _storeService.GetById(id);
		return store is null ? NotFound() : Ok(store);
	}

	[HttpPost("")]
	public IActionResult Add(Store store)
	{
		var newStore = _storeService.Add(store);

		return CreatedAtAction(nameof(Get), new { id = newStore.Id }, newStore);
	}

	[HttpPut("{id}")]
	public IActionResult Update(int id, Store store)
	{
		var IsUpdated = _storeService.Update(id, store);

		return IsUpdated ? NoContent() : NotFound();
	}

	[HttpDelete("{id}")]
	public IActionResult Delete(int id)
	{
		var IsDeleted = _storeService.Delete(id);

		return IsDeleted ? NoContent() : NotFound();
	}
}
