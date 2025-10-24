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
		return Ok(stores.Adapt<IEnumerable<StoreResponse>>());
	}

	[HttpGet("{id}")]
	public IActionResult Get([FromRoute] int id)
	{
		var store = _storeService.GetById(id);

		var response = store.Adapt<StoreResponse>();

		return store is null ? NotFound() : Ok(response);
	}

	[HttpPost("")]
	public IActionResult Add([FromBody] StoreRequest request)
	{
		var newStore = _storeService.Add(request.Adapt<Store>());

		return CreatedAtAction(nameof(Get), new { id = newStore.Id }, newStore);
	}

	[HttpPut("{id}")]
	public IActionResult Update([FromRoute] int id, [FromBody] StoreRequest request)
	{
		var IsUpdated = _storeService.Update(id, request.Adapt<Store>());

		return IsUpdated ? NoContent() : NotFound();
	}

	[HttpPut("{id}/toggle-status")]
	public IActionResult ToggleStatus([FromRoute] int id)
	{
		var IsUpdated = _storeService.ToggleStatus(id);

		return IsUpdated ? NoContent() : NotFound();
	}

	[HttpDelete("{id}")]
	public IActionResult Delete([FromRoute] int id)
	{
		var IsDeleted = _storeService.Delete(id);

		return IsDeleted ? NoContent() : NotFound();
	}
}
