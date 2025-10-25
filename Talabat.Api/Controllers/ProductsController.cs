namespace Talabat.Api.Controllers;

[Route("api/stores/{storeId}/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
	private readonly IProductService _productService;

	public ProductsController(IProductService productService)
	{
		_productService = productService;
	}

	[HttpGet("")]
	public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
	{
		var response = await _productService.GetAllAsync(cancellationToken);

		return Ok(response);
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> Get([FromRoute] int id, CancellationToken cancellationToken)
	{
		var response = await _productService.GetAsync(id, cancellationToken);

		return response is null ? NotFound() : Ok(response);
	}

	[HttpPost("")]
	public async Task<IActionResult> Add([FromRoute] int storeId, [FromBody] ProductRequest request, CancellationToken cancellationToken)
	{
		var newProduct = await _productService.AddAsync(storeId, request, cancellationToken);

		return CreatedAtAction(nameof(Get), new { id = newProduct!.Id }, newProduct);
	}


	[HttpPut("{id}")]
	public async Task<IActionResult> Update([FromRoute] int storeId, [FromRoute] int id, [FromBody] ProductRequest request, CancellationToken cancellationToken)
	{
		var IsUpdated = await _productService.UpdateAsync(storeId, id, request, cancellationToken);

		return IsUpdated ? NoContent() : NotFound();
	}

	[HttpPut("{id}/toggle-status")]
	public async Task<IActionResult> ToggleStatus([FromRoute] int storeId, [FromRoute] int id, CancellationToken cancellationToken)
	{
		var IsUpdated = await _productService.ToggleStatusAsync(storeId, id, cancellationToken);

		return IsUpdated ? NoContent() : NotFound();
	}

	[HttpDelete("{id}")]
	public async Task<IActionResult> Delete([FromRoute] int storeId, [FromRoute] int id, CancellationToken cancellationToken)
	{
		var IsDeleted = await _productService.DeleteAsync(storeId, id, cancellationToken);

		return IsDeleted ? NoContent() : NotFound();
	}
}
