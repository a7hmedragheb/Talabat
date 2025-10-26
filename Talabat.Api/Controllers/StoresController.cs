using Microsoft.AspNetCore.Authorization;

namespace Talabat.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class StoresController : ControllerBase
{
	private readonly IStoreService _storeService;
	public StoresController(IStoreService storeService)
	{
		_storeService = storeService;
	}

	[HttpGet("")]
	public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
	{
		var response = await _storeService.GetAllAsync(cancellationToken);

		return Ok(response);
	}

	[HttpGet("available")]
	public async Task<IActionResult> GetAvailable(CancellationToken cancellationToken)
	{
		var response = await _storeService.GetAvailable(cancellationToken);

		return Ok(response);
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> Get([FromRoute] int id, CancellationToken cancellationToken)
	{
		var response = await _storeService.GetAsync(id, cancellationToken);

		return response is null ? NotFound() : Ok(response);
	}

	[HttpPost("")]
	public async Task<IActionResult> Add([FromBody] StoreRequest request, CancellationToken cancellationToken)
	{

		var newStore = await _storeService.AddAsync(request, cancellationToken);

		return CreatedAtAction(nameof(Get), new { id = newStore!.Id }, newStore);
	}


	[HttpPut("{id}")]
	public async Task<IActionResult> Update([FromRoute] int id, [FromBody] StoreRequest request, CancellationToken cancellationToken)
	{
		var IsUpdated = await _storeService.UpdateAsync(id, request, cancellationToken);

		return IsUpdated ? NoContent() : NotFound();
	}

	[HttpPut("{id}/toggle-status")]
	public async Task<IActionResult> ToggleStatus([FromRoute] int id, CancellationToken cancellationToken)
	{
		var IsUpdated = await _storeService.ToggleStatusAsync(id, cancellationToken);

		return IsUpdated ? NoContent() : NotFound();
	}

	[HttpDelete("{id}")]
	public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
	{
		var IsDeleted = await _storeService.DeleteAsync(id, cancellationToken);

		return IsDeleted ? NoContent() : NotFound();
	}
}
