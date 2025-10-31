using Microsoft.AspNetCore.RateLimiting;

namespace Talabat.Api.Controllers;

[Route("api/stores/{storeId}/[controller]")]
[ApiController]
[Authorize]
public class ProductsController : ControllerBase
{
	private readonly IProductService _productService;

	public ProductsController(IProductService productService)
	{
		_productService = productService;
	}

	[HttpGet("")]
	[EnableRateLimiting(RateLimiters.Concurrency)]
	public async Task<IActionResult> GetAll([FromRoute] int storeId, CancellationToken cancellationToken)
	{
		var result = await _productService.GetAllAsync(storeId, cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> Get([FromRoute] int storeId, [FromRoute] int id, CancellationToken cancellationToken)
	{
		var result = await _productService.GetAsync(storeId, id, cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}

	[HttpPost("")]
	public async Task<IActionResult> Add([FromRoute] int storeId, [FromBody] ProductRequest request, CancellationToken cancellationToken)
	{
		var result = await _productService.AddAsync(storeId, request, cancellationToken);

		return result.IsSuccess
			? CreatedAtAction(nameof(Get), new { storeId, id = result.Value.Id }, result.Value)
			: result.ToProblem();
	}

	[HttpPut("{id}")]
	public async Task<IActionResult> Update([FromRoute] int storeId, [FromRoute] int id, [FromBody] ProductRequest request, CancellationToken cancellationToken)
	{
		var result = await _productService.UpdateAsync(storeId, id, request, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpPut("{id}/toggle-status")]
	public async Task<IActionResult> ToggleStatus([FromRoute] int storeId, [FromRoute] int id, CancellationToken cancellationToken)
	{
		var result = await _productService.ToggleStatusAsync(storeId, id, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpDelete("{id}")]
	public async Task<IActionResult> Delete([FromRoute] int storeId, [FromRoute] int id, CancellationToken cancellationToken)
	{
		var result = await _productService.DeleteAsync(storeId, id, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}
}
